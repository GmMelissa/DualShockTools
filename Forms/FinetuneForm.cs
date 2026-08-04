using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DualShockTools.Core;
using DualShockTools.Core.UI;

namespace DualShockTools.Forms;

/// <summary>DS5 finetuning form (port of finetune-modal.js).</summary>
public sealed partial class FinetuneForm : Form, IControllerInputConsumer
{
    private const string CenterMode = "center";
    private const string CircularityMode = "circularity";

    private static readonly string[] Suffixes = { "LL", "LT", "RL", "RT", "LR", "LB", "RR", "RB", "LX", "LY", "RX", "RY" };
    private static readonly Dictionary<string, string[]> StickSuffixes = new()
    {
        ["left"] = new[] { "LL", "LT", "LR", "LB" },
        ["right"] = new[] { "RL", "RT", "RR", "RB" },
    };

    private readonly ControllerManager _manager;
    private readonly Action<bool, string> _doneCallback;
    private readonly int _maxValue;

    private string _mode = CenterMode;
    private string _activeStick = "left";
    private int[] _originalData;
    private bool _updatingInputs;
    private int _adjustGeneration;
    private bool _adjusting;

    private readonly Dictionary<string, NumericUpDown> _inputs = new();
    private readonly CircularityData _leftData = new();
    private readonly CircularityData _rightData = new();

    private readonly Dictionary<string, int[]> _sliderStartValues = new();
    private readonly Dictionary<string, double[]> _sliderStartCirc = new();
    private readonly Dictionary<string, bool> _sliderUsed = new() { ["left"] = false, ["right"] = false };

    private readonly Dictionary<string, StickPosition> _previousAxisValues = new();

    public FinetuneForm()
    {
        InitializeComponent();
    }

    public FinetuneForm(ControllerManager manager, Action<bool, string> doneCallback = null)
    {
        InitializeComponent();

        _manager = manager;
        _doneCallback = doneCallback;
        _maxValue = manager.CurrentController.FinetuneMaxValue;

        _leftDial.SetCircularityData(_leftData.Values);
        _rightDial.SetCircularityData(_rightData.Values);
        _leftDial.Highlight = true;

        AddInputFields(_leftValuesGroup, 0, new[] { "LL", "LT", "LR", "LB", "LX", "LY" });
        AddInputFields(_rightValuesGroup, 0, new[] { "RL", "RT", "RR", "RB", "RX", "RY" });

        _stepSizeCombo.SelectedIndex = 0;
        _showRawCheckBox.Checked = Storage.GetBool("SHOW_RAW_NUMBERS_CHECKBOX", false);
        _stepSizeCombo.SelectedItem = RestoreStepSize();

        Shown += async (s, e) => await InitAsync();
    }

    private void AddInputFields(GroupBox group, int startY, string[] suffixes)
    {
        int[] rowYs = { 24, 78, 132 };
        int[] colXs = { 20, 240 };
        for (int i = 0; i < suffixes.Length; i++)
        {
            string suffix = suffixes[i];
            int row = i / 2;
            int col = i % 2;
            int x = colXs[col];
            int y = rowYs[row];

            var label = new Label { Text = suffix, Location = new Point(x, y), AutoSize = true, Font = new Font("Consolas", 10f, FontStyle.Bold) };
            var input = new NumericUpDown
            {
                Location = new Point(x, y + 18),
                Size = new Size(180, 24),
                Minimum = 0,
                Maximum = _maxValue,
                Font = new Font("Consolas", 9.5f),
            };
            input.ValueChanged += async (s, e) => await OnFinetuneInputChanged();
            group.Controls.Add(label);
            group.Controls.Add(input);
            _inputs[suffix] = input;
        }
    }

    private void SetMode(string mode)
    {
        _mode = mode;
        UpdateModeUi();
    }

