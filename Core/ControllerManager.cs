using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DualShockTools.Core.Controller;

namespace DualShockTools.Core;

/// <summary>A single stick position (normalized to roughly -1..1).</summary>
public readonly struct StickPosition
{
    public double X { get; init; }
    public double Y { get; init; }
}

/// <summary>A parsed touchpad touch point.</summary>
public sealed class TouchPoint
{
    public bool Active { get; init; }
    public int Id { get; init; }
    public int X { get; init; }
    public int Y { get; init; }
}

/// <summary>Battery display result derived from an input report.</summary>
public sealed class BatteryStatusResult
{
    public string BatText { get; init; }
    public bool Changed { get; init; }
    public int ChargeLevel { get; init; }
    public bool CableConnected { get; init; }
    public bool IsCharging { get; init; }
    public bool IsError { get; init; }
}

/// <summary>Current analog stick snapshot (normalized roughly -1..1).</summary>
public sealed class SticksSnapshot
{
    public StickPosition Left { get; init; }
    public StickPosition Right { get; init; }
}

/// <summary>Result of processing one input report.</summary>
public sealed class InputChangeSet
{
    public Dictionary<string, object> Changes { get; init; } = new();
    public InputConfig InputConfig { get; init; }
    public List<TouchPoint> TouchPoints { get; init; } = new();
    public BatteryStatusResult BatteryStatus { get; init; }

    /// <summary>Left stick X, set when the stick changed this report.</summary>
    public double? LeftStickX { get; init; }
    /// <summary>Left stick Y, set when the stick changed this report.</summary>
    public double? LeftStickY { get; init; }
    /// <summary>Right stick X, set when the stick changed this report.</summary>
    public double? RightStickX { get; init; }
    /// <summary>Right stick Y, set when the stick changed this report.</summary>
    public double? RightStickY { get; init; }
}

/// <summary>Manages the current controller instance and provides a unified interface,
/// including input report parsing (port of controller-manager.js).</summary>
public sealed class ControllerManager
{
    private BaseController _currentController;
    private string _lastBatteryText = "";

    public ControllerManager(Action<NvStatus> handleNvStatusUpdate = null)
    {
        HandleNvStatusUpdate = handleNvStatusUpdate;
    }

    public BaseController CurrentController => _currentController;
    public bool HasChangesToWrite { get; private set; }
    public Action<NvStatus> HandleNvStatusUpdate { get; set; }
    public Action<InputChangeSet> InputHandler { get; set; }
    public event Action<bool> HasChangesChanged;

    /// <summary>Live button/stick state kept by the input parser.</summary>
    public Dictionary<string, object> ButtonStates { get; } = new();
    public List<TouchPoint> TouchPoints { get; private set; } = new();

    // ---------- Lifecycle ----------

    public async Task SetCurrentController(BaseController controller)
    {
        _currentController = controller;
        ButtonStates.Clear();
        TouchPoints = new List<TouchPoint>();
        _lastBatteryText = "";
        HasChangesToWrite = false;

        if (controller != null)
            await RestoreHasChangesState();

        HasChangesChanged?.Invoke(HasChangesToWrite);
    }

    public Task Disconnect()
    {
        if (_currentController != null)
        {
            _currentController.Device.Dispose();
            _currentController = null;
        }
        HasChangesToWrite = false;
        HasChangesChanged?.Invoke(false);
        return Task.CompletedTask;
    }

    // ---------- Has-changes persistence ----------

    private async Task SaveHasChangesState()
    {
        if (_currentController == null) return;
        try
        {
            string serial = await _currentController.GetSerialNumber();
            Storage.SetBool(Storage.GetChangesStorageKey(serial), HasChangesToWrite);
        }
        catch
        {
            // ignore
        }
    }

    private async Task RestoreHasChangesState()
    {
        if (_currentController == null) return;
        try
        {
            string serial = await _currentController.GetSerialNumber();
            HasChangesToWrite = Storage.GetBool(Storage.GetChangesStorageKey(serial), false);
        }
        catch
        {
            HasChangesToWrite = false;
        }
    }

