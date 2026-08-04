using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DualShockTools.Core.Hid;

namespace DualShockTools.Core.Controller;

/// <summary>DualShock 4 V1/V2 controller protocol (feature reports 0x08-0xA3, output report 0x05).</summary>
public sealed class Ds4Controller : BaseController
{
    private const byte USB_REPORT_ID = 0x05;

    private byte _rumbleRight;
    private byte _rumbleLeft;
    private byte _ledRed;
    private byte _ledGreen;
    private byte _ledBlue;
    private byte _ledFlashOn;
    private byte _ledFlashOff;

    public Ds4Controller(HidDevice device) : base(device)
    {
    }

    public override string Model => "DS4";
    public override int FinetuneMaxValue => throw new NotSupportedException();
    public override int NumberOfSticks => 2;
    public override bool SupportsFinetune => false;
    public override bool SupportsCalibrationHistory => false;

    public override InputConfig GetInputConfig() => new()
    {
        ButtonMap = new List<ButtonMapEntry>
        {
            new() { Name = "up", Byte = 4, Mask = 0x0 },
            new() { Name = "right", Byte = 4, Mask = 0x1 },
            new() { Name = "down", Byte = 4, Mask = 0x2 },
            new() { Name = "left", Byte = 4, Mask = 0x3 },
            new() { Name = "square", Byte = 4, Mask = 0x10 },
            new() { Name = "cross", Byte = 4, Mask = 0x20 },
            new() { Name = "circle", Byte = 4, Mask = 0x40 },
            new() { Name = "triangle", Byte = 4, Mask = 0x80 },
            new() { Name = "l1", Byte = 5, Mask = 0x01 },
            new() { Name = "l2", Byte = 5, Mask = 0x04 },
            new() { Name = "r1", Byte = 5, Mask = 0x02 },
            new() { Name = "r2", Byte = 5, Mask = 0x08 },
            new() { Name = "create", Byte = 5, Mask = 0x10 },
            new() { Name = "options", Byte = 5, Mask = 0x20 },
            new() { Name = "l3", Byte = 5, Mask = 0x40 },
            new() { Name = "r3", Byte = 5, Mask = 0x80 },
            new() { Name = "ps", Byte = 6, Mask = 0x01 },
            new() { Name = "touchpad", Byte = 6, Mask = 0x02 },
        },
        DpadByte = 4,
        L2AnalogByte = 7,
        R2AnalogByte = 8,
        TouchpadOffset = 34,
    };

    // ---------- Info / NVS ----------

    public override async Task<string> GetSerialNumber() => await GetBdAddr();

    public override async Task<List<InfoItem>> GetInfo()
    {
        var items = new List<InfoItem>();

        byte[] view = await ReceiveFeatureReport(0xa3);
        bool isClone = view.Length != 49;

        string k1 = Utils.Ascii(view, 1, 0x0f);
        string k2 = Utils.Ascii(view, 0x10, 0x10);

        int hwMajor = Utils.GetU16LE(view, 0x21);
        int hwMinor = Utils.GetU16LE(view, 0x23);
        int swMajor = (int)Utils.GetU32LE(view, 0x25);
        int swMinor = Utils.GetU16LE(view, 0x29);

        string deviceTypeText = "unknown";
        try
        {
            if (!isClone)
            {
                // If this feature report succeeds, it's an original device
                await ReceiveFeatureReport(0x81);
                deviceTypeText = "original";
            }
        }
        catch
        {
            isClone = true;
            deviceTypeText = "clone";
        }

        string hwVersion = $"{Utils.Dec2Hex(hwMajor)}:{Utils.Dec2Hex(hwMinor)}";
        string swVersion = $"{Utils.Dec2Hex(swMajor)}:{Utils.Dec2Hex(swMinor)}";

        items.Add(new InfoItem { Key = "Build Date", Value = $"{k1} {k2}", Category = "fw" });
        items.Add(new InfoItem { Key = "HW Version", Value = hwVersion, Category = "hw" });
        items.Add(new InfoItem { Key = "SW Version", Value = swVersion, Category = "fw" });
        items.Add(new InfoItem { Key = "Device Type", Value = deviceTypeText, Category = "hw", IsDanger = isClone });

        string boardModel = HwToBoardModel(hwMinor);
        string bdAddr = await GetBdAddr();

        if (!isClone)
        {
            items.Add(new InfoItem { Key = "Board Model", Value = boardModel, Category = "hw", Copyable = true });
            items.Add(new InfoItem { Key = "Bluetooth Address", Value = bdAddr, Category = "hw" });
        }

        return items;
    }

