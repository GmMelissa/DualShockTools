using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using DualShockTools.Core.Hid;

namespace DualShockTools.Core.Controller;

/// <summary>A trigger effect preset (start/end/force and mode).</summary>
public sealed class TriggerPreset
{
    public int Start { get; init; }
    public int End { get; init; }
    public int Force { get; init; }
    public string Mode { get; init; } // off / single / auto / resistance

    public static TriggerPreset Off => new() { Mode = "off" };
    public static TriggerPreset Light => new() { Start = 10, End = 80, Force = 150, Mode = "single" };
    public static TriggerPreset Medium => new() { Start = 15, End = 100, Force = 200, Mode = "single" };
    public static TriggerPreset Heavy => new() { Start = 20, End = 120, Force = 255, Mode = "single" };
}

/// <summary>DualSense (DS5) controller protocol (feature reports 0x20-0x83, output report 0x02).</summary>
public class Ds5Controller : BaseController
{
    private const byte USB_REPORT_ID = 0x02;
    private const byte OUT_LENGTH = 47;

    // Valid flag0 bits
    private const byte VF0_RIGHT_VIBRATION = 0x01;
    private const byte VF0_LEFT_VIBRATION = 0x02;
    private const byte VF0_LEFT_TRIGGER = 0x04;
    private const byte VF0_RIGHT_TRIGGER = 0x08;
    private const byte VF0_HEADPHONE_VOLUME = 0x10;
    private const byte VF0_SPEAKER_VOLUME = 0x20;
    private const byte VF0_MIC_VOLUME = 0x40;
    private const byte VF0_AUDIO_CONTROL = 0x80;

    // Valid flag1 bits
    private const byte VF1_MUTE_LED = 0x01;
    private const byte VF1_POWER_SAVE_MUTE = 0x02;
    private const byte VF1_LIGHTBAR_COLOR = 0x04;
    private const byte VF1_PLAYER_INDICATOR = 0x10;
    private const byte VF1_LED_BRIGHTNESS = 0x20;
    private const byte VF1_LIGHTBAR_SETUP = 0x40;

    private byte _validFlag0;
    private byte _validFlag1;

    private byte _bcVibrationRight;
    private byte _bcVibrationLeft;
    private byte _headphoneVolume;
    private byte _speakerVolume;
    private byte _muteLedControl;
    private byte _playerIndicator;
    private byte _ledRed;
    private byte _ledGreen;
    private byte _ledBlue;

    private byte _trigLMode, _trigL0, _trigL1, _trigL2;
    private byte _trigRMode, _trigR0, _trigR1, _trigR2;

    public Ds5Controller(HidDevice device) : base(device)
    {
    }

    public override string Model => "DS5";
    public override int FinetuneMaxValue => 65535;
    public override int NumberOfSticks => 2;
    public override bool SupportsFinetune => true;
    public override bool SupportsCalibrationHistory => true;

    public override InputConfig GetInputConfig() => new()
    {
        ButtonMap = new List<ButtonMapEntry>
        {
            new() { Name = "up", Byte = 7, Mask = 0x0 },
            new() { Name = "right", Byte = 7, Mask = 0x1 },
            new() { Name = "down", Byte = 7, Mask = 0x2 },
            new() { Name = "left", Byte = 7, Mask = 0x3 },
            new() { Name = "square", Byte = 7, Mask = 0x10 },
            new() { Name = "cross", Byte = 7, Mask = 0x20 },
            new() { Name = "circle", Byte = 7, Mask = 0x40 },
            new() { Name = "triangle", Byte = 7, Mask = 0x80 },
            new() { Name = "l1", Byte = 8, Mask = 0x01 },
            new() { Name = "l2", Byte = 4, Mask = 0xff },
            new() { Name = "r1", Byte = 8, Mask = 0x02 },
            new() { Name = "r2", Byte = 5, Mask = 0xff },
            new() { Name = "create", Byte = 8, Mask = 0x10 },
            new() { Name = "options", Byte = 8, Mask = 0x20 },
            new() { Name = "l3", Byte = 8, Mask = 0x40 },
            new() { Name = "r3", Byte = 8, Mask = 0x80 },
            new() { Name = "ps", Byte = 9, Mask = 0x01 },
            new() { Name = "touchpad", Byte = 9, Mask = 0x02 },
            new() { Name = "mute", Byte = 9, Mask = 0x04 },
        },
        DpadByte = 7,
        L2AnalogByte = 4,
        R2AnalogByte = 5,
        TouchpadOffset = 32,
    };

