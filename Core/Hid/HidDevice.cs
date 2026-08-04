using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace DualShockTools.Core.Hid;

/// <summary>
/// An opened HID device handle. Wraps CreateFile + HidD_* and provides an
/// asynchronous input-report reader with the same semantics as the WebHID API.
/// </summary>
public sealed class HidDevice : IDisposable
{
    private const int MaxStringLength = 256;

    private IntPtr _handle;
    private readonly object _readLock = new();
    private Thread _readerThread;
    private volatile bool _reading;
    private readonly ManualResetEvent _readCancelEvent = new(false);
    private bool _disposed;

    public HidDeviceInfo Info { get; }
    public bool IsOpen => _handle != IntPtr.Zero;

    public event Action<byte[]> InputReportReceived;

    private HidDevice(HidDeviceInfo info)
    {
        Info = info;
    }

    /// <summary>
    /// Opens a HID device by path with read/write access and overlapped I/O.
    /// </summary>
    public static HidDevice Open(HidDeviceInfo info, bool exclusive = false)
    {
        uint access = HidApi.GENERIC_READ | HidApi.GENERIC_WRITE;
        uint share = exclusive ? 0u : (HidApi.FILE_SHARE_READ | HidApi.FILE_SHARE_WRITE);

        IntPtr handle = HidApi.CreateFile(
            info.DevicePath,
            access,
            share,
            IntPtr.Zero,
            HidApi.OPEN_EXISTING,
            HidApi.FILE_FLAG_OVERLAPPED,
            IntPtr.Zero);

        if (handle == IntPtr.Zero || handle == new IntPtr(-1))
            throw new InvalidOperationException($"Failed to open HID device (Win32 error {Marshal.GetLastWin32Error()}). " +
                                                "The device may already be in use by another application.");

        return new HidDevice(info) { _handle = handle };
    }

    // ---------- Feature reports ----------

    /// <summary>
    /// Sends a feature report. <paramref name="data"/> excludes the report ID byte;
    /// the report ID is prepended automatically. The buffer is zero-padded to the
    /// device feature-report length, mirroring the WebHID implementation.
    /// </summary>
    public void SendFeatureReport(byte reportId, byte[] data)
    {
        EnsureOpen();

        int dataLength = Math.Max(1, Info.FeatureReportByteLength - 1);
        int length = Math.Min(data?.Length ?? 0, dataLength);

        var buffer = new byte[dataLength + 1];
        buffer[0] = reportId;
        if (data != null)
            Array.Copy(data, 0, buffer, 1, length);

        if (!HidApi.HidD_SetFeature(_handle, buffer, buffer.Length))
            throw new InvalidOperationException("HidD_SetFeature failed (Win32 error " + Marshal.GetLastWin32Error() + ")");
    }

    /// <summary>
    /// Receives a feature report. The returned buffer includes the report ID at index 0
    /// (WebHID layout).
    /// </summary>
    public byte[] ReceiveFeatureReport(byte reportId)
    {
        EnsureOpen();

        int dataLength = Math.Max(1, Info.FeatureReportByteLength - 1);
        var buffer = new byte[dataLength + 1];
        buffer[0] = reportId;

        if (!HidApi.HidD_GetFeature(_handle, buffer, buffer.Length))
            throw new InvalidOperationException("HidD_GetFeature failed (Win32 error " + Marshal.GetLastWin32Error() + ")");

        return buffer;
    }

    /// <summary>
    /// Sends an output report. <paramref name="data"/> excludes the report ID byte.
    /// </summary>
    public void SendOutputReport(byte reportId, byte[] data)
    {
        EnsureOpen();

        var buffer = new byte[1 + (data?.Length ?? 0)];
        buffer[0] = reportId;
        if (data != null)
            Array.Copy(data, 0, buffer, 1, data.Length);

        WriteOutputReport(buffer);
    }

    /// <summary>Sends a raw output report buffer (buffer[0] = report ID).</summary>
    public void SendRawOutputReport(byte[] buffer)
    {
        EnsureOpen();
        WriteOutputReport(buffer);
    }