    private string HwToBoardModel(int hwVer)
    {
        int a = hwVer >> 8;
        if (a == 0x31) return "JDM-001";
        if (a == 0x43) return "JDM-011";
        if (a == 0x54) return "JDM-030";
        if (a >= 0x64 && a <= 0x74) return "JDM-040";
        if ((a > 0x80 && a < 0x84) || a == 0x93) return "JDM-020";
        if (a == 0xa4 || a == 0x90 || a == 0xa0) return "JDM-050";
        if (a == 0xb0) return "JDM-055 (Scuf?)";
        if (a == 0xb4) return "JDM-055";
        if (IsRare(hwVer)) return "WOW!";
        return "Unknown";
    }

    private static bool IsRare(int hwVer)
    {
        int a = hwVer >> 8;
        int b = a >> 4;
        return (b == 7 && a > 0x74) || (b == 9 && a != 0x93 && a != 0x90);
    }

    public override async Task<string> GetBdAddr()
    {
        byte[] view = await ReceiveFeatureReport(0x12);
        return Utils.FormatMacFromView(view, 1);
    }

    public override async Task<NvStatus> QueryNvStatus()
    {
        try
        {
            await SendFeatureReport(0x08, new byte[] { 0xff, 0, 12 });
            byte[] data = await ReceiveFeatureReport(0x11);
            int ret = data.Length > 1 ? data[1] : -1;
            var res = new NvStatus { Device = "ds4", Code = ret };
            switch (ret)
            {
                case 1:
                    return new NvStatus { Device = "ds4", Status = "locked", Locked = true, Mode = "temporary", Code = ret };
                case 0:
                    return new NvStatus { Device = "ds4", Status = "unlocked", Locked = false, Mode = "permanent", Code = ret };
                default:
                    return new NvStatus { Device = "ds4", Status = "unknown", Locked = null, Code = ret };
            }
        }
        catch
        {
            return new NvStatus { Device = "ds4", Status = "error", Locked = null, Code = 2 };
        }
    }

    public override async Task NvsLock()
    {
        await SendFeatureReport(0xa0, new byte[] { 10, 1, 0 });
    }

    public override async Task NvsUnlock()
    {
        await SendFeatureReport(0xa0, new byte[] { 10, 2, 0x3e, 0x71, 0x7f, 0x89 });
    }

    public override async Task Flash(Action<int> progressCallback = null)
    {
        await NvsUnlock();
        await NvsLock();
    }

    public override async Task Reset()
    {
        try { await SendFeatureReport(0xa0, new byte[] { 4, 1, 0 }); }
        catch { /* ignore */ }
    }

    // ---------- Calibration ----------