    // ---------- Info / NVS ----------

    public override async Task<string> GetSerialNumber() => await GetSystemInfo(1, 19, 17);

    public override async Task<List<InfoItem>> GetInfo()
    {
        var items = new List<InfoItem>();

        byte[] view = await ReceiveFeatureReport(0x20);
        if (view.Length != 64)
            throw new InvalidOperationException("Invalid response for ds5_info");

        string buildDate = Utils.Ascii(view, 1, 11);
        string buildTime = Utils.Ascii(view, 12, 8);

        int fwType = Utils.GetU16LE(view, 20);
        int swSeries = Utils.GetU16LE(view, 22);
        uint hwInfo = Utils.GetU32LE(view, 24);
        uint fwVersion = Utils.GetU32LE(view, 28);
        int updVersion = Utils.GetU16LE(view, 44);
        int unk = view.Length > 46 ? view[46] : 0;
        uint fwV1 = Utils.GetU32LE(view, 48);
        uint fwV2 = Utils.GetU32LE(view, 52);
        uint fwV3 = Utils.GetU32LE(view, 56);

        string serialNumber = await GetSystemInfo(1, 19, 17);
        string color = Ds5Color(serialNumber);

        items.Add(new InfoItem { Key = "Serial Number", Value = serialNumber, Category = "hw", Copyable = true });
        items.Add(new InfoItem { Key = "MCU Unique ID", Value = await GetSystemInfo(1, 9, 9, decode: false), Category = "hw", IsExtra = true, Copyable = true });
        items.Add(new InfoItem { Key = "PCBA ID", Value = Utils.ReverseStr(await GetSystemInfo(1, 17, 14)), Category = "hw", IsExtra = true });
        items.Add(new InfoItem { Key = "Battery Barcode", Value = await GetSystemInfo(1, 24, 23), Category = "hw", IsExtra = true, Copyable = true });
        items.Add(new InfoItem { Key = "VCM Left Barcode", Value = await GetSystemInfo(1, 26, 16), Category = "hw", IsExtra = true, Copyable = true });
        items.Add(new InfoItem { Key = "VCM Right Barcode", Value = await GetSystemInfo(1, 28, 16), Category = "hw", IsExtra = true, Copyable = true });

        items.Add(new InfoItem { Key = "Color", Value = color, Category = "hw", Copyable = true });
        items.Add(new InfoItem { Key = "Board Model", Value = HwToBoardModel(hwInfo), Category = "hw", Copyable = true });

        items.Add(new InfoItem { Key = "FW Build Date", Value = buildDate + " " + buildTime, Category = "fw" });
        items.Add(new InfoItem { Key = "FW Type", Value = "0x" + Utils.Dec2Hex(fwType), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "FW Series", Value = "0x" + Utils.Dec2Hex(swSeries), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "HW Model", Value = "0x" + Utils.Dec2Hex32(hwInfo), Category = "hw", IsExtra = true });
        items.Add(new InfoItem { Key = "FW Version", Value = "0x" + Utils.Dec2Hex32(fwVersion), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "FW Update", Value = "0x" + Utils.Dec2Hex(updVersion), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "FW Update Info", Value = "0x" + Utils.Dec2Hex8(unk), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "SBL FW Version", Value = "0x" + Utils.Dec2Hex32(fwV1), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "Venom FW Version", Value = "0x" + Utils.Dec2Hex32(fwV2), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "Spider FW Version", Value = "0x" + Utils.Dec2Hex32(fwV3), Category = "fw", IsExtra = true });

        items.Add(new InfoItem { Key = "Touchpad ID", Value = await GetSystemInfo(5, 2, 8, decode: false), Category = "hw", IsExtra = true, Copyable = true });
        items.Add(new InfoItem { Key = "Touchpad FW Version", Value = await GetSystemInfo(5, 4, 8, decode: false), Category = "fw", IsExtra = true });

        string bdAddr = await GetBdAddr();
        items.Add(new InfoItem { Key = "Bluetooth Address", Value = bdAddr, Category = "hw", IsExtra = true });

        return items;
    }