    /// <summary>
    /// Writes an output report via WriteFile + OVERLAPPED. HidD_SetOutputReport is
    /// avoided because it fails (ERROR_GEN_FAILURE) on some interfaces (e.g. the DS5
    /// gamepad interface), while WriteFile works.
    /// </summary>
    private void WriteOutputReport(byte[] buffer)
    {
        var overlapped = new NativeOverlapped();
        if (HidApi.WriteFile(_handle, buffer, buffer.Length, out _, ref overlapped))
            return;

        int error = (int)Marshal.GetLastWin32Error();
        if (error == HidApi.ERROR_IO_PENDING)
        {
            if (HidApi.GetOverlappedResult(_handle, ref overlapped, out _, true))
                return;
            error = (int)Marshal.GetLastWin32Error();
        }

        throw new InvalidOperationException("WriteFile failed (Win32 error " + error + ")");
    }

    // ---------- Input report reader ----------

    /// <summary>
    /// Starts the background input-report reader thread. The device must have been
    /// opened with <see cref="Open"/>. Input reports are raised through
    /// <see cref="InputReportReceived"/>; when the device uses report IDs the leading
    /// ID byte is stripped, matching the WebHID semantics used by the controller parsers.
    /// </summary>
    public void StartReading()
    {
        EnsureOpen();
        if (_reading) return;

        _reading = true;
        _readCancelEvent.Reset();
        _readerThread = new Thread(ReaderLoop)
        {
            IsBackground = true,
            Name = "HID input reader"
        };
        _readerThread.Start();
    }

    public void StopReading()
    {
        if (!_reading) return;

        _reading = false;
        try
        {
            var ov = new NativeOverlapped();
            HidApi.CancelIoEx(_handle, ref ov);
        }
        catch
        {
            // ignore
        }
        _readCancelEvent.Set();
        _readerThread?.Join(500);
        _readerThread = null;
    }

    private void ReaderLoop()
    {
        var buffer = new byte[Math.Max(1, (int)Info.InputReportByteLength)];

        while (_reading && _handle != IntPtr.Zero)
        {
            var overlapped = new NativeOverlapped();
            _readCancelEvent.Reset();

            bool immediate = HidApi.ReadFile(_handle, buffer, buffer.Length, out _, ref overlapped);
            if (immediate)
            {
                OnReport(buffer);
                continue;
            }

            int err = (int)Marshal.GetLastWin32Error();
            if (err != HidApi.ERROR_IO_PENDING)
                break;

            // Wait for completion or cancellation
            while (_reading)
            {
                bool signaled = _readCancelEvent.WaitOne(50);
                if (signaled)
                {
                    // Cancelled: pending read was aborted
                    break;
                }

                if (HidApi.GetOverlappedResult(_handle, ref overlapped, out int bytes, false))
                {
                    if (bytes > 0)
                        OnReport(buffer);
                    break;
                }
                else
                {
                    int status = (int)Marshal.GetLastWin32Error();
                    if (status == HidApi.ERROR_IO_PENDING || status == HidApi.ERROR_SUCCESS)
                        continue;
                    // read error
                    break;
                }
            }
        }
    }

    private void OnReport(byte[] buffer)
    {
        if (Info.UsesReportId && buffer.Length > 1)
        {
            var body = new byte[buffer.Length - 1];
            Array.Copy(buffer, 1, body, 0, body.Length);
            InputReportReceived?.Invoke(body);
        }
        else
        {
            var copy = new byte[buffer.Length];
            Array.Copy(buffer, copy, buffer.Length);
            InputReportReceived?.Invoke(copy);
        }
    }

    // ---------- Info ----------

