using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DualShockTools.Core.Controller;

/// <summary>DualSense Edge controller protocol - same as DS5 but with the extra module
/// unlock/lock/store workflow for writing finetune data, and its own 12-bit max.</summary>
public sealed class Ds5EdgeController : Ds5Controller
{
    public Ds5EdgeController(Hid.HidDevice device) : base(device)
    {
    }

    public override string Model => "DS5_Edge";
    public override int FinetuneMaxValue => 4095;

    public override async Task<List<InfoItem>> GetInfo()
    {
        var items = await base.GetInfo();
        try
        {
            string[] barcodes = await GetBarcode();
            items.Add(new InfoItem { Key = "Left Module Barcode", Value = string.IsNullOrEmpty(barcodes[1]) ? "Unknown" : barcodes[1], Category = "fw" });
            items.Add(new InfoItem { Key = "Right Module Barcode", Value = string.IsNullOrEmpty(barcodes[0]) ? "Unknown" : barcodes[0], Category = "fw" });
        }
        catch
        {
            // ignore module read errors
        }
        return items;
    }

    public async Task<string[]> GetBarcode()
    {
        await SendFeatureReport(0x80, new byte[] { 21, 34, 0 });
        await Utils.Sleep(100);
        byte[] r = await ReceiveFeatureReport(0x81);
        string rBc = Utils.Ascii(r, 21, 17);

        await SendFeatureReport(0x80, new byte[] { 21, 34, 1 });
        await Utils.Sleep(100);
        byte[] l = await ReceiveFeatureReport(0x81);
        string lBc = Utils.Ascii(l, 21, 17);

        return new[] { lBc, rBc };
    }

    public override async Task Flash(Action<int> progressCallback = null)
    {
        progressCallback?.Invoke(0);
        await Utils.Sleep(100);
        progressCallback?.Invoke(10);

        await UnlockModule(0);
        progressCallback?.Invoke(15);
        await UnlockModule(1);
        progressCallback?.Invoke(30);

        await NvsUnlock();
        await Utils.Sleep(50);
        progressCallback?.Invoke(45);

        int[] data = await GetInMemoryModuleData();
        await Utils.Sleep(50);
        progressCallback?.Invoke(60);
        await WriteFinetuneData(data);

        await Utils.Sleep(100);

        await LockModule(0);
        progressCallback?.Invoke(80);
        await LockModule(1);
        progressCallback?.Invoke(100);

        await Utils.Sleep(100);
        await NvsLock();
        await Utils.Sleep(250);
    }

    private async Task UnlockModule(int i)
    {
        await SendFeatureReport(0x80, new byte[] { 21, 6, (byte)i, 11 });
        await Utils.Sleep(200);
        if (!await WaitUntilWritten(new byte[] { 21, 6, 2 }))
            throw new InvalidOperationException("Cannot unlock " + (i == 0 ? "left" : "right") + " module");
    }

    private async Task LockModule(int i)
    {
        await SendFeatureReport(0x80, new byte[] { 21, 4, (byte)i, 8 });
        await Utils.Sleep(200);
        if (!await WaitUntilWritten(new byte[] { 21, 4, 2 }))
            throw new InvalidOperationException("Cannot lock " + (i == 0 ? "left" : "right") + " module");
    }

    private async Task<bool> WaitUntilWritten(byte[] expected)
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            byte[] data = await ReceiveFeatureReport(0x81);
            bool allMatch = true;
            for (int i = 0; i < expected.Length; i++)
            {
                if (data.Length <= 1 + i || data[1 + i] != expected[i])
                {
                    allMatch = false;
                    break;
                }
            }
            if (allMatch) return true;
            await Utils.Sleep(50);
        }
        return false;
    }

    public override async Task<CalibrationResult> CalibrateSticksEnd()
    {
        try
        {
            await SendFeatureReport(0x82, new byte[] { 2, 1, 1 });
            byte[] data = await ReceiveFeatureReport(0x83);
            uint d1 = Utils.GetU32BE(data, 0);
            if (d1 != 0x83010101)
                return new CalibrationResult { Ok = false, Code = 4, D1 = d1 };

            await SendFeatureReport(0x82, new byte[] { 2, 1, 1 });
            data = await ReceiveFeatureReport(0x83);
            d1 = Utils.GetU32BE(data, 0);
            if (d1 != 0x83010103 && d1 != 0x83010312)
                return new CalibrationResult { Ok = false, Code = 5, D1 = d1 };

            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex) { return new CalibrationResult { Ok = false, Error = ex.Message }; }
    }

    public override async Task<CalibrationResult> CalibrateRangeEnd()
    {
        try
        {
            await SendFeatureReport(0x82, new byte[] { 2, 1, 2 });
            byte[] data = await ReceiveFeatureReport(0x83);
            uint d1 = Utils.GetU32BE(data, 0);
            if (d1 != 0x83010201)
                return new CalibrationResult { Ok = false, Code = 4, D1 = d1 };

            await SendFeatureReport(0x82, new byte[] { 2, 1, 2 });
            data = await ReceiveFeatureReport(0x83);
            d1 = Utils.GetU32BE(data, 0);
            if (d1 != 0x83010203)
                return new CalibrationResult { Ok = false, Code = 5, D1 = d1 };

            return new CalibrationResult { Ok = true };
        }
        catch (Exception ex) { return new CalibrationResult { Ok = false, Error = ex.Message }; }
    }

    public override async Task<int[]> GetInMemoryModuleData()
    {
        // DualSense Edge uses parameter 4 instead of 2
        await SendFeatureReport(0x80, new byte[] { 12, 4 });
        await Utils.Sleep(100);
        byte[] data = await ReceiveFeatureReport(0x81);
        if (data.Length < 4 || data[0] != 129 || data[1] != 12 || (data[2] != 2 && data[2] != 4) || data[3] != 2)
            return null;

        var result = new int[12];
        for (int i = 0; i < 12; i++)
            result[i] = Utils.GetU16LE(data, 4 + i * 2);
        return result;
    }
}