    public override async Task<string> GetBdAddr()
    {
        await SendFeatureReport(0x80, new byte[] { 9, 2 });
        byte[] data = await ReceiveFeatureReport(0x81);
        return Utils.FormatMacFromView(data, 4);
    }

    public async Task<string> GetSystemInfo(int baseId, int num, int length, bool decode = true)
    {
        await SendFeatureReport(128, new byte[] { (byte)baseId, (byte)num });
        byte[] data = await ReceiveFeatureReport(129);
        if (data.Length < 4 || data[1] != baseId || data[2] != num || data[3] != 2)
            return "error";
        return decode ? Utils.Ascii(data, 4, length) : Utils.Dec2Hex8(data[4]);
    }

    private static string Ds5Color(string serialNumber)
    {
        var colorMap = new Dictionary<string, string>
        {
            ["00"] = "White", ["01"] = "Midnight Black", ["02"] = "Cosmic Red", ["03"] = "Nova Pink",
            ["04"] = "Galactic Purple", ["05"] = "Starlight Blue", ["06"] = "Grey Camouflage", ["07"] = "Volcanic Red",
            ["08"] = "Sterling Silver", ["09"] = "Cobalt Blue", ["10"] = "Chroma Teal", ["11"] = "Chroma Indigo",
            ["12"] = "Chroma Pearl", ["30"] = "30th Anniversary", ["Z1"] = "God of War Ragnarok",
            ["Z2"] = "Spider-Man 2", ["Z3"] = "Astro Bot", ["Z4"] = "Fortnite", ["Z6"] = "The Last of Us",
            ["ZA"] = "God of War 20th Anniversary", ["ZB"] = "Icon Blue Limited Edition",
        };
        if (string.IsNullOrEmpty(serialNumber) || serialNumber.Length < 6)
            return "Unknown";
        string code = serialNumber.Substring(4, 2);
        return colorMap.TryGetValue(code, out string name) ? name : "Unknown";
    }

    protected string HwToBoardModel(uint hwVer)
    {
        int a = (int)((hwVer >> 8) & 0xff);
        if (a == 0x03) return "BDM-010";
        if (a == 0x04) return "BDM-020";
        if (a == 0x05) return "BDM-030";
        if (a == 0x06) return "BDM-040";
        if (a == 0x07 || a == 0x08) return "BDM-050";
        if (a == 0x11) return "BDM-060M";
        if (a == 0x13) return "BDM-060X";
        return "Unknown";
    }

    public override async Task<NvStatus> QueryNvStatus()
    {
        try
        {
            await SendFeatureReport(0x80, new byte[] { 3, 3 });
            byte[] data = await ReceiveFeatureReport(0x81);
            uint ret = Utils.GetU32BE(data, 1);
            if (ret == 0x15010100) return new NvStatus { Device = "ds5", Status = "pending_reboot", Locked = null, Code = 4, Raw = ret };
            if (ret == 0x03030201) return new NvStatus { Device = "ds5", Status = "locked", Locked = true, Mode = "temporary", Code = 1, Raw = ret };
            if (ret == 0x03030200) return new NvStatus { Device = "ds5", Status = "unlocked", Locked = false, Mode = "permanent", Code = 0, Raw = ret };
            return new NvStatus { Device = "ds5", Status = "unknown", Locked = null, Code = (int)ret, Raw = ret };
        }
        catch
        {
            return new NvStatus { Device = "ds5", Status = "error", Locked = null, Code = 2 };
        }
    }