    private void ClearHasChangesState()
    {
        if (_currentController == null) return;
        try
        {
            string serial = _currentController.GetSerialNumber().GetAwaiter().GetResult();
            Storage.Remove(Storage.GetChangesStorageKey(serial));
        }
        catch
        {
            // ignore
        }
        HasChangesToWrite = false;
    }

    public void SetHasChangesToWrite(bool hasChanges)
    {
        if (hasChanges == HasChangesToWrite) return;
        HasChangesToWrite = hasChanges;
        HasChangesChanged?.Invoke(HasChangesToWrite);
        _ = SaveHasChangesState();
    }

    // ---------- Delegated controller operations ----------

    public async Task<NvStatus> QueryNvStatus()
    {
        var nv = await _currentController.QueryNvStatus();
        HandleNvStatusUpdate?.Invoke(nv);
        return nv;
    }

    public async Task<int[]> GetInMemoryModuleData() => await _currentController.GetInMemoryModuleData();

    public async Task WriteFinetuneData(int[] data) => await _currentController.WriteFinetuneData(data);

    public async Task Flash(Action<int> progressCallback = null)
    {
        ClearHasChangesState();
        await _currentController.Flash(progressCallback);
    }

    public async Task Reset()
    {
        ClearHasChangesState();
        await _currentController.Reset();
    }

    public async Task NvsUnlock()
    {
        await _currentController.NvsUnlock();
        await QueryNvStatus();
    }

    public async Task NvsLock()
    {
        await _currentController.NvsLock();
        await QueryNvStatus();
    }

    public async Task CalibrateSticksBegin()
    {
        var res = await _currentController.CalibrateSticksBegin();
        if (!res.Ok)
            throw new InvalidOperationException("Your device might not be a genuine Sony controller. If it is not a clone then please report this issue." + (string.IsNullOrEmpty(res.Error) ? "" : " (" + res.Error + ")"));
    }

    public async Task CalibrateSticksSample()
    {
        var res = await _currentController.CalibrateSticksSample();
        if (!res.Ok)
        {
            await Utils.Sleep(500);
            throw new InvalidOperationException("Stick calibration failed" + (string.IsNullOrEmpty(res.Error) ? "" : " (" + res.Error + ")"));
        }
    }

    public async Task CalibrateSticksEnd()
    {
        var res = await _currentController.CalibrateSticksEnd();
        if (!res.Ok)
        {
            await Utils.Sleep(500);
            throw new InvalidOperationException("Stick calibration failed" + (string.IsNullOrEmpty(res.Error) ? "" : " (" + res.Error + ")"));
        }
        SetHasChangesToWrite(true);
    }

    public async Task CalibrateRangeBegin()
    {
        var res = await _currentController.CalibrateRangeBegin();
        if (!res.Ok)
            throw new InvalidOperationException("Your device might not be a genuine Sony controller. If it is not a clone then please report this issue." + (string.IsNullOrEmpty(res.Error) ? "" : " (" + res.Error + ")"));
    }

    /// <summary>Handles range calibration completion, tolerating benign early-close error codes.</summary>
    public async Task<(bool Success, string Message)> CalibrateRangeOnClose()
    {
        if (_currentController == null)
            return (false, "");
        var res = await _currentController.CalibrateRangeEnd();
        if (res.Ok)
        {
            SetHasChangesToWrite(true);
            return (true, "Range calibration completed");
        }

        if (res.Code == 3 || res.Code == 4 || res.Code == 5)
            return (true, "");

        await Utils.Sleep(500);
        string msg = res.Code != 0
            ? $"Range calibration failed. Error {res.Code}"
            : $"Range calibration failed. {res.Error}";
        return (false, msg);
    }

    /// <summary>Full automated stick calibration ("OLD" method).</summary>
    public async Task<(bool Success, string Message)> CalibrateSticks(Action<int> progressCallback)
    {
        try
        {
            progressCallback?.Invoke(20);
            await CalibrateSticksBegin();
            progressCallback?.Invoke(30);

            const int sampleCount = 5;
            for (int i = 0; i < sampleCount; i++)
            {
                await Utils.Sleep(100);
                await CalibrateSticksSample();
                progressCallback?.Invoke(30 + (int)Math.Round(((i + 1.0) / sampleCount) * 50));
            }

            progressCallback?.Invoke(90);
            await CalibrateSticksEnd();
            progressCallback?.Invoke(100);

            return (true, "Stick calibration completed");
        }
        catch
        {
            throw;
        }
    }

