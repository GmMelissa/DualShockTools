using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DualShockTools.Core.Hid;

namespace DualShockTools.Core.Controller;

/// <summary>Result of a calibration command.</summary>
public sealed class CalibrationResult
{
    public bool Ok { get; init; }
    public int Code { get; init; }
    public uint D1 { get; init; }
    public uint D2 { get; init; }
    public string Error { get; init; }
}

/// <summary>NVS (non-volatile storage) lock status.</summary>
public sealed class NvStatus
{
    public string Device { get; init; }
    public string Status { get; init; }      // locked / unlocked / unknown / pending_reboot / error
    public bool? Locked { get; init; }
    public string Mode { get; init; }        // temporary / permanent
    public int Code { get; init; }
    public uint Raw { get; init; }
}

/// <summary>One row of controller info.</summary>
public sealed class InfoItem
{
    public string Key { get; init; }
    public string Value { get; init; }
    public string Category { get; init; } // hw / fw
    public bool IsExtra { get; init; }
    public bool Copyable { get; init; }
    public bool IsDanger { get; init; }
}

/// <summary>Battery parsing result.</summary>
public sealed class BatteryInfo
{
    public int ChargeLevel { get; init; }
    public bool CableConnected { get; init; }
    public bool IsCharging { get; init; }
    public bool IsError { get; init; }
}

/// <summary>Base class for all controller protocol implementations.</summary>
public abstract class BaseController
{
    protected BaseController(HidDevice device)
    {
        Device = device;
    }

    public HidDevice Device { get; }

    public abstract string Model { get; }
    public virtual int FinetuneMaxValue => throw new NotSupportedException();
    public virtual int NumberOfSticks => 0;

    public abstract InputConfig GetInputConfig();

    // ---------- Feature report plumbing ----------

    public async Task SendFeatureReport(byte reportId, byte[] data)
    {
        await Utils.Sleep(0);
        Device.SendFeatureReport(reportId, data);
    }

    public async Task<byte[]> ReceiveFeatureReport(byte reportId)
    {
        await Utils.Sleep(0);
        return Device.ReceiveFeatureReport(reportId);
    }

    // ---------- Abstract protocol methods ----------

    public abstract Task<string> GetSerialNumber();
    public abstract Task<List<InfoItem>> GetInfo();
    public abstract Task<string> GetBdAddr();
    public abstract Task<NvStatus> QueryNvStatus();
    public abstract Task NvsLock();
    public abstract Task NvsUnlock();
    public abstract Task Reset();
    public abstract Task Flash(Action<int> progressCallback = null);

    public abstract Task<CalibrationResult> CalibrateSticksBegin();
    public abstract Task<CalibrationResult> CalibrateSticksSample();
    public abstract Task<CalibrationResult> CalibrateSticksEnd();
    public abstract Task<CalibrationResult> CalibrateRangeBegin();
    public abstract Task<CalibrationResult> CalibrateRangeEnd();

    public abstract Task<int[]> GetInMemoryModuleData();
    public abstract Task WriteFinetuneData(int[] data);

    public abstract BatteryInfo ParseBatteryStatus(byte[] data);

    // ---------- Quick test / output features (overridden by supported controllers) ----------

    public virtual Task SetVibration(int heavyLeft = 0, int lightRight = 0) => Task.CompletedTask;
    public virtual Task SetAdaptiveTrigger(string mode, int start, int end, int force) => Task.CompletedTask;
    public virtual Task SetAdaptiveTriggerOff() => Task.CompletedTask;
    public virtual Task SetLightbarColor(int r, int g, int b) => Task.CompletedTask;
    public virtual Task SetLightbarBlink(int r, int g, int b, int flashOn = 0, int flashOff = 0) => Task.CompletedTask;
    public virtual Task SetPlayerIndicator(int pattern) => Task.CompletedTask;
    public virtual Task SetMuteLed(int state) => Task.CompletedTask;
    public virtual Task ResetLights() => Task.CompletedTask;
    public virtual Task SetSpeakerTone(string output = "speaker") => Task.CompletedTask;
    public virtual Task ResetSpeakerSettings() => Task.CompletedTask;

    public virtual List<string> GetSupportedQuickTests() =>
        new() { "usb", "buttons", "adaptive", "haptic", "lights", "speaker", "headphone", "microphone" };

    public virtual bool SupportsFinetune => false;
    public virtual bool SupportsQuickTests => true;
    public virtual bool SupportsRangeCalibration => true;
    public virtual bool SupportsCenterCalibration => true;
    public virtual bool SupportsCalibrationHistory => false;

    /// <summary>True while a feature report send fails (device gone / busy).</summary>
    protected static string FormatCalError(string message)
    {
        return message;
    }
}