    public override async Task NvsLock()
    {
        await SendFeatureReport(0x80, new byte[] { 3, 1 });
        await ReceiveFeatureReport(0x81);
    }

    public override async Task NvsUnlock()
    {
        try
        {
            await SendFeatureReport(0x80, new byte[] { 3, 2, 101, 50, 64, 12 });
            await ReceiveFeatureReport(0x81);
        }
        catch
        {
            await Utils.Sleep(500);
            throw;
        }
    }

    public override async Task Flash(Action<int> progressCallback = null)
    {
        await NvsUnlock();
        await NvsLock();
    }

    public override async Task Reset()
    {
        try { await SendFeatureReport(0x80, new byte[] { 1, 1 }); }
        catch { /* ignore */ }
    }

    // ---------- Calibration ----------

    public override async Task<CalibrationResult> CalibrateSticksBegin()
    {
        try
        {
            await SendFeatureReport(0x82, new byte[] { 1, 1, 1 });
            uint d1 = Utils.GetU32BE(await ReceiveFeatureReport(0x83), 0);
            if (d1 != 0x83010101) return new CalibrationResult { Ok = false, D1 = d1 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex) { return new CalibrationResult { Ok = false, Error = ex.Message }; }
    }

    public override async Task<CalibrationResult> CalibrateSticksSample()
    {
        try
        {
            await SendFeatureReport(0x82, new byte[] { 3, 1, 1 });
            uint d1 = Utils.GetU32BE(await ReceiveFeatureReport(0x83), 0);
            if (d1 != 0x83010101) return new CalibrationResult { Ok = false, D1 = d1 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex) { return new CalibrationResult { Ok = false, Error = ex.Message }; }
    }

    public override async Task<CalibrationResult> CalibrateSticksEnd()
    {
        try
        {
            await SendFeatureReport(0x82, new byte[] { 2, 1, 1 });
            uint d1 = Utils.GetU32BE(await ReceiveFeatureReport(0x83), 0);
            if (d1 != 0x83010102) return new CalibrationResult { Ok = false, D1 = d1 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex) { return new CalibrationResult { Ok = false, Error = ex.Message }; }
    }

    public override async Task<CalibrationResult> CalibrateRangeBegin()
    {
        try
        {
            await SendFeatureReport(0x82, new byte[] { 1, 1, 2 });
            uint d1 = Utils.GetU32BE(await ReceiveFeatureReport(0x83), 0);
            if (d1 != 0x83010201) return new CalibrationResult { Ok = false, D1 = d1 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex) { return new CalibrationResult { Ok = false, Error = ex.Message }; }
    }

    public override async Task<CalibrationResult> CalibrateRangeEnd()
    {
        try
        {
            await SendFeatureReport(0x82, new byte[] { 2, 1, 2 });
            uint d1 = Utils.GetU32BE(await ReceiveFeatureReport(0x83), 0);
            if (d1 != 0x83010202) return new CalibrationResult { Ok = false, D1 = d1 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex) { return new CalibrationResult { Ok = false, Error = ex.Message }; }
    }

    // ---------- Finetune ----------

    public override async Task<int[]> GetInMemoryModuleData()
    {
        await SendFeatureReport(0x80, new byte[] { 12, 2 });
        await Utils.Sleep(100);
        byte[] data = await ReceiveFeatureReport(0x81);
        if (data.Length < 4 || data[0] != 129 || data[1] != 12 || (data[2] != 2 && data[2] != 4) || data[3] != 2)
            return null;

        var result = new int[12];
        for (int i = 0; i < 12; i++)
            result[i] = Utils.GetU16LE(data, 4 + i * 2);
        return result;
    }

    public override async Task WriteFinetuneData(int[] data)
    {
        if (data == null || data.Length != 12) return;

        var pkg = new byte[2 + data.Length * 2];
        pkg[0] = 12;
        pkg[1] = 1;
        for (int i = 0; i < data.Length; i++)
        {
            pkg[2 + i * 2] = (byte)(data[i] & 0xff);
            pkg[3 + i * 2] = (byte)(data[i] >> 8);
        }
        await SendFeatureReport(0x80, pkg);
    }

    // ---------- Output features ----------

    public override async Task SetVibration(int heavyLeft = 0, int lightRight = 0)
    {
        _bcVibrationLeft = (byte)Math.Clamp(heavyLeft, 0, 255);
        _bcVibrationRight = (byte)Math.Clamp(lightRight, 0, 255);
        await SendOutputReport(VF0_LEFT_VIBRATION | VF0_RIGHT_VIBRATION);
    }

    public override async Task SetAdaptiveTrigger(string mode, int start, int end, int force)
    {
        SetTriggerMode(out _trigLMode, out _trigL0, out _trigL1, out _trigL2, mode, start, end, force);
        SetTriggerMode(out _trigRMode, out _trigR0, out _trigR1, out _trigR2, mode, start, end, force);
        await SendOutputReport(VF0_LEFT_TRIGGER | VF0_RIGHT_TRIGGER);
    }

    public override async Task SetAdaptiveTriggerOff()
    {
        _trigLMode = _trigL0 = _trigL1 = _trigL2 = 0;
        _trigRMode = _trigR0 = _trigR1 = _trigR2 = 0;
        await SendOutputReport(VF0_LEFT_TRIGGER | VF0_RIGHT_TRIGGER);
    }

    public async Task SetAdaptiveTriggerPreset(TriggerPreset left, TriggerPreset right)
    {
        SetTriggerMode(out _trigLMode, out _trigL0, out _trigL1, out _trigL2, left.Mode, left.Start, left.End, left.Force);
        SetTriggerMode(out _trigRMode, out _trigR0, out _trigR1, out _trigR2, right.Mode, right.Start, right.End, right.Force);
        await SendOutputReport(VF0_LEFT_TRIGGER | VF0_RIGHT_TRIGGER);
    }

    private static void SetTriggerMode(out byte mode, out byte p0, out byte p1, out byte p2, string m, int start, int end, int force)
    {
        switch (m)
        {
            case "resistance": mode = 0x01; break;
            case "single": mode = 0x02; break;
            case "auto": mode = 0x06; break;
            default: mode = 0x00; break;
        }
        p0 = (byte)Math.Clamp(start, 0, 255);
        p1 = (byte)Math.Clamp(end, 0, 255);
        p2 = (byte)Math.Clamp(force, 0, 255);
    }

    public override async Task SetLightbarColor(int r, int g, int b)
    {
        _ledRed = (byte)Math.Clamp(r, 0, 255);
        _ledGreen = (byte)Math.Clamp(g, 0, 255);
        _ledBlue = (byte)Math.Clamp(b, 0, 255);
        await SendOutputReport(0, VF1_LIGHTBAR_COLOR);
    }

    public override async Task SetPlayerIndicator(int pattern)
    {
        _playerIndicator = (byte)Math.Clamp(pattern, 0, 31);
        await SendOutputReport(0, VF1_PLAYER_INDICATOR);
    }

    public override async Task SetMuteLed(int state)
    {
        _muteLedControl = (byte)Math.Clamp(state, 0, 2);
        await SendOutputReport(0, VF1_MUTE_LED);
    }

    public override async Task ResetLights()
    {
        await SetLightbarColor(0, 0, 0);
        await SetPlayerIndicator(0);
        await SetMuteLed(0);
    }

    public override async Task SetSpeakerTone(string output = "speaker")
    {
        _speakerVolume = 85;
        _headphoneVolume = 55;
        await SendOutputReport(VF0_HEADPHONE_VOLUME | VF0_SPEAKER_VOLUME | VF0_AUDIO_CONTROL);

        if (output == "headphones")
        {
            await SendFeatureReport(128, new byte[] { 6, 4, 0, 0, 0, 0, 4, 0, 6 });
            await SendFeatureReport(128, new byte[] { 6, 2, 1, 1, 0 });
        }
        else
        {
            await SendFeatureReport(128, new byte[] { 6, 4, 0, 0, 8 });
            await SendFeatureReport(128, new byte[] { 6, 2, 1, 1, 0 });
        }
    }

    public override async Task ResetSpeakerSettings()
    {
        try { await SendFeatureReport(128, new byte[] { 6, 2, 0, 1, 0 }); } catch { /* ignore */ }

        _speakerVolume = 0;
        await SendOutputReport(VF0_SPEAKER_VOLUME | VF0_AUDIO_CONTROL);
    }

    public override List<string> GetSupportedQuickTests() =>
        new() { "usb", "buttons", "adaptive", "haptic", "lights", "speaker", "headphone", "microphone" };

    public override BatteryInfo ParseBatteryStatus(byte[] data)
    {
        if (data.Length < 53)
            return new BatteryInfo { ChargeLevel = 0, IsError = true };

        int bat = data[52];
        int batCharge = bat & 0x0f;
        int batStatus = bat >> 4;

        int chargeLevel = 0;
        bool cableConnected = false;
        bool isCharging = false;
        bool isError = false;

        switch (batStatus)
        {
            case 0:
                chargeLevel = Math.Min(batCharge * 10 + 5, 100);
                break;
            case 1:
                chargeLevel = Math.Min(batCharge * 10 + 5, 100);
                isCharging = true;
                cableConnected = true;
                break;
            case 2:
                chargeLevel = 100;
                cableConnected = true;
                break;
            case 15:
                chargeLevel = 0;
                isCharging = true;
                cableConnected = true;
                break;
            default:
                isError = true;
                break;
        }

        return new BatteryInfo { ChargeLevel = chargeLevel, CableConnected = cableConnected, IsCharging = isCharging, IsError = isError };
    }

    protected async Task SendOutputReport(byte validFlag0 = 0, byte validFlag1 = 0)
    {
        var buf = new byte[OUT_LENGTH];

        buf[0] = (byte)(_validFlag0 | validFlag0);
        buf[1] = (byte)(_validFlag1 | validFlag1);
        buf[2] = _bcVibrationRight;
        buf[3] = _bcVibrationLeft;
        buf[4] = _headphoneVolume;
        buf[5] = _speakerVolume;
        buf[6] = 0;
        buf[7] = 0;
        buf[8] = _muteLedControl;
        buf[9] = 0;
        buf[10] = _trigRMode;
        buf[11] = _trigR0;
        buf[12] = _trigR1;
        buf[13] = _trigR2;
        for (int i = 14; i <= 20; i++) buf[i] = 0;
        buf[21] = _trigLMode;
        buf[22] = _trigL0;
        buf[23] = _trigL1;
        buf[24] = _trigL2;
        for (int i = 25; i <= 42; i++) buf[i] = 0;
        buf[43] = _playerIndicator;
        buf[44] = _ledRed;
        buf[45] = _ledGreen;
        buf[46] = _ledBlue;

        Device.SendOutputReport(USB_REPORT_ID, buf);
        _validFlag0 = (byte)((_validFlag0 & ~validFlag0) & 0xff);
        _validFlag1 = (byte)((_validFlag1 & ~validFlag1) & 0xff);
        await Utils.Sleep(0);
    }
}