    private void UpdateModeUi()
    {
        _centerRadio.Checked = _mode == CenterMode;
        _circularityRadio.Checked = _mode == CircularityMode;

        ClearCircularity();
        _leftDial.EnableZoomCenter = _mode == CenterMode;
        _rightDial.EnableZoomCenter = _mode == CenterMode;

        _centerSuccess.Visible = _mode == CenterMode;
        _centerWarning.Visible = _mode == CenterMode;
        _circularitySuccess.Visible = _mode == CircularityMode;
        _circularityWarning.Visible = _mode == CircularityMode;

        if (_mode == CenterMode)
        {
            _leftSlider.Visible = false;
            _rightSlider.Visible = false;
        }

        int step = CurrentStepSize();
        _stepSizeCombo.SelectedItem = step.ToString();
        _stepSizeLabel.Text = $"Step size ({step}):";
        UpdateStepSizeHint();
        RefreshDials();
    }

    private int CurrentStepSize()
    {
        string saved = _mode == CenterMode ? Storage.GetString("FINETUNE_CENTER_STEP_SIZE") : Storage.GetString("FINETUNE_CIRCULARITY_STEP_SIZE");
        if (int.TryParse(saved, out int step) && step >= 1 && step <= 15)
            return step;
        return 5;
    }

    private void SaveStepSize()
    {
        string key = _mode == CenterMode ? "FINETUNE_CENTER_STEP_SIZE" : "FINETUNE_CIRCULARITY_STEP_SIZE";
        Storage.SetString(key, _stepSizeCombo.SelectedItem?.ToString());
    }

    private string RestoreStepSize()
    {
        return _mode == CenterMode
            ? Storage.GetString("FINETUNE_CENTER_STEP_SIZE")
            : Storage.GetString("FINETUNE_CIRCULARITY_STEP_SIZE");
    }

    private void UpdateStepSizeHint()
    {
        _stepSizeLabel.Text = $"Step size ({_stepSizeCombo.SelectedItem}):";
    }

    private void UpdateRawNumbersVisibility()
    {
        bool visible = _showRawCheckBox.Checked;
        _leftValuesGroup.Visible = visible;
        _rightValuesGroup.Visible = visible;
        Storage.SetBool("SHOW_RAW_NUMBERS_CHECKBOX", visible);
    }

    private void ClearCircularity()
    {
        _leftData.Clear();
        _rightData.Clear();
        _leftDial.Invalidate();
        _rightDial.Invalidate();
    }

    private void SetStickToFinetune(string lOrR)
    {
        if (_activeStick == lOrR) return;
        StopContinuousAdjustment();
        _activeStick = lOrR;
        _leftDial.Highlight = _activeStick == "left";
        _rightDial.Highlight = _activeStick == "right";
    }

    // ---------- Init ----------

    private async Task InitAsync()
    {
        try
        {
            var nv = await _manager.QueryNvStatus();
            if (nv.Locked == false)
            {
                await _manager.NvsLock();
                var nv2 = await _manager.QueryNvStatus();
                if (nv2.Locked != true)
                    throw new InvalidOperationException($"ERROR: Cannot lock NVS (0x{Utils.Dec2Hex32(nv2.Raw)})");
            }
            else if (nv.Status != "locked")
            {
                throw new InvalidOperationException("ERROR: Cannot read NVS status. Finetuning is not safe on this device.");
            }

            _originalData = await _manager.GetInMemoryModuleData();
            if (_originalData == null || _originalData.Length != 12)
                throw new InvalidOperationException("ERROR: Cannot read calibration data");

            _updatingInputs = true;
            for (int i = 0; i < Suffixes.Length; i++)
                _inputs[Suffixes[i]].Value = _originalData[i];
            _updatingInputs = false;

            SetMode(CenterMode);
            SetStickToFinetune("left");
            UpdateRawNumbersVisibility();
            RefreshDials();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Finetune error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _doneCallback?.Invoke(false, ex.Message);
            Close();
        }
    }

