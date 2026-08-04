using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DualShockTools.Core;
using DualShockTools.Core.Controller;
using DualShockTools.Core.Hid;
using DualShockTools.Forms;

namespace DualShockTools;

/// <summary>Main application window: device connection, live input visualization and launcher for the tool forms.</summary>
public sealed partial class MainForm : Form
{
    private readonly ControllerManager _manager;
    private readonly HidDeviceMonitor _monitor;

    private readonly Dictionary<string, Label> _buttonLabels = new();

    private readonly CircularityData _leftData = new();
    private readonly CircularityData _rightData = new();

    private Form _openModal;
    private HidDeviceInfo _connectedInfo;
    private bool _busy;
    private bool _l1r1Armed;

    private bool _showCircularity;
    private bool _centerZoom;

    public MainForm()
    {
        InitializeComponent();
        Icon = LoadAppIcon();

        _manager = new ControllerManager(HandleNvStatusUpdate);
        _manager.HasChangesChanged += UpdateHasChangesButton;

        _monitor = new HidDeviceMonitor();
        _monitor.DeviceAdded += TryAutoConnect;
        _monitor.DeviceRemoved += OnDeviceRemoved;

        _leftDial.SetCircularityData(_leftData.Values);
        _rightDial.SetCircularityData(_rightData.Values);

        Shown += async (s, e) =>
        {
            _monitor.Start();
            var existing = GetConnectCandidates();
            if (existing.Any() && !_busy)
                await ConnectToAsync(existing[0]);
        };

        FormClosing += (s, e) =>
        {
            _monitor.Dispose();
            _ = _manager.Disconnect();
        };
    }

    private static Icon LoadAppIcon()
    {
        try
        {
            string path = System.IO.Path.Combine(AppContext.BaseDirectory, "app.ico");
            if (System.IO.File.Exists(path))
                return new Icon(path);
        }
        catch { /* ignore */ }
        try
        {
            return Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application;
        }
        catch
        {
            return SystemIcons.Application;
        }
    }

    // ---------- Designer event handlers ----------

    private async void ConnectBtn_Click(object sender, EventArgs e) => await ConnectClickedAsync();

    private async void DisconnectBtn_Click(object sender, EventArgs e) => await DisconnectAsync();

    private void CircCheck_CheckedChanged(object sender, EventArgs e)
    {
        _showCircularity = _circCheck.Checked;
        _leftDial.SetCircularityData(_showCircularity ? _leftData.Values : null);
        _rightDial.SetCircularityData(_showCircularity ? _rightData.Values : null);
    }

    private void ZoomCheck_CheckedChanged(object sender, EventArgs e)
    {
        _centerZoom = _zoomCheck.Checked;
        _leftDial.EnableZoomCenter = _centerZoom;
        _rightDial.EnableZoomCenter = _centerZoom;
    }

    private void CalCenterBtn_Click(object sender, EventArgs e) => OpenCenterCalibration();

    private void CalRangeBtn_Click(object sender, EventArgs e) => OpenRangeCalibration();

    private void FinetuneBtn_Click(object sender, EventArgs e) => OpenFinetune();

    private void QuickTestBtn_Click(object sender, EventArgs e) => OpenQuickTest();

    private void InfoBtn_Click(object sender, EventArgs e) => OpenInfo();

    private void HistoryBtn_Click(object sender, EventArgs e) => OpenHistory();

    private void WriteChangesBtn_Click(object sender, EventArgs e) => OpenFlash();

    private async void NvsBtn_Click(object sender, EventArgs e) => await ToggleNvsAsync();

    private async void ResetBtn_Click(object sender, EventArgs e) => await ResetAsync();

    private void QuickTestWizardBtn_Click(object sender, EventArgs e) => OpenQuickTest();

    private void HapticTestBtn_Click(object sender, EventArgs e) => _ = _manager.SetVibration(255, 0, 500);

    private void TriggerTestBtn_Click(object sender, EventArgs e) => _ = _manager.CurrentController.SetAdaptiveTrigger("single", 20, 120, 255);

    private void LightsTestBtn_Click(object sender, EventArgs e) => RunLightsDemo();

    private void SpeakerTestBtn_Click(object sender, EventArgs e) => _ = _manager.SetSpeakerTone(500, null, "speaker");