    /// <summary>Reads device info (VID/PID, strings, report sizes) from a path.</summary>
    public static HidDeviceInfo ReadInfo(string devicePath)
    {
        IntPtr handle = HidApi.CreateFile(
            devicePath, 0,
            HidApi.FILE_SHARE_READ | HidApi.FILE_SHARE_WRITE,
            IntPtr.Zero, HidApi.OPEN_EXISTING, 0, IntPtr.Zero);

        if (handle == IntPtr.Zero || handle == new IntPtr(-1))
            return null;

        try
        {
            var attributes = new HidApi.HIDD_ATTRIBUTES { Size = Marshal.SizeOf<HidApi.HIDD_ATTRIBUTES>() };
            if (!HidApi.HidD_GetAttributes(handle, out attributes))
                return null;

            var info = new HidDeviceInfo
            {
                DevicePath = devicePath,
                VendorId = attributes.VendorID,
                ProductId = attributes.ProductID,
                Version = attributes.VersionNumber,
                Manufacturer = GetString(handle, HidApi.HidD_GetManufacturerString),
                Product = GetString(handle, HidApi.HidD_GetProductString),
                SerialNumber = GetString(handle, HidApi.HidD_GetSerialNumberString),
            };

            IntPtr preparsed = IntPtr.Zero;
            if (HidApi.HidD_GetPreparsedData(handle, out preparsed) && preparsed != IntPtr.Zero)
            {
                try
                {
                    if (HidApi.HidP_GetCaps(preparsed, out var caps))
                    {
                        bool usesReportId = InputUsesReportId(preparsed, caps);
                        info = new HidDeviceInfo
                        {
                            DevicePath = devicePath,
                            VendorId = attributes.VendorID,
                            ProductId = attributes.ProductID,
                            Version = attributes.VersionNumber,
                            Manufacturer = info.Manufacturer,
                            Product = info.Product,
                            SerialNumber = info.SerialNumber,
                            InputReportByteLength = caps.InputReportByteLength,
                            OutputReportByteLength = caps.OutputReportByteLength,
                            FeatureReportByteLength = caps.FeatureReportByteLength,
                            UsagePage = caps.UsagePage,
                            Usage = caps.Usage,
                            UsesReportId = usesReportId,
                        };
                    }
                }
                finally
                {
                    HidApi.HidD_FreePreparsedData(preparsed);
                }
            }

            return info;
        }
        finally
        {
            HidApi.CloseHandle(handle);
        }
    }

    private static bool InputUsesReportId(IntPtr preparsed, HidApi.HIDP_CAPS caps)
    {
        if (caps.NumberInputValueCaps <= 0)
            return false;

        int count = caps.NumberInputValueCaps;
        int capSize = Marshal.SizeOf<HidApi.HIDP_VALUE_CAPS>();
        IntPtr capBuffer = Marshal.AllocHGlobal(capSize * count);
        try
        {
            int status = HidApi.HidP_GetValueCaps(HidApi.HIDP_INPUT, capBuffer, ref count, preparsed);
            if (status != HidApi.HIDP_STATUS_SUCCESS || count <= 0)
                return false;

            for (int i = 0; i < count; i++)
            {
                var cap = Marshal.PtrToStructure<HidApi.HIDP_VALUE_CAPS>(capBuffer + i * capSize);
                if (cap.ReportID != 0)
                    return true;
            }
            return false;
        }
        finally
        {
            Marshal.FreeHGlobal(capBuffer);
        }
    }

    private static string GetString(IntPtr handle, Func<IntPtr, char[], int, bool> getter)
    {
        var chars = new char[MaxStringLength];
        if (getter(handle, chars, chars.Length))
        {
            string s = new string(chars);
            int nul = s.IndexOf('\0');
            if (nul >= 0) s = s.Substring(0, nul);
            return s;
        }
        return "";
    }

    private void EnsureOpen()
    {
        if (_handle == IntPtr.Zero || _handle == new IntPtr(-1))
            throw new InvalidOperationException("HID device is not open.");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        StopReading();

        if (_handle != IntPtr.Zero && _handle != new IntPtr(-1))
        {
            HidApi.CloseHandle(_handle);
            _handle = IntPtr.Zero;
        }

        _readCancelEvent.Dispose();
    }
}