    private int[] CurrentValues()
    {
        var outValues = new int[Suffixes.Length];
        for (int i = 0; i < Suffixes.Length; i++)
            outValues[i] = (int)_inputs[Suffixes[i]].Value;
        return outValues;
    }

    private async Task OnFinetuneInputChanged()
    {
        if (_updatingInputs) return;
        await _manager.WriteFinetuneData(CurrentValues());
        _manager.SetHasChangesToWrite(true);
    }

    // ---------- Controller input ----------

    public void HandleControllerInput(InputChangeSet result)
    {
        var snapshot = _manager.GetSticksSnapshot();
        var left = snapshot.Left;
        var right = snapshot.Right;

        _leftDial.SetStickPosition(left.X, left.Y);
        _lxLabel.Text = $"X: {Utils.FloatToStr(left.X, 3)}";
        _lyLabel.Text = $"Y: {Utils.FloatToStr(left.Y, 3)}";
        _rightDial.SetStickPosition(right.X, right.Y);
        _rxLabel.Text = $"X: {Utils.FloatToStr(right.X, 3)}";
        _ryLabel.Text = $"Y: {Utils.FloatToStr(right.Y, 3)}";

        HandleModeSwitching(result.Changes);
        HandleStickSwitching(result.Changes, left, right);
        HandleDpadAdjustment(result.Changes);
        UpdateWarnings();
        RefreshDials();
    }

    private void HandleModeSwitching(Dictionary<string, object> changes)
    {
        if (changes.TryGetValue("l1", out object l1) && l1 is true)
            SetMode(CenterMode);
        if (changes.TryGetValue("r1", out object r1) && r1 is true)
            SetMode(CircularityMode);
    }

    private void HandleStickSwitching(Dictionary<string, object> changes, StickPosition left, StickPosition right)
    {
        if (!changes.ContainsKey("sticks")) return;
        bool leftAway = IsStickAwayFromCenter(left, 0.2);
        bool rightAway = IsStickAwayFromCenter(right, 0.2);

        if (leftAway && rightAway)
        {
            StopContinuousAdjustment();
        }
        else if (leftAway && !rightAway)
        {
            SetStickToFinetune("left");
        }
        else if (rightAway && !leftAway)
        {
            SetStickToFinetune("right");
        }
    }

    private static bool IsStickAwayFromCenter(StickPosition pos, double deadzone)
        => Math.Abs(pos.X) >= deadzone || Math.Abs(pos.Y) >= deadzone;

    private void HandleDpadAdjustment(Dictionary<string, object> changes)
    {
        if (_activeStick == null) return;
        if (_mode == CenterMode)
            HandleCenterModeAdjustment(changes);
        else
            HandleCircularityModeAdjustment(changes);
    }

    private void HandleCenterModeAdjustment(Dictionary<string, object> changes)
    {
        int step = CurrentStepSize();
        var mappings = new (string[] Buttons, string Axis, int Delta)[]
        {
            (new[] { "left", "square" }, "X", step),
            (new[] { "right", "circle" }, "X", -step),
            (new[] { "up", "triangle" }, "Y", step),
            (new[] { "down", "cross" }, "Y", -step),
        };

        var relevant = new[] { "left", "right", "square", "circle", "up", "down", "triangle", "cross" };
        if (AnyReleased(changes, relevant))
        {
            StopContinuousAdjustment();
            return;
        }

        var sticks = _manager.GetSticksSnapshot();
        var currentStick = _activeStick == "left" ? sticks.Left : sticks.Right;
        bool stickAway = Math.Abs(currentStick.X) > 0.5 || Math.Abs(currentStick.Y) > 0.5;
        bool navPressed = relevant.Any(b => IsPressed(b));

        if (stickAway && navPressed)
        {
            FlashWarning();
            return;
        }

        foreach (var mapping in mappings)
        {
            if (mapping.Buttons.Any(b => changes.TryGetValue(b, out object v) && v is true))
            {
                string suffix = _activeStick == "left" ? (mapping.Axis == "X" ? "LX" : "LY") : (mapping.Axis == "X" ? "RX" : "RY");
                HighlightAxis(mapping.Axis);
                SavePreviousStickPosition();
                StartContinuousAdjustment(suffix, mapping.Delta, mapping.Buttons);
                return;
            }
        }
    }

