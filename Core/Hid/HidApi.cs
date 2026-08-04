using System;
using System.Runtime.InteropServices;

namespace DualShockTools.Core.Hid;

/// <summary>
/// P/Invoke declarations for the Windows HID API (hid.dll, setupapi.dll, kernel32.dll).
/// No external NuGet packages are required.
/// </summary>
internal static class HidApi
{
    // ---------- hid.dll ----------

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern void HidD_GetHidGuid(out Guid hidGuid);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_GetAttributes(IntPtr device, out HIDD_ATTRIBUTES attributes);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_GetPreparsedData(IntPtr device, out IntPtr preparsedData);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_FreePreparsedData(IntPtr preparsedData);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_GetFeature(IntPtr device, [In, Out] byte[] reportBuffer, int reportBufferLength);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_SetFeature(IntPtr device, [In] byte[] reportBuffer, int reportBufferLength);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_SetOutputReport(IntPtr device, [In] byte[] reportBuffer, int reportBufferLength);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_GetSerialNumberString(IntPtr device, [Out] char[] buffer, int bufferLength);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_GetManufacturerString(IntPtr device, [Out] char[] buffer, int bufferLength);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_GetProductString(IntPtr device, [Out] char[] buffer, int bufferLength);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidD_GetIndexedString(IntPtr device, int stringIndex, [Out] char[] buffer, int bufferLength);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern bool HidP_GetCaps(IntPtr preparsedData, out HIDP_CAPS capabilities);

    [DllImport("hid.dll", SetLastError = true)]
    internal static extern int HidP_GetValueCaps(
        int reportType,
        IntPtr valueCaps,
        ref int valueCapsLength,
        IntPtr preparsedData);