    public async Task SetVibration(int heavyLeft, int lightRight, int durationMs = 0, Action<bool> doneCb = null)
    {
        try
        {
            await _currentController.SetVibration(heavyLeft, lightRight);
            if (durationMs > 0)
            {
                _ = Task.Run(async () =>
                {
                    await Utils.Sleep(durationMs);
                    if (_currentController != null)
                        await _currentController.SetVibration(0, 0);
                    doneCb?.Invoke(true);
                });
            }
        }
        catch
        {
            if (_currentController == null) return;
            doneCb?.Invoke(false);
            throw;
        }
    }

    public async Task SetSpeakerTone(int durationMs = 1000, Action<bool> doneCb = null, string output = "speaker")
    {
        try
        {
            await _currentController.SetSpeakerTone(output);
            if (durationMs > 0)
            {
                _ = Task.Run(async () =>
                {
                    await Utils.Sleep(durationMs);
                    if (_currentController != null)
                    {
                        try { await _currentController.ResetSpeakerSettings(); }
                        catch { /* ignore */ }
                    }
                    doneCb?.Invoke(true);
                });
            }
        }
        catch
        {
            if (_currentController == null) return;
            doneCb?.Invoke(false);
            throw;
        }
    }

    public List<string> GetSupportedQuickTests() =>
        _currentController?.GetSupportedQuickTests() ?? new List<string>();

    public bool IsConnected() => _currentController != null;
    public string GetModel() => _currentController?.Model;

    // ---------- Input processing ----------

    /// <summary>Processes one input report and invokes the input handler.</summary>
    public InputChangeSet ProcessControllerInput(byte[] data)
    {
        if (_currentController == null)
            return null;

        var inputConfig = _currentController.GetInputConfig();
        var changes = RecordButtonStates(data, inputConfig);

        if (inputConfig.TouchpadOffset > 0)
            TouchPoints = ParseTouchPoints(data, inputConfig.TouchpadOffset);

        var battery = ParseBatteryStatus(data);

        var sticks = (SticksSnapshot)ButtonStates["sticks"];
        var result = new InputChangeSet
        {
            Changes = changes,
            InputConfig = inputConfig,
            TouchPoints = TouchPoints,
            BatteryStatus = battery,
            LeftStickX = changes.ContainsKey("sticks") ? sticks.Left.X : null,
            LeftStickY = changes.ContainsKey("sticks") ? sticks.Left.Y : null,
            RightStickX = changes.ContainsKey("sticks") ? sticks.Right.X : null,
            RightStickY = changes.ContainsKey("sticks") ? sticks.Right.Y : null,
        };

        InputHandler?.Invoke(result);
        return result;
    }