    private void HandleCircularityModeAdjustment(Dictionary<string, object> changes)
    {
        var sticks = _manager.GetSticksSnapshot();
        var currentStick = _activeStick == "left" ? sticks.Left : sticks.Right;

        if (!IsStickInExtremePosition(currentStick))
        {
            StopContinuousAdjustment();
            if (new[] { "left", "right", "up", "down", "square", "circle", "triangle", "cross" }.Any(IsPressed))
                FlashWarning();
            return;
        }

        string quadrant = GetStickQuadrant(currentStick.X, currentStick.Y);
        var suffixes = StickSuffixes[_activeStick];
        string inputSuffix = quadrant switch
        {
            "left" => suffixes[0],
            "up" => suffixes[1],
            "right" => suffixes[2],
            "down" => suffixes[3],
            _ => null,
        };
        if (inputSuffix == null) return;

        int step = CurrentStepSize();
        string[] horizontalButtons = { "left", "right", "square", "circle" };
        string[] verticalButtons = { "up", "down", "triangle", "cross" };

        int adjustment = 0;
        string[] relevant;
        if (quadrant is "left" or "right")
        {
            relevant = horizontalButtons;
            if (changes.ContainsKey("left") || changes.ContainsKey("square"))
                adjustment = step;
            else if (changes.ContainsKey("right") || changes.ContainsKey("circle"))
                adjustment = -step;
        }
        else
        {
            relevant = verticalButtons;
            if (changes.ContainsKey("up") || changes.ContainsKey("triangle"))
                adjustment = step;
            else if (changes.ContainsKey("down") || changes.ContainsKey("cross"))
                adjustment = -step;
        }

        if (AnyReleased(changes, relevant))
        {
            StopContinuousAdjustment();
            return;
        }

        if (adjustment != 0)
        {
            SavePreviousStickPosition();
            StartContinuousAdjustment(inputSuffix, adjustment, relevant);
        }
    }

    private void StartContinuousAdjustment(string suffix, int delta, string[] relevantButtons)
    {
        StopContinuousAdjustment();
        int gen = ++_adjustGeneration;
        _adjusting = true;
        _ = AdjustLoop(suffix, delta, gen);
    }

    private async Task AdjustLoop(string suffix, int delta, int gen)
    {
        await ApplyAdjustment(suffix, delta);
        if (gen != _adjustGeneration) return;
        await Task.Delay(400);
        while (_adjusting && gen == _adjustGeneration)
        {
            await ApplyAdjustment(suffix, delta);
            if (gen != _adjustGeneration) return;
            await Task.Delay(150);
        }
    }

    private async Task ApplyAdjustment(string suffix, int delta)
    {
        var box = _inputs[suffix];
        int newValue = Math.Max(0, Math.Min(_maxValue, (int)box.Value + delta));
        _updatingInputs = true;
        box.Value = newValue;
        _updatingInputs = false;
        await _manager.WriteFinetuneData(CurrentValues());
        CheckAxisValuesForStopCondition();
    }

    private void StopContinuousAdjustment()
    {
        _adjustGeneration++;
        _adjusting = false;
    }

    private void CheckAxisValuesForStopCondition()
    {
        if (_activeStick == null || !_adjusting) return;
        if (!_previousAxisValues.TryGetValue(_activeStick, out StickPosition previous)) return;

        var sticks = _manager.GetSticksSnapshot();
        var current = _activeStick == "left" ? sticks.Left : sticks.Right;

        bool xDropped = Math.Abs(previous.X) >= 1.00 && Math.Abs(current.X) < 1.00;
        bool yDropped = Math.Abs(previous.Y) >= 1.00 && Math.Abs(current.Y) < 1.00;
        if (xDropped || yDropped)
            StopContinuousAdjustment();

        _previousAxisValues[_activeStick] = current;
    }