    // ---------- kernel32 ----------

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    internal static extern IntPtr CreateFile(
        string lpFileName,
        uint dwDesiredAccess,
        uint dwShareMode,
        IntPtr lpSecurityAttributes,
        uint dwCreationDisposition,
        uint dwFlagsAndAttributes,
        IntPtr hTemplateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool CloseHandle(IntPtr hObject);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool ReadFile(
        IntPtr hFile,
        [Out] byte[] lpBuffer,
        int nNumberOfBytesToRead,
        out int lpNumberOfBytesRead,
        IntPtr lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool ReadFile(
        IntPtr hFile,
        [Out] byte[] lpBuffer,
        int nNumberOfBytesToRead,
        out int lpNumberOfBytesRead,
        ref NativeOverlapped lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool WriteFile(
        IntPtr hFile,
        byte[] lpBuffer,
        int nNumberOfBytesToWrite,
        out int lpNumberOfBytesWritten,
        IntPtr lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool WriteFile(
        IntPtr hFile,
        byte[] lpBuffer,
        int nNumberOfBytesToWrite,
        out int lpNumberOfBytesWritten,
        ref NativeOverlapped lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool CancelIoEx(IntPtr hFile, ref NativeOverlapped lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool GetOverlappedResult(
        IntPtr hFile,
        ref NativeOverlapped lpOverlapped,
        out int lpNumberOfBytesTransferred,
        bool bWait);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern uint GetLastError();

    // ---------- setupapi ----------

    [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    internal static extern IntPtr SetupDiGetClassDevs(
        ref Guid classGuid,
        string enumerator,
        IntPtr hwndParent,
        uint flags);

    [DllImport("setupapi.dll", SetLastError = true)]
    internal static extern bool SetupDiEnumDeviceInterfaces(
        IntPtr deviceInfoSet,
        IntPtr deviceInfoData,
        ref Guid interfaceClassGuid,
        uint memberIndex,
        ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData);

    [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    internal static extern bool SetupDiGetDeviceInterfaceDetail(
        IntPtr deviceInfoSet,
        ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData,
        IntPtr deviceInterfaceDetailData,
        uint deviceInterfaceDetailDataSize,
        out uint requiredSize,
        IntPtr deviceInfoData);

    [DllImport("setupapi.dll", SetLastError = true)]
    internal static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

    // ---------- Constants ----------

    internal const uint DIGCF_PRESENT = 0x2;
    internal const uint DIGCF_DEVICEINTERFACE = 0x10;

    internal const uint GENERIC_READ = 0x80000000;
    internal const uint GENERIC_WRITE = 0x40000000;
    internal const uint FILE_SHARE_READ = 0x1;
    internal const uint FILE_SHARE_WRITE = 0x2;
    internal const uint OPEN_EXISTING = 3;
    internal const uint FILE_FLAG_OVERLAPPED = 0x40000000;
    internal const uint FILE_FLAG_BACKUP_SEMANTICS = 0x02000000;

    internal const int HIDP_INPUT = 0;
    internal const int HIDP_OUTPUT = 1;
    internal const int HIDP_FEATURE = 2;

    internal const int ERROR_IO_PENDING = 997;
    internal const int ERROR_SUCCESS = 0;
    internal const int WAIT_OBJECT_0 = 0;
    internal const int HIDP_STATUS_SUCCESS = 0x00110000;

    /// <summary>HID device attributes (VID/PID/version).</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct HIDD_ATTRIBUTES
    {
        internal int Size;
        internal ushort VendorID;
        internal ushort ProductID;
        internal ushort VersionNumber;
    }

    /// <summary>HIDP_CAPS structure - report byte lengths and counts.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct HIDP_CAPS
    {
        internal ushort Usage;
        internal ushort UsagePage;
        internal ushort InputReportByteLength;
        internal ushort OutputReportByteLength;
        internal ushort FeatureReportByteLength;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
        internal ushort[] Reserved;
        internal ushort NumberLinkCollectionNodes;
        internal ushort NumberInputButtonCaps;
        internal ushort NumberInputValueCaps;
        internal ushort NumberInputDataIndices;
        internal ushort NumberOutputButtonCaps;
        internal ushort NumberOutputValueCaps;
        internal ushort NumberOutputDataIndices;
        internal ushort NumberFeatureButtonCaps;
        internal ushort NumberFeatureValueCaps;
        internal ushort NumberFeatureDataIndices;
    }

    /// <summary>SP_DEVICE_INTERFACE_DATA structure.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct SP_DEVICE_INTERFACE_DATA
    {
        internal int cbSize;
        internal Guid InterfaceClassGuid;
        internal uint Flags;
        internal IntPtr Reserved;
    }

    /// <summary>SP_DEVICE_INTERFACE_DETAIL_DATA structure (DevicePath is a flexible array).</summary>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct SP_DEVICE_INTERFACE_DETAIL_DATA
    {
        internal int cbSize;
        internal ushort DevicePath;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct HIDP_VALUE_CAPS
    {
        internal ushort UsagePage;
        internal byte ReportID;
        internal byte IsAlias;
        internal ushort BitField;
        internal ushort LinkCollection;
        internal ushort LinkUsage;
        internal ushort LinkUsagePage;
        internal byte IsRange;
        internal byte IsStringRange;
        internal byte IsDesignatorRange;
        internal byte IsAbsolute;
        internal byte HasNull;
        internal byte Reserved;
        internal ushort BitSize;
        internal ushort ReportCount;
        internal ushort Reserved2;
        internal ushort Reserved3;
        internal ushort Reserved4;
        internal ushort Reserved5;
        internal ushort Reserved6;
        internal uint LogicalMin;
        internal uint LogicalMax;
        internal uint PhysicalMin;
        internal uint PhysicalMax;
        internal ushort UnitsExp;
        internal uint Units;
        internal uint LogicalMin2;
        internal uint LogicalMax2;
        internal uint PhysicalMin2;
        internal uint PhysicalMax2;
        // union { Range, NotRange }
        internal ushort RangeUsageMin;
        internal ushort RangeUsageMax;
        internal ushort StringMin;
        internal ushort StringMax;
        internal ushort DesignatorMin;
        internal ushort DesignatorMax;
        internal ushort DataIndexMin;
        internal ushort DataIndexMax;
    }
}
