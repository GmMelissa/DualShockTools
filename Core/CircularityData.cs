using System;

namespace DualShockTools.Core;

/// <summary>Polar map of stick movement maxima (port of collectCircularityData in core.js).</summary>
public sealed class CircularityData
{
    public const int NumberOfAngles = 48;
    public const double ExtremeThreshold = 0.80;
    public const double CircleFillThreshold = 0.95;

    private readonly double[] _values = new double[NumberOfAngles];

    /// <summary>Raw per-angle maximum distances; safe to pass to <c>StickDial</c>.</summary>
    public double[] Values => _values;

    /// <summary>Records a stick sample, keeping the max distance per angular bucket.</summary>
    public void Collect(double x, double y)
    {
        double distance = Math.Sqrt(x * x + y * y);
        int angleIndex = ((int)Math.Round(Math.Atan2(y, x) * NumberOfAngles / (2.0 * Math.PI)) + NumberOfAngles) % NumberOfAngles;
        if (distance > _values[angleIndex])
            _values[angleIndex] = distance;
    }

    public void Clear() => Array.Clear(_values, 0, _values.Length);

    public int CountAbove(double threshold)
    {
        int count = 0;
        foreach (double v in _values)
            if (v > threshold) count++;
        return count;
    }

    public double FillRatio => CountAbove(ExtremeThreshold) / (double)NumberOfAngles;
}