    private void SavePreviousStickPosition()
    {
        if (_activeStick == null) return;
        var sticks = _manager.GetSticksSnapshot();
        _previousAxisValues[_activeStick] = _activeStick == "left" ? sticks.Left : sticks.Right;
    }

    private static bool IsStickInExtremePosition(StickPosition stick)
    {
        double primeAxis = Math.Max(Math.Abs(stick.X), Math.Abs(stick.Y));
        double otherAxis = Math.Min(Math.Abs(stick.X), Math.Abs(stick.Y));
        return primeAxis >= 0.5 && otherAxis < 0.2;
    }

    private static string GetStickQuadrant(double x, double y)
    {
        if (Math.Abs(x) > Math.Abs(y))
            return x > 0 ? "right" : "left";
        return y > 0 ? "down" : "up";
    }

    private static bool AnyReleased(Dictionary<string, object> changes, string[] buttons)
        => buttons.Any(b => changes.TryGetValue(b, out object v) && v is false);

    private bool IsPressed(string button)
        => _manager.ButtonStates.TryGetValue(button, out object v) && v is bool pressed && pressed;

    private void HighlightAxis(string axis)
    {
        if (axis == "X")
        {
            _lxLabel.ForeColor = Color.RoyalBlue;
            _rxLabel.ForeColor = Color.RoyalBlue;
        }
        else
        {
            _lyLabel.ForeColor = Color.RoyalBlue;
            _ryLabel.ForeColor = Color.RoyalBlue;
        }
    }

    private void FlashWarning()
    {
        var warn = _mode == CenterMode ? _centerWarning : _circularityWarning;
        warn.BackColor = Color.Firebrick;
        warn.ForeColor = Color.White;
        var timer = new System.Windows.Forms.Timer { Interval = 300 };
        timer.Tick += (s, e) =>
        {
            timer.Stop();
            timer.Dispose();
            warn.BackColor = Color.Transparent;
            warn.ForeColor = Color.Firebrick;
        };
        timer.Start();
    }

    private void UpdateWarnings()
    {
        var sticks = _manager.GetSticksSnapshot();
        var current = _activeStick == "left" ? sticks.Left : sticks.Right;

        if (_mode == CenterMode)
        {
            bool isNearCenter = Math.Abs(current.X) <= 0.5 && Math.Abs(current.Y) <= 0.5;
            _centerSuccess.Visible = isNearCenter;
            _centerWarning.Visible = !isNearCenter;
        }
        else
        {
            bool isExtreme = IsStickInExtremePosition(current);
            _circularitySuccess.Visible = isExtreme;
            _circularityWarning.Visible = !isExtreme;
        }
    }

    private void RefreshDials()
    {
        _leftDial.Invalidate();
        _rightDial.Invalidate();
    }

    // ---------- Slider (error slack) ----------