    private void StopTestsBtn_Click(object sender, EventArgs e) => _ = _manager.CurrentController.SetAdaptiveTriggerOff();

    // ---------- Connection ----------

    private void SetEnabledAll(bool enabled)
    {
        _calCenterBtn.Enabled = enabled && _manager.IsConnected();
        _calRangeBtn.Enabled = enabled && _manager.IsConnected();
        _finetuneBtn.Enabled = enabled && _manager.IsConnected() && _manager.CurrentController.SupportsFinetune;
        _quickTestBtn.Enabled = enabled && _manager.IsConnected() && _manager.CurrentController.SupportsQuickTests;
        _infoBtn.Enabled = enabled && _manager.IsConnected();
        _historyBtn.Enabled = enabled && _manager.IsConnected() && _manager.CurrentController.SupportsCalibrationHistory;
        _resetBtn.Enabled = enabled && _manager.IsConnected();
        _nvsBtn.Enabled = enabled && _manager.IsConnected();
    }

    private List<HidDeviceInfo> GetConnectCandidates()
    {
        return _monitor.Snapshot()
            .Where(ControllerFactory.IsSupported)
            .OrderByDescending(d => d.UsagePage == 0xFF00)
            .ThenByDescending(d => d.FeatureReportByteLength)
            .ToList();
    }

