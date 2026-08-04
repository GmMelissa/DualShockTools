namespace DualShockTools.Core.Hid;

/// <summary>Static information about a HID device (before opening it).</summary>
public sealed class HidDeviceInfo
{
    public string DevicePath { get; init; }
    public ushort VendorId { get; init; }
    public ushort ProductId { get; init; }
    public ushort Version { get; init; }
    public string Manufacturer { get; init; } = "";
    public string Product { get; init; } = "";
    public string SerialNumber { get; init; } = "";
    public ushort InputReportByteLength { get; init; }
    public ushort OutputReportByteLength { get; init; }
    public ushort FeatureReportByteLength { get; init; }
    public ushort UsagePage { get; init; }
    public ushort Usage { get; init; }

    /// <summary>True when input reports include a leading report ID byte that must be stripped.</summary>
    public bool UsesReportId { get; init; }

    public override string ToString()
    {
        var name = string.IsNullOrWhiteSpace(Product) ? $"0x{VendorId:X4}:0x{ProductId:X4}" : Product;
        if (!string.IsNullOrWhiteSpace(SerialNumber))
            name += $" (SN: {SerialNumber})";
        return name;
    }
}