    private void OnSliderValueChanged(string lOrR, int value)
    {
        if (!_sliderStartValues.TryGetValue(lOrR, out var startValues))
        {
            startValues = new int[4];
            var firstSuffixes = StickSuffixes[lOrR];
            for (int i = 0; i < 4; i++)
                startValues[i] = (int)_inputs[firstSuffixes[i]].Value;
            _sliderStartValues[lOrR] = startValues;

            var circ = lOrR == "left" ? _leftData : _rightData;
            _sliderStartCirc[lOrR] = (double[])circ.Values.Clone();
        }

        double totalAdjustment = (value / 100.0) * 175;
        var suffixes = StickSuffixes[lOrR];
        _updatingInputs = true;
        for (int i = 0; i < 4; i++)
        {
            string suffix = suffixes[i];
            int newValue;
            if (suffix.EndsWith("L") || suffix.EndsWith("T"))
                newValue = Math.Min(_maxValue, startValues[i] + (int)totalAdjustment);
            else
                newValue = Math.Max(0, startValues[i] - (int)totalAdjustment);
            _inputs[suffix].Value = newValue;
        }
        _updatingInputs = false;

        var circData = lOrR == "left" ? _leftData : _rightData;
        var startingData = _sliderStartCirc[lOrR];
        double adjustmentConstant = 0.00085;
        double totalAdjustmentFromBase = totalAdjustment * adjustmentConstant;
        for (int i = 0; i < CircularityData.NumberOfAngles; i++)
            circData.Values[i] = Math.Max(0, startingData[i] + totalAdjustmentFromBase);
        TrimCircularityDataToSquare(circData.Values);

        _leftDial.Invalidate();
        _rightDial.Invalidate();
    }

    private async void OnSliderReleased(string lOrR)
    {
        if (!_sliderStartValues.ContainsKey(lOrR)) return;
        _sliderUsed[lOrR] = true;
        _sliderStartValues.Remove(lOrR);
        _sliderStartCirc.Remove(lOrR);

        (lOrR == "left" ? _leftData : _rightData).Clear();
        var slider = lOrR == "left" ? _leftSlider : _rightSlider;
        slider.Visible = false;
        ShowUndoButton(lOrR, true);

        await _manager.WriteFinetuneData(CurrentValues());
        _manager.SetHasChangesToWrite(true);
        _leftDial.Invalidate();
        _rightDial.Invalidate();
    }

    private async void ResetSlider(string lOrR)
    {
        var slider = lOrR == "left" ? _leftSlider : _rightSlider;
        slider.Value = 0;
        if (slider.Value == 0)
        {
            // Force recompute from base values when the slider is already at 0
            if (!_sliderStartValues.ContainsKey(lOrR))
            {
                var suffixes = StickSuffixes[lOrR];
                var startValues = new int[4];
                for (int i = 0; i < 4; i++)
                    startValues[i] = (int)_inputs[suffixes[i]].Value;
                _sliderStartValues[lOrR] = startValues;
                var circ = lOrR == "left" ? _leftData : _rightData;
                _sliderStartCirc[lOrR] = (double[])circ.Values.Clone();
                OnSliderValueChanged(lOrR, 0);
                _sliderStartValues.Remove(lOrR);
                _sliderStartCirc.Remove(lOrR);
            }
        }

        _sliderUsed[lOrR] = false;
        ShowUndoButton(lOrR, false);
        (lOrR == "left" ? _leftData : _rightData).Clear();
        _leftDial.Invalidate();
        _rightDial.Invalidate();

        await _manager.WriteFinetuneData(CurrentValues());
    }

    private void ShowUndoButton(string lOrR, bool showUndo)
    {
        if (lOrR == "left")
        {
            _leftSlackBtn.Visible = !showUndo;
            _leftUndoBtn.Visible = showUndo;
        }
        else
        {
            _rightSlackBtn.Visible = !showUndo;
            _rightUndoBtn.Visible = showUndo;
        }
    }

    private static void TrimCircularityDataToSquare(double[] data)
    {
        int numSectors = data.Length;
        for (int i = 0; i < numSectors; i++)
        {
            double angle = (i * 2 * Math.PI) / numSectors;
            double x = data[i] * Math.Cos(angle);
            double y = data[i] * Math.Sin(angle);
            double tx = Math.Max(-1, Math.Min(1, x));
            double ty = Math.Max(-1, Math.Min(1, y));
            data[i] = Math.Sqrt(tx * tx + ty * ty);
        }
    }

    // ---------- Save / cancel / history / quick cal ----------

    private void Save()
    {
        _manager.SetHasChangesToWrite(true);
        _doneCallback?.Invoke(true, "Finetune changes saved");
        Close();
    }