    public override async Task<CalibrationResult> CalibrateSticksBegin()
    {
        try
        {
            await SendFeatureReport(0x90, new byte[] { 1, 1, 1 });
            await Utils.Sleep(200);

            uint d1 = await ReadU32(0x91);
            uint d2 = await ReadU32(0x92);
            if (d1 != 0x91010101 || d2 != 0x920101ff)
                return new CalibrationResult { Ok = false, Code = 1, D1 = d1, D2 = d2 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex)
        {
            return new CalibrationResult { Ok = false, Error = ex.Message };
        }
    }

    public override async Task<CalibrationResult> CalibrateSticksSample()
    {
        try
        {
            await SendFeatureReport(0x90, new byte[] { 3, 1, 1 });
            await Utils.Sleep(200);

            uint d1 = Utils.GetU32BE(await ReceiveFeatureReport(0x91), 0);
            uint d2 = Utils.GetU32BE(await ReceiveFeatureReport(0x92), 0);
            if (d1 != 0x91010101 || d2 != 0x920101ff)
                return new CalibrationResult { Ok = false, Code = 2, D1 = d1, D2 = d2 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex)
        {
            return new CalibrationResult { Ok = false, Error = ex.Message };
        }
    }

    public override async Task<CalibrationResult> CalibrateSticksEnd()
    {
        try
        {
            await SendFeatureReport(0x90, new byte[] { 2, 1, 1 });
            await Utils.Sleep(200);

            uint d1 = Utils.GetU32BE(await ReceiveFeatureReport(0x91), 0);
            uint d2 = Utils.GetU32BE(await ReceiveFeatureReport(0x92), 0);
            if (d1 != 0x91010102 || d2 != 0x92010101)
                return new CalibrationResult { Ok = false, Code = 3, D1 = d1, D2 = d2 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex)
        {
            return new CalibrationResult { Ok = false, Error = ex.Message };
        }
    }

    public override async Task<CalibrationResult> CalibrateRangeBegin()
    {
        try
        {
            await SendFeatureReport(0x90, new byte[] { 1, 1, 2 });
            await Utils.Sleep(200);

            uint d1 = await ReadU32(0x91);
            uint d2 = await ReadU32(0x92);
            if (d1 != 0x91010201 || d2 != 0x920102ff)
                return new CalibrationResult { Ok = false, Code = 1, D1 = d1, D2 = d2 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex)
        {
            return new CalibrationResult { Ok = false, Error = ex.Message };
        }
    }

    public override async Task<CalibrationResult> CalibrateRangeEnd()
    {
        try
        {
            await SendFeatureReport(0x90, new byte[] { 2, 1, 2 });
            await Utils.Sleep(200);

            uint d1 = Utils.GetU32BE(await ReceiveFeatureReport(0x91), 0);
            uint d2 = Utils.GetU32BE(await ReceiveFeatureReport(0x92), 0);
            if (d1 != 0x91010202 || d2 != 0x92010201)
                return new CalibrationResult { Ok = false, Code = 3, D1 = d1, D2 = d2 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex)
        {
            return new CalibrationResult { Ok = false, Error = ex.Message };
        }
    }

    private async Task<uint> ReadU32(byte reportId)
    {
        byte[] data = await ReceiveFeatureReport(reportId);
        return Utils.GetU32BE(data, 0);
    }

    // ---------- Finetune (unsupported on DS4) ----------

    public override Task<int[]> GetInMemoryModuleData() => throw new NotSupportedException("Finetune is not supported on DualShock 4.");
    public override Task WriteFinetuneData(int[] data) => throw new NotSupportedException("Finetune is not supported on DualShock 4.");

    // ---------- Output features ----------

    public override async Task SetVibration(int heavyLeft = 0, int lightRight = 0)
    {
        _rumbleLeft = (byte)Math.Clamp(heavyLeft, 0, 255);
        _rumbleRight = (byte)Math.Clamp(lightRight, 0, 255);
        await SendOutputReport();
    }

    public override async Task SetLightbarColor(int r, int g, int b)
    {
        _ledRed = (byte)Math.Clamp(r, 0, 255);
        _ledGreen = (byte)Math.Clamp(g, 0, 255);
        _ledBlue = (byte)Math.Clamp(b, 0, 255);
        await SendOutputReport();
    }

    public override async Task SetLightbarBlink(int r, int g, int b, int flashOn = 0, int flashOff = 0)
    {
        _ledRed = (byte)Math.Clamp(r, 0, 255);
        _ledGreen = (byte)Math.Clamp(g, 0, 255);
        _ledBlue = (byte)Math.Clamp(b, 0, 255);
        _ledFlashOn = (byte)Math.Clamp(flashOn, 0, 255);
        _ledFlashOff = (byte)Math.Clamp(flashOff, 0, 255);
        await SendOutputReport();
    }

    public override Task ResetLights()
    {
        _ledRed = _ledGreen = _ledBlue = _ledFlashOn = _ledFlashOff = 0;
        return SendOutputReport();
    }

    public override async Task SetSpeakerTone(string output = "speaker")
    {
        if (output == "speaker")
            throw new InvalidOperationException("DS4 does not support the built-in speaker. Use the headphone output instead.");
        // Headphone tone: no HID command, just a note for the user.
        await Task.CompletedTask;
    }

    public override List<string> GetSupportedQuickTests() =>
        new() { "usb", "buttons", "haptic", "lights", "headphone" };

    private async Task SendOutputReport()
    {
        var buf = new byte[31];
        buf[0] = 0;
        buf[1] = 0;
        buf[2] = 0x00;
        buf[3] = _rumbleRight;
        buf[4] = _rumbleLeft;
        buf[5] = _ledRed;
        buf[6] = _ledGreen;
        buf[7] = _ledBlue;
        buf[8] = _ledFlashOn;
        buf[9] = _ledFlashOff;

        Device.SendOutputReport(USB_REPORT_ID, buf);
        await Utils.Sleep(0);
    }

    public override BatteryInfo ParseBatteryStatus(byte[] data)
    {
        if (data.Length < 30)
            return new BatteryInfo { ChargeLevel = 0, IsError = true };

        int bat = data[29];
        int batData = bat & 0x0f;
        int batStatus = (bat >> 4) & 1;
        bool cableConnected = batStatus == 1;

        int chargeLevel;
        bool isCharging = false;
        bool isError = false;

        if (cableConnected)
        {
            if (batData < 10)
            {
                chargeLevel = Math.Min(batData * 10 + 5, 100);
                isCharging = true;
            }
            else if (batData == 10)
            {
                chargeLevel = 100;
                isCharging = true;
            }
            else if (batData == 11)
            {
                chargeLevel = 100;
            }
            else
            {
                chargeLevel = 0;
                isError = true;
            }
        }
        else
        {
            chargeLevel = batData < 10 ? batData * 10 + 5 : 100;
        }

        return new BatteryInfo { ChargeLevel = chargeLevel, CableConnected = cableConnected, IsCharging = isCharging, IsError = isError };
    }
}