    private Dictionary<string, object> RecordButtonStates(byte[] data, InputConfig config)
    {
        var changes = new Dictionary<string, object>();

        // Stick positions (always at bytes 0-3), normalized like the JS port
        double NewStick(int v) => Math.Round((v - 127.5) / 128.0 * 100.0) / 100.0;

        var newSticks = new SticksSnapshot
        {
            Left = new StickPosition { X = NewStick(data[0]), Y = NewStick(data[1]) },
            Right = new StickPosition { X = NewStick(data[2]), Y = NewStick(data[3]) },
        };

        bool sticksChanged = !ButtonStates.TryGetValue("sticks", out object existing) ||
                             !ExistingMatches(existing, newSticks.Left.X, newSticks.Left.Y, newSticks.Right.X, newSticks.Right.Y);
        if (sticksChanged)
        {
            ButtonStates["sticks"] = newSticks;
            changes["sticks"] = ButtonStates["sticks"];
        }

        // L2/R2 analog values
        var analogPairs = new[] { ("l2", config.L2AnalogByte), ("r2", config.R2AnalogByte) };
        foreach (var (name, byteIndex) in analogPairs)
        {
            int val = byteIndex < data.Length ? data[byteIndex] : 0;
            string key = name + "_analog";
            if (!ButtonStates.TryGetValue(key, out object old) || (int)old != val)
            {
                ButtonStates[key] = val;
                changes[key] = val;
            }
        }

        // Dpad is a 4-bit hat value
        int hat = (config.DpadByte < data.Length ? data[config.DpadByte] : 0) & 0x0F;
        var dpadMap = new Dictionary<string, bool>
        {
            ["up"] = hat == 0 || hat == 1 || hat == 7,
            ["right"] = hat == 1 || hat == 2 || hat == 3,
            ["down"] = hat == 3 || hat == 4 || hat == 5,
            ["left"] = hat == 5 || hat == 6 || hat == 7,
        };
        foreach (var dir in new[] { "up", "right", "down", "left" })
        {
            bool pressed = dpadMap[dir];
            if (!ButtonStates.TryGetValue(dir, out object old) || (bool)old != pressed)
            {
                ButtonStates[dir] = pressed;
                changes[dir] = pressed;
            }
        }

        // Other buttons
        foreach (var btn in config.ButtonMap)
        {
            if (btn.Name == "up" || btn.Name == "right" || btn.Name == "down" || btn.Name == "left")
                continue;

            if (btn.Mask == 0xff)
                continue; // analog L2/R2 handled above

            bool pressed = btn.Byte < data.Length && (data[btn.Byte] & btn.Mask) != 0;
            if (!ButtonStates.TryGetValue(btn.Name, out object old) || (bool)old != pressed)
            {
                ButtonStates[btn.Name] = pressed;
                changes[btn.Name] = pressed;
            }
        }

        return changes;
    }

    private static bool ExistingMatches(object value, double lx, double ly, double rx, double ry)
    {
        if (value is not SticksSnapshot s) return false;
        return s.Left.X == lx && s.Left.Y == ly && s.Right.X == rx && s.Right.Y == ry;
    }

    /// <summary>Current stick snapshot, or null when not connected.</summary>
    public SticksSnapshot GetSticksSnapshot()
    {
        if (_currentController == null) return null;
        return ButtonStates.TryGetValue("sticks", out object value) && value is SticksSnapshot s
            ? s
            : new SticksSnapshot { Left = new StickPosition(), Right = new StickPosition() };
    }

    private List<TouchPoint> ParseTouchPoints(byte[] data, int offset)
    {
        var points = new List<TouchPoint>();
        for (int i = 0; i < 2; i++)
        {
            int baseIndex = offset + i * 4;
            if (baseIndex + 3 >= data.Length) break;

            byte b0 = data[baseIndex];
            bool active = (b0 & 0x80) == 0;
            int id = b0 & 0x7F;
            byte b1 = data[baseIndex + 1];
            byte b2 = data[baseIndex + 2];
            byte b3 = data[baseIndex + 3];
            int x = ((b2 & 0x0F) << 8) | b1;
            int y = (b3 << 4) | (b2 >> 4);
            points.Add(new TouchPoint { Active = active, Id = id, X = x, Y = y });
        }
        return points;
    }

    private BatteryStatusResult ParseBatteryStatus(byte[] data)
    {
        var batteryInfo = _currentController.ParseBatteryStatus(data);
        string batText = BatteryPercentToText(batteryInfo);
        bool changed = batText != _lastBatteryText;
        _lastBatteryText = batText;

        return new BatteryStatusResult
        {
            BatText = batText,
            Changed = changed,
            ChargeLevel = batteryInfo.ChargeLevel,
            CableConnected = batteryInfo.CableConnected,
            IsCharging = batteryInfo.IsCharging,
            IsError = batteryInfo.IsError,
        };
    }

    private static string BatteryPercentToText(BatteryInfo info)
    {
        if (info.IsError) return "error";

        string icon;
        if (info.ChargeLevel < 20) icon = "battery-empty";
        else if (info.ChargeLevel < 40) icon = "battery-quarter";
        else if (info.ChargeLevel < 60) icon = "battery-half";
        else if (info.ChargeLevel < 80) icon = "battery-three-quarters";
        else icon = "battery-full";

        string bolt = info.IsCharging ? " (charging)" : "";
        return $"{info.ChargeLevel}% {icon}{bolt}";
    }
}
