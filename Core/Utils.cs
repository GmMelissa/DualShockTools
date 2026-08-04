using System;
using System.Globalization;
using System.Threading.Tasks;

namespace DualShockTools.Core;

/// <summary>Port of the JavaScript utility helpers.</summary>
internal static class Utils
{
    public static async Task Sleep(int ms)
    {
        if (ms <= 0) return;
        await Task.Delay(ms);
    }

    /// <summary>Formats a normalized float like the web app ("+0.00", "+0.123").</summary>
    public static string FloatToStr(double f, int precision = 2)
    {
        if (precision <= 2 && f < 0.004 && f >= -0.004)
            return "+0.00";
        return (f < 0 ? "" : "+") + f.ToString("F" + precision, CultureInfo.InvariantCulture);
    }

    public static string Dec2Hex(int i) => (i + 0x10000).ToString("X4");

    public static string Dec2Hex32(uint i) => (i + 0x100000000u).ToString("X8");

    public static string Dec2Hex8(int i) => (i + 0x100).ToString("X2");

    /// <summary>Reads a 6-byte MAC starting at startIndex (inclusive), reversed like the web app.</summary>
    public static string FormatMacFromView(byte[] view, int startIndex)
    {
        var bytes = new string[6];
        for (int i = 0; i < 6; i++)
        {
            int idx = startIndex + (5 - i);
            if (idx >= view.Length) return "";
            bytes[i] = Dec2Hex8(view[idx]);
        }
        return string.Join(":", bytes);
    }

    public static string ReverseStr(string s)
    {
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    public static string Ascii(byte[] data, int start, int length)
    {
        int end = Math.Min(data.Length, start + length);
        if (end <= start) return "";
        string s = System.Text.Encoding.ASCII.GetString(data, start, end - start);
        int nul = s.IndexOf('\0');
        if (nul >= 0) s = s.Substring(0, nul);
        return s;
    }

    public static ushort GetU16LE(byte[] d, int offset)
    {
        if (offset + 1 >= d.Length) return 0;
        return (ushort)(d[offset] | (d[offset + 1] << 8));
    }

    public static ushort GetU16BE(byte[] d, int offset)
    {
        if (offset + 1 >= d.Length) return 0;
        return (ushort)((d[offset] << 8) | d[offset + 1]);
    }

    public static uint GetU32LE(byte[] d, int offset)
    {
        if (offset + 3 >= d.Length) return 0;
        return (uint)d[offset] | ((uint)d[offset + 1] << 8) | ((uint)d[offset + 2] << 16) | ((uint)d[offset + 3] << 24);
    }

    public static uint GetU32BE(byte[] d, int offset)
    {
        if (offset + 3 >= d.Length) return 0;
        return (uint)(((uint)d[offset] << 24) | ((uint)d[offset + 1] << 16) | ((uint)d[offset + 2] << 8) | d[offset + 3]);
    }
}
