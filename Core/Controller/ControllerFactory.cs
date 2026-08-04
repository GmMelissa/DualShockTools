using System.Collections.Generic;
using DualShockTools.Core.Hid;

namespace DualShockTools.Core.Controller;

/// <summary>Maps USB VID/PID pairs to controller protocol implementations.</summary>
public static class ControllerFactory
{
    public const ushort SonyVid = 0x054C;

    public static readonly Dictionary<ushort, string> SupportedPids = new()
    {
        [0x05C4] = "DS4 v1",
        [0x09CC] = "DS4 v2",
        [0x0CE6] = "DS5",
        [0x0DF2] = "DS5 Edge",
        [0x0E45] = "PSVR2 Left",
        [0x0E46] = "PSVR2 Right",
    };

    /// <summary>Returns true if the device (by VID/PID) is a supported Sony controller.</summary>
    public static bool IsSupported(HidDeviceInfo device)
    {
        return device.VendorId == SonyVid && SupportedPids.ContainsKey(device.ProductId);
    }

    /// <summary>Creates a controller instance for the given HID device.</summary>
    public static BaseController Create(HidDevice device)
    {
        ushort vid = device.Info.VendorId;
        ushort pid = device.Info.ProductId;

        switch (pid)
        {
            case 0x05C4:
            case 0x09CC:
                return new Ds4Controller(device);
            case 0x0CE6:
                return new Ds5Controller(device);
            case 0x0DF2:
                return new Ds5EdgeController(device);
            case 0x0E45:
                return new Vr2Controller(device, isLeft: true);
            case 0x0E46:
                return new Vr2Controller(device, isLeft: false);
            default:
                throw new System.NotSupportedException($"Unsupported product ID 0x{pid:X4}");
        }
    }

    public static string GetModelName(ushort pid)
    {
        return SupportedPids.TryGetValue(pid, out string name) ? name : "Unknown";
    }
}