    private async Task Cancel()
    {
        if (_originalData != null && _originalData.Length == 12)
        {
            try { await _manager.WriteFinetuneData(_originalData); }
            catch { /* ignore */ }
        }
        _doneCallback?.Invoke(false, null);
        Close();
    }

    private async Task SaveToHistory()
    {
        try
        {
            string serial = await _manager.CurrentController.GetSerialNumber();
            FinetuneHistory.Save(CurrentValues(), serial);
            MessageBox.Show(this, "Finetune values saved to history.", "Finetune", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Finetune error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RunQuickCenterCalibration()
    {
        using var form = new CenterCalibrationForm(_manager, (success, message) => { });
        form.ShowDialog(this);
        RefreshDataAfterCalibration();
    }

    private void RunQuickRangeCalibration()
    {
        if (!_manager.CurrentController.SupportsRangeCalibration)
        {
            MessageBox.Show(this, "Range calibration is not supported on this controller.", "Finetune", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var form = new RangeCalibrationForm(_manager, (success, message) => { });
        form.ShowDialog(this);
        RefreshDataAfterCalibration();
    }

    private async void RefreshDataAfterCalibration()
    {
        try
        {
            var data = await _manager.GetInMemoryModuleData();
            if (data == null || data.Length != 12) return;
            _originalData = (int[])data.Clone();
            _updatingInputs = true;
            for (int i = 0; i < Suffixes.Length; i++)
                _inputs[Suffixes[i]].Value = data[i];
            _updatingInputs = false;
            ClearCircularity();
        }
        catch { /* ignore */ }
    }

    // ---------- Designer event handlers ----------

    private void CenterRadio_CheckedChanged(object sender, EventArgs e)
    {
        if (_centerRadio.Checked) SetMode(CenterMode);
    }

    private void CircularityRadio_CheckedChanged(object sender, EventArgs e)
    {
        if (_circularityRadio.Checked) SetMode(CircularityMode);
    }

    private void StepSizeCombo_SelectedIndexChanged(object sender, EventArgs e) => SaveStepSize();

    private void ShowRawCheckBox_CheckedChanged(object sender, EventArgs e) => UpdateRawNumbersVisibility();

    private void LeftCard_Click(object sender, EventArgs e) => SetStickToFinetune("left");

    private void RightCard_Click(object sender, EventArgs e) => SetStickToFinetune("right");

    private void LeftSlackBtn_Click(object sender, EventArgs e) => _leftSlider.Visible = !_leftSlider.Visible;

    private void LeftUndoBtn_Click(object sender, EventArgs e) => ResetSlider("left");

    private void RightSlackBtn_Click(object sender, EventArgs e) => _rightSlider.Visible = !_rightSlider.Visible;

    private void RightUndoBtn_Click(object sender, EventArgs e) => ResetSlider("right");

    private void LeftResetSlider_Click(object sender, EventArgs e) => ResetSlider("left");

    private void RightResetSlider_Click(object sender, EventArgs e) => ResetSlider("right");

    private void LeftSlider_ValueChanged(object sender, EventArgs e) => OnSliderValueChanged("left", _leftSlider.Value);

    private void LeftSlider_MouseUp(object sender, MouseEventArgs e) => OnSliderReleased("left");

    private void RightSlider_ValueChanged(object sender, EventArgs e) => OnSliderValueChanged("right", _rightSlider.Value);

    private void RightSlider_MouseUp(object sender, MouseEventArgs e) => OnSliderReleased("right");

    private async void HistoryBtn_Click(object sender, EventArgs e) => await SaveToHistory();

    private void QuickCenterBtn_Click(object sender, EventArgs e) => RunQuickCenterCalibration();

    private void QuickRangeBtn_Click(object sender, EventArgs e) => RunQuickRangeCalibration();

    private async void CancelBtn_Click(object sender, EventArgs e) => await Cancel();

    private void SaveBtn_Click(object sender, EventArgs e) => Save();
}
