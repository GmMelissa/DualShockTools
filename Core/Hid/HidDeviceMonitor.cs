using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace DualShockTools.Core.Hid;

/// <summary>
/// Enumerates HID devices and polls for plug/unplug events (hot-plug monitoring).
/// Uses polling because HID class driver notifications can miss the "ghosted"
/// reload that happens after a calibration report is written to a controller.
/// </summary>
public sealed class HidDeviceMonitor : IDisposable
{
    private readonly Guid _hidGuid;
    private readonly object _lock = new();
    private readonly System.Threading.Timer _timer;
    private readonly Dictionary<string, HidDeviceInfo> _known = new(StringComparer.OrdinalIgnoreCase);
    private bool _disposed;

    public HidDeviceMonitor()
    {
        HidApi.HidD_GetHidGuid(out _hidGuid);
        _timer = new System.Threading.Timer(Poll, null, Timeout.Infinite, Timeout.Infinite);
    }

    /// <summary>Fired when a device matching the filter is plugged in.</summary>
    public event Action<HidDeviceInfo> DeviceAdded;

    /// <summary>Fired when a device matching the filter is unplugged.</summary>
    public event Action<HidDeviceInfo> DeviceRemoved;

    /// <summary>Called after every poll; a good place to refresh the UI.</summary>
    public event Action Polled;

    public void Start()
    {
        _timer.Change(0, 500);
    }

    /// <summary>True when the given VID/PID (optionally serial) is currently plugged in.</summary>
    public bool IsPluggedIn(ushort vendorId, ushort productId, string serialNumber = null)
    {
        lock (_lock)
        {
            return _known.Values.Any(d =>
                d.VendorId == vendorId && d.ProductId == productId &&
                (serialNumber == null || string.Equals(d.SerialNumber, serialNumber, StringComparison.OrdinalIgnoreCase)));
        }
    }

    /// <summary>Gets all currently-known devices.</summary>
    public IReadOnlyList<HidDeviceInfo> Snapshot()
    {
        lock (_lock)
        {
            return _known.Values.ToList();
        }
    }

    /// <summary>Gets devices matching a VID/PID filter.</summary>
    public IReadOnlyList<HidDeviceInfo> Find(ushort vendorId, ushort productId)
    {
        lock (_lock)
        {
            return _known.Values.Where(d => d.VendorId == vendorId && d.ProductId == productId).ToList();
        }
    }

    private void Poll(object state)
    {
        try
        {
            var found = Enumerate();
            var foundKeys = new HashSet<string>(found.Keys, StringComparer.OrdinalIgnoreCase);
            var added = new List<HidDeviceInfo>();
            var removed = new List<HidDeviceInfo>();

            lock (_lock)
            {
                foreach (var kv in found)
                {
                    if (!_known.ContainsKey(kv.Key))
                    {
                        _known[kv.Key] = kv.Value;
                        added.Add(kv.Value);
                    }
                }

                foreach (var kv in _known.ToList())
                {
                    if (!foundKeys.Contains(kv.Key))
                    {
                        _known.Remove(kv.Key);
                        removed.Add(kv.Value);
                    }
                }
            }

            foreach (var info in added)
                DeviceAdded?.Invoke(info);
            foreach (var info in removed)
                DeviceRemoved?.Invoke(info);

            Polled?.Invoke();
        }
        catch (Exception ex)
        {
            Debug.WriteLine("HidDeviceMonitor.Poll failed: " + ex.Message);
        }
    }

    private Dictionary<string, HidDeviceInfo> Enumerate()
    {
        var result = new Dictionary<string, HidDeviceInfo>(StringComparer.OrdinalIgnoreCase);

        IntPtr deviceInfoSet = IntPtr.Zero;
        try
        {
            Guid guid = _hidGuid;
            deviceInfoSet = HidApi.SetupDiGetClassDevs(
                ref guid,
                null,
                IntPtr.Zero,
                HidApi.DIGCF_PRESENT | HidApi.DIGCF_DEVICEINTERFACE);

            if (deviceInfoSet == IntPtr.Zero || deviceInfoSet == new IntPtr(-1))
                return result;

            var devInterfaceData = new HidApi.SP_DEVICE_INTERFACE_DATA
            {
                cbSize = Marshal.SizeOf<HidApi.SP_DEVICE_INTERFACE_DATA>()
            };

            uint index = 0;
            while (HidApi.SetupDiEnumDeviceInterfaces(deviceInfoSet, IntPtr.Zero, ref guid, index, ref devInterfaceData))
            {
                index++;

                if (!HidApi.SetupDiGetDeviceInterfaceDetail(deviceInfoSet, ref devInterfaceData, IntPtr.Zero, 0, out uint requiredSize, IntPtr.Zero))
                {
                    int err = System.Runtime.InteropServices.Marshal.GetLastWin32Error();
                    if (err != 122) // ERROR_INSUFFICIENT_BUFFER
                        continue;
                }

                IntPtr detailBuffer = IntPtr.Zero;
                try
                {
                    detailBuffer = System.Runtime.InteropServices.Marshal.AllocHGlobal((int)requiredSize);
                    System.Runtime.InteropServices.Marshal.WriteInt32(detailBuffer, Marshal.SizeOf<HidApi.SP_DEVICE_INTERFACE_DETAIL_DATA>());

                    if (!HidApi.SetupDiGetDeviceInterfaceDetail(
                            deviceInfoSet, ref devInterfaceData, detailBuffer, requiredSize, out _, IntPtr.Zero))
                        continue;

                    long addr = detailBuffer.ToInt64();
                    long pathOffset = Marshal.OffsetOf<HidApi.SP_DEVICE_INTERFACE_DETAIL_DATA>("DevicePath").ToInt64();
                    string path = System.Runtime.InteropServices.Marshal.PtrToStringUni(new IntPtr(addr + pathOffset));
                    if (string.IsNullOrWhiteSpace(path))
                        continue;

                    var info = HidDevice.ReadInfo(path);
                    if (info == null || info.VendorId == 0 || info.ProductId == 0)
                        continue;

                    result[info.DevicePath] = info;
                }
                finally
                {
                    if (detailBuffer != IntPtr.Zero)
                        System.Runtime.InteropServices.Marshal.FreeHGlobal(detailBuffer);
                }

                devInterfaceData.cbSize = Marshal.SizeOf<HidApi.SP_DEVICE_INTERFACE_DATA>();
            }
        }
        finally
        {
            if (deviceInfoSet != IntPtr.Zero && deviceInfoSet != new IntPtr(-1))
                HidApi.SetupDiDestroyDeviceInfoList(deviceInfoSet);
        }

        return result;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _timer.Dispose();
        lock (_lock) _known.Clear();
    }
}
