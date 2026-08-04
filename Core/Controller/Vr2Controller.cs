using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DualShockTools.Core.Controller;

/// <summary>PS VR2 Sense controller protocol - single stick, uses DS5-style feature reports.</summary>
public sealed class Vr2Controller : Ds5Controller
{
    private readonly bool _isLeft;

    public Vr2Controller(Hid.HidDevice device, bool isLeft) : base(device)
    {
        _isLeft = isLeft;
    }

    public override string Model => "VR2";
    public override bool SupportsFinetune => false;
    public override bool SupportsCalibrationHistory => false;
    public override int NumberOfSticks => 1;

    public override InputConfig GetInputConfig() => new()
    {
        ButtonMap = new List<ButtonMapEntry>
        {
            new() { Name = "square", Byte = 9, Mask = 0x10 },
            new() { Name = "cross", Byte = 9, Mask = 0x20 },
            new() { Name = "circle", Byte = 9, Mask = 0x40 },
            new() { Name = "triangle", Byte = 9, Mask = 0x80 },
            new() { Name = "l1", Byte = 9, Mask = 0x10 },
            new() { Name = "r1", Byte = 9, Mask = 0x20 },
            new() { Name = "l2", Byte = 4, Mask = 0xff },
            new() { Name = "r2", Byte = 4, Mask = 0xff },
            new() { Name = "create", Byte = 10, Mask = 0x01 },
            new() { Name = "options", Byte = 10, Mask = 0x02 },
            new() { Name = "l3", Byte = 10, Mask = 0x04 },
            new() { Name = "r3", Byte = 10, Mask = 0x08 },
            new() { Name = "ps", Byte = 10, Mask = 0x10 },
        },
        DpadByte = 7,
        L2AnalogByte = 4,
        R2AnalogByte = 4,
        TouchpadOffset = 32,
    };

    public override async Task<List<InfoItem>> GetInfo()
    {
        var items = new List<InfoItem>();

        byte[] view = await ReceiveFeatureReport(0x20);
        if (view.Length != 64)
            throw new InvalidOperationException("Invalid response for vr2_info");

        string buildDate = Utils.Ascii(view, 1, 11);
        string buildTime = Utils.Ascii(view, 12, 8);
        uint hwInfo = Utils.GetU32LE(view, 24);
        uint fwVersion = Utils.GetU32LE(view, 28);
        uint fwV1 = Utils.GetU32LE(view, 48);
        uint fwV2 = Utils.GetU32LE(view, 52);
        uint fwV3 = Utils.GetU32LE(view, 56);

        string serialNumber = await GetSerialNumber();

        items.Add(new InfoItem { Key = "Serial Number", Value = serialNumber, Category = "hw", Copyable = true });
        items.Add(new InfoItem { Key = "Board Model", Value = HwToBoardModel(hwInfo), Category = "hw", Copyable = true });

        items.Add(new InfoItem { Key = "FW Build Date", Value = buildDate + " " + buildTime, Category = "fw" });
        items.Add(new InfoItem { Key = "HW Model", Value = "0x" + Utils.Dec2Hex32(hwInfo), Category = "hw", IsExtra = true });
        items.Add(new InfoItem { Key = "FW Version", Value = "0x" + Utils.Dec2Hex32(fwVersion), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "SBL FW Version", Value = "0x" + Utils.Dec2Hex32(fwV1), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "Venom FW Version", Value = "0x" + Utils.Dec2Hex32(fwV2), Category = "fw", IsExtra = true });
        items.Add(new InfoItem { Key = "Spider FW Version", Value = "0x" + Utils.Dec2Hex32(fwV3), Category = "fw", IsExtra = true });

        string bdAddr = await GetBdAddr();
        items.Add(new InfoItem { Key = "Bluetooth Address", Value = bdAddr, Category = "hw", IsExtra = true });

        return items;
    }

    public override async Task<CalibrationResult> CalibrateSticksBegin()
    {
        try
        {
            await SendFeatureReport(0x82, new byte[] { 1, 1, 1, (byte)(_isLeft ? 0 : 1) });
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
            await SendFeatureReport(0x82, new byte[] { 3, 1, 1, (byte)(_isLeft ? 0 : 1) });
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
            await SendFeatureReport(0x82, new byte[] { 2, 1, 1, (byte)(_isLeft ? 0 : 1) });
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
            await SendFeatureReport(0x82, new byte[] { 1, 1, 2, (byte)(_isLeft ? 0 : 1) });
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
            await SendFeatureReport(0x82, new byte[] { 2, 1, 2, (byte)(_isLeft ? 0 : 1) });
            uint d1 = Utils.GetU32BE(await ReceiveFeatureReport(0x83), 0);
            if (d1 != 0x83010202) return new CalibrationResult { Ok = false, D1 = d1 };
            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex) { return new CalibrationResult { Ok = false, Error = ex.Message }; }
    }

    public override List<string> GetSupportedQuickTests() =>
        new() { "usb", "buttons", "haptic", "lights", "headphone" };

    public override async Task SetSpeakerTone(string output = "speaker")
    {
        // VR2 controllers do not have a speaker - test succeeds silently
        await Task.CompletedTask;
    }
}