    private async Task ConnectClickedAsync()
    {
        var candidates = GetConnectCandidates();
        if (candidates.Count == 0)
        {
            MessageBox.Show(this, "No supported controller found. Connect a DualShock 4, DualSense, DualSense Edge or PSVR2 Sense controller via USB and try again.",
                "Connect", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        HidDeviceInfo pick;
        if (candidates.Count == 1)
        {
            pick = candidates[0];
        }
        else
        {
            using var picker = new DevicePickerForm(candidates);
            if (picker.ShowDialog(this) != DialogResult.OK) return;
            pick = picker.Selected;
        }

        await ConnectToAsync(pick);
    }

    private void TryAutoConnect(HidDeviceInfo info)
    {
        if (IsDisposed) return;
        try
        {
            BeginInvoke((Action)(async () =>
            {
                if (_busy || _manager.IsConnected()) return;
                var candidates = GetConnectCandidates();
                if (candidates.Any())
                    await ConnectToAsync(candidates[0]);
            }));
        }
        catch (InvalidOperationException)
        {
            // handle was destroyed; ignore
        }
    }

    private async Task ConnectToAsync(HidDeviceInfo info)
    {
        if (_manager.IsConnected() && _connectedInfo != null &&
            string.Equals(_connectedInfo.DevicePath, info.DevicePath, StringComparison.OrdinalIgnoreCase))
            return;

        HidDevice device = null;
        try
        {
            SetStatus("Opening " + info.ToString() + "...");
            device = HidDevice.Open(info);
            var controller = ControllerFactory.Create(device);
            await _manager.SetCurrentController(controller);
            _connectedInfo = info;
            device.InputReportReceived += OnInputReport;
            device.StartReading();

            _controllerLabel.Text = "Controller: " + ControllerFactory.GetModelName(info.ProductId);
            _batteryLabel.Text = "Battery: -";
            _nvsLabel.Text = "NVS: -";
            SetStatus("Connected: " + info.ToString());
            SetEnabledAll(true);

            _ = QueryNvsStatusAsync();
        }
        catch (Exception ex)
        {
            if (device != null && _manager.CurrentController == null)
                device.Dispose();
            MessageBox.Show(this, "Failed to connect: " + ex.Message, "Connect", MessageBoxButtons.OK, MessageBoxIcon.Error);
            await DisconnectAsync();
        }
    }

    private async Task QueryNvsStatusAsync()
    {
        try
        {
            await _manager.QueryNvStatus();
        }
        catch (Exception ex)
        {
            _nvsLabel.Text = "NVS: error";
            SetStatus("NVS query failed: " + ex.Message);
        }
    }

    private void HandleNvStatusUpdate(NvStatus nv)
    {
        if (nv == null) return;
        string mode = nv.Mode;
        _nvsLabel.Text = "NVS: " + nv.Status + (string.IsNullOrEmpty(mode) ? "" : " (" + mode + ")");
        _nvsBtn.Text = nv.Locked == true ? "Unlock NVS" : "Lock NVS";
    }

    private void OnDeviceRemoved(HidDeviceInfo info)
    {
        if (IsDisposed) return;
        try
        {
            BeginInvoke((Action)(async () =>
            {
                if (_connectedInfo != null && string.Equals(_connectedInfo.DevicePath, info.DevicePath, StringComparison.OrdinalIgnoreCase))
                {
                    await DisconnectAsync();
                    if (!_busy)
                        SetStatus("Controller disconnected.");
                }
            }));
        }
        catch (InvalidOperationException)
        {
            // handle destroyed
        }
    }

    private async Task DisconnectAsync()
    {
        _openModal?.Close();
        try
        {
            await _manager.Disconnect();
        }
        finally
        {
            _connectedInfo = null;
        }
        _controllerLabel.Text = "Controller: not connected";
        _batteryLabel.Text = "Battery: -";
        _nvsLabel.Text = "NVS: -";
        _statusBattery.Text = "Battery: -";
        SetStatus("Disconnected.");
        SetEnabledAll(false);
        ResetButtonPanel();
    }

    // ---------- Input ----------

    private void OnInputReport(byte[] data)
    {
        if (IsDisposed) return;
        try
        {
            BeginInvoke((Action)(() => ProcessInput(data)));
        }
        catch (InvalidOperationException)
        {
            // handle destroyed
        }
    }

    private void ProcessInput(byte[] data)
    {
        if (_manager.CurrentController == null) return;
        var result = _manager.ProcessControllerInput(data);
        if (result == null) return;

        UpdateBattery(result.BatteryStatus);
        if (_openModal is IControllerInputConsumer consumer)
        {
            consumer.HandleControllerInput(result);
        }
        else if (_openModal == null)
        {
            UpdateControllerTab(result);
        }
        HandleQuickTestShortcut();
    }

    private bool IsButtonPressed(string name)
        => _manager.ButtonStates.TryGetValue(name, out object v) && v is bool b && b;

    private void HandleQuickTestShortcut()
    {
        if (_openModal != null || _manager.CurrentController == null || !_manager.CurrentController.SupportsQuickTests)
            return;

        bool bothPressed = IsButtonPressed("l1") && IsButtonPressed("r1");
        if (bothPressed)
        {
            if (!_l1r1Armed)
            {
                _l1r1Armed = true;
                OpenQuickTest();
            }
        }
        else
        {
            _l1r1Armed = false;
        }
    }

    private void UpdateBattery(BatteryStatusResult battery)
    {
        if (battery == null) return;
        string text = "Battery: " + battery.BatText;
        _batteryLabel.Text = text;
        _statusBattery.Text = text;
    }

    // ---------- Main controller tab rendering ----------

    private void UpdateControllerTab(InputChangeSet result)
    {
        var sticks = _manager.GetSticksSnapshot();
        if (sticks == null) return;

        _leftDial.SetStickPosition(sticks.Left.X, sticks.Left.Y);
        _rightDial.SetStickPosition(sticks.Right.X, sticks.Right.Y);
        _lxLabel.Text = $"LX: {Utils.FloatToStr(sticks.Left.X)}";
        _lyLabel.Text = $"LY: {Utils.FloatToStr(sticks.Left.Y)}";
        _rxLabel.Text = $"RX: {Utils.FloatToStr(sticks.Right.X)}";
        _ryLabel.Text = $"RY: {Utils.FloatToStr(sticks.Right.Y)}";

        if (_showCircularity)
        {
            _leftData.Collect(sticks.Left.X, sticks.Left.Y);
            _rightData.Collect(sticks.Right.X, sticks.Right.Y);
            _leftDial.SetCircularityData(_leftData.Values);
            _rightDial.SetCircularityData(_rightData.Values);
        }

        foreach (var kv in _buttonLabels)
        {
            bool pressed = _manager.ButtonStates.TryGetValue(kv.Key, out object v) && v is bool b && b;
            kv.Value.BackColor = pressed ? Color.RoyalBlue : SystemColors.Control;
        }

        var touchText = result.TouchPoints != null
            ? "Touchpad: " + string.Join(", ", result.TouchPoints.Select(t => t.Active ? $"id{t.Id}({t.X},{t.Y})" : "idle"))
            : "Touchpad: -";
        _touchLabel.Text = touchText;
    }

    private void ResetButtonPanel()
    {
        _buttonPanel.Controls.Clear();
        _buttonLabels.Clear();
        _leftData.Clear();
        _rightData.Clear();
        _leftDial.Invalidate();
        _rightDial.Invalidate();
        _touchLabel.Text = "Touchpad: -";
    }

    private void EnsureButtonPanel()
    {
        if (_buttonLabels.Count > 0 || _manager.CurrentController == null) return;
        var config = _manager.CurrentController.GetInputConfig();
        foreach (var btn in config.ButtonMap)
        {
            if (btn.Name is "up" or "right" or "down" or "left") continue;
            if (btn.Mask == 0xff) continue;
            var label = new Label
            {
                Text = btn.Name.ToUpperInvariant(),
                AutoSize = false,
                Size = new Size(76, 34),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(2),
                Font = new Font(Font.FontFamily, 8f, FontStyle.Bold),
            };
            _buttonLabels[btn.Name] = label;
            _buttonPanel.Controls.Add(label);
        }
    }

    // ---------- Modal launchers ----------

    private void SetBusy(bool busy)
    {
        _busy = busy;
        SetEnabledAll(!busy);
    }

    private void OpenModal(Form f)
    {
        if (f == null) return;
        _openModal = f;
        f.FormClosed += (s, e) =>
        {
            if (ReferenceEquals(_openModal, f)) _openModal = null;
        };
        SetBusy(true);
        try
        {
            f.ShowDialog(this);
        }
        finally
        {
            SetBusy(false);
            UpdateHasChangesButton(_manager.HasChangesToWrite);
            SetStatus("");
        }
    }

    private void OpenCenterCalibration()
    {
        EnsureButtonPanel();
        OpenModal(new CenterCalibrationForm(_manager, (success, message) => { }));
    }

    private void OpenRangeCalibration()
    {
        EnsureButtonPanel();
        OpenModal(new RangeCalibrationForm(_manager, (success, message) => { }));
    }

    private void OpenFinetune()
    {
        EnsureButtonPanel();
        OpenModal(new FinetuneForm(_manager, (success, message) => { }));
    }

    private void OpenQuickTest()
    {
        EnsureButtonPanel();
        OpenModal(new QuickTestForm(_manager));
    }

    private void OpenInfo()
    {
        OpenModal(new InfoForm(_manager));
    }

    private void OpenHistory()
    {
        OpenModal(new CalibrationHistoryForm(_manager));
    }

    private void OpenFlash()
    {
        OpenModal(new FlashProgressForm(_manager));
    }

    private async Task ToggleNvsAsync()
    {
        if (_manager.CurrentController == null) return;
        try
        {
            SetBusy(true);
            var nv = await _manager.QueryNvStatus();
            if (nv.Locked == true)
                await _manager.NvsUnlock();
            else
                await _manager.NvsLock();
            SetStatus("NVS status updated.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "NVS", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task ResetAsync()
    {
        if (_manager.CurrentController == null) return;
        if (MessageBox.Show(this, "Reset the controller to factory settings? This cannot be undone.",
                "Reset controller", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        try
        {
            SetBusy(true);
            await _manager.Reset();
            SetStatus("Controller reset.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Reset", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void RunLightsDemo()
    {
        _ = RunLightsDemoAsync();
    }

    private async Task RunLightsDemoAsync()
    {
        try
        {
            var c = _manager.CurrentController;
            int[][] colors = { new[] { 255, 0, 0 }, new[] { 0, 255, 0 }, new[] { 0, 0, 255 } };
            foreach (var color in colors)
            {
                await c.SetLightbarColor(color[0], color[1], color[2]);
                await Task.Delay(400);
            }
            await c.ResetLights();
        }
        catch { /* ignore */ }
    }

    private void UpdateHasChangesButton(bool hasChanges)
    {
        if (IsDisposed) return;
        _writeChangesBtn.Enabled = hasChanges && _manager.IsConnected() && !_busy;
        _writeChangesBtn.Text = hasChanges ? "Write changes to controller *" : "Write changes to controller";
    }

    private void SetStatus(string text)
    {
        if (IsDisposed) return;
        _statusLabel.Text = string.IsNullOrEmpty(text) ? "Ready." : text;
    }

    private void MainForm_Load(object sender, EventArgs e)
    {

    }
}
