using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using DualShockTools.Core;

namespace DualShockTools.Forms;

/// <summary>Stick range calibration with live dials, fill-ratio cycle counting and an on-close write.</summary>
public sealed partial class RangeCalibrationForm : Form, IControllerInputConsumer
{
    private const int RequiredFullCycles = 4;
    private const int SecondsUntilUnlock = 15;
    private const int CircleDiameter = 150;
    private const string RangeCalibrationModeKey = "rangeCalibExpertMode";

    private readonly ControllerManager _manager;
    private readonly Action<bool, string> _doneCallback;
    private readonly bool _hasSingleStick;

    private readonly System.Windows.Forms.Timer _progressTimer;
    private readonly System.Windows.Forms.Timer _countdownTimer;

    private readonly CircularityData _leftData = new();
    private readonly CircularityData _rightData = new();
    private int _leftCycles;
    private int _rightCycles;
    private int _countdown;
    private bool _running;
    private bool _wroteCalibration;
    private bool _beginSent;
    private bool _expertMode;

    public RangeCalibrationForm()
    {
        InitializeComponent();
    }

    public RangeCalibrationForm(ControllerManager manager, Action<bool, string> doneCallback = null)
    {
        InitializeComponent();

        _manager = manager;
        _doneCallback = doneCallback;
        _hasSingleStick = manager.CurrentController.NumberOfSticks == 1;

        _leftDial.SetCircularityData(_leftData.Values);
        _rightDial.SetCircularityData(_rightData.Values);

        if (_hasSingleStick)
        {
            _rightDial.Visible = false;
            _rightCap.Visible = false;
            _rxLabel.Visible = false;
            _ryLabel.Visible = false;
        }

        _progressTimer = new System.Windows.Forms.Timer { Interval = 100 };
        _progressTimer.Tick += (s, e) => CheckDataProgress();

        _countdownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        _countdownTimer.Tick += (s, e) =>
        {
            _countdown--;
            if (_countdown <= 0 || GetProgress() >= 100)
            {
                _countdownTimer.Stop();
                EnableDoneButton();
            }
            else
            {
                _doneBtn.Text = $"Done ({_countdown})";
            }
        };

        if (Storage.GetBool(RangeCalibrationModeKey))
            _expertModeRadio.Checked = true;
        else
            _normalModeRadio.Checked = true;

        FormClosing += async (s, e) =>
        {
            if (_running && !_wroteCalibration)
            {
                e.Cancel = true;
                await Finish();
            }
        };

        Shown += async (s, e) =>
        {
            if (_beginSent) return;
            try
            {
                await _manager.CalibrateRangeBegin();
                _beginSent = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Range calibration error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _doneCallback?.Invoke(false, ex.Message);
                Close();
            }
        };
    }

    public void HandleControllerInput(InputChangeSet result)
    {
        if (!_running && !_beginSent) return;

        if (result.LeftStickX != null && result.LeftStickY != null)
        {
            _leftDial.SetStickPosition(result.LeftStickX.Value, result.LeftStickY.Value);
            _lxLabel.Text = $"LX: {Utils.FloatToStr((float)result.LeftStickX.Value)}";
            _lyLabel.Text = $"LY: {Utils.FloatToStr((float)result.LeftStickY.Value)}";
            if (!_expertMode)
                _leftData.Collect(result.LeftStickX.Value, result.LeftStickY.Value);
        }
        if (!_hasSingleStick && result.RightStickX != null && result.RightStickY != null)
        {
            _rightDial.SetStickPosition(result.RightStickX.Value, result.RightStickY.Value);
            _rxLabel.Text = $"RX: {Utils.FloatToStr((float)result.RightStickX.Value)}";
            _ryLabel.Text = $"RY: {Utils.FloatToStr((float)result.RightStickY.Value)}";
            if (!_expertMode)
                _rightData.Collect(result.RightStickX.Value, result.RightStickY.Value);
        }
    }

    private void SetMode(bool expert)
    {
        _expertMode = expert;
        Storage.SetBool(RangeCalibrationModeKey, expert);

        _instructions.Text = expert
            ? "Move the sticks in circles to map their full range. Expert mode has no automatic cycle detection.\n\nPress Done when you have finished rotating the sticks to write the calibration to the controller."
            : "Move the sticks in circles to map their full range. The progress fills up as each stick completes a full circle.\n\nWhen the progress is full, close this window to write the calibration to the controller.";

        _progress.Visible = !expert;
        _progressText.Visible = !expert;
        _startBtn.Visible = !expert;

        if (expert)
        {
            _progressTimer.Stop();
            _countdownTimer.Stop();
            EnableDoneButton();
        }
        else
        {
            _doneBtn.Enabled = false;
            _doneBtn.Text = $"Done ({SecondsUntilUnlock})";
        }
    }

    private void NormalModeRadio_CheckedChanged(object sender, EventArgs e)
    {
        if (_normalModeRadio.Checked) SetMode(false);
    }

    private void ExpertModeRadio_CheckedChanged(object sender, EventArgs e)
    {
        if (_expertModeRadio.Checked) SetMode(true);
    }

    private void StartBtn_Click(object sender, EventArgs e) => Start();

    private async void DoneBtn_Click(object sender, EventArgs e) => await Finish();

    private void Start()
    {
        _startBtn.Enabled = false;
        _running = true;
        _progressTimer.Start();
        _countdown = SecondsUntilUnlock;
        _countdownTimer.Start();
    }

    private void CheckDataProgress()
    {
        bool leftDone = _leftCycles >= RequiredFullCycles;
        if (!leftDone && _leftData.FillRatio >= CircularityData.CircleFillThreshold)
        {
            _leftCycles++;
            _leftData.Clear();
        }
        if (!_hasSingleStick)
        {
            bool rightDone = _rightCycles >= RequiredFullCycles;
            if (!rightDone && _rightData.FillRatio >= CircularityData.CircleFillThreshold)
            {
                _rightCycles++;
                _rightData.Clear();
            }
        }
        UpdateProgress();
    }

    private int GetProgress()
    {
        double leftProgress = Math.Min(1.0, _leftCycles / (double)RequiredFullCycles) * 50;
        if (_hasSingleStick)
            return (int)Math.Round(Math.Min(100, leftProgress * 2));
        double rightProgress = Math.Min(1.0, _rightCycles / (double)RequiredFullCycles) * 50;
        return (int)Math.Round(leftProgress + rightProgress);
    }

    private void UpdateProgress()
    {
        int total = GetProgress();
        _progressText.Text = _hasSingleStick
            ? $"{total}% (L:{_leftCycles}/{RequiredFullCycles})"
            : $"{total}% (L:{_leftCycles}/{RequiredFullCycles}, R:{_rightCycles}/{RequiredFullCycles})";
        _progress.Value = total;
    }

    private void EnableDoneButton()
    {
        _doneBtn.Enabled = true;
        _doneBtn.Text = "Done";
    }

    private async Task Finish()
    {
        if (_wroteCalibration) { Close(); return; }

        _running = false;
        _progressTimer.Stop();
        _countdownTimer.Stop();
        _startBtn.Enabled = false;
        _doneBtn.Enabled = false;

        try
        {
            var result = await _manager.CalibrateRangeOnClose();
            _wroteCalibration = true;
            _doneCallback?.Invoke(result.Success, result.Message);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Range calibration error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _doneCallback?.Invoke(false, ex.Message);
            _wroteCalibration = true;
            Close();
        }
    }
}
