using System.Collections.Generic;

namespace DualShockTools.Core.Controller;

/// <summary>A button mapping entry (name + byte offset + bit mask).</summary>
public sealed class ButtonMapEntry
{
    public string Name { get; init; }
    public int Byte { get; init; }
    public int Mask { get; init; }
}

/// <summary>Controller-specific input report parsing configuration.</summary>
public sealed class InputConfig
{
    public List<ButtonMapEntry> ButtonMap { get; init; } = new();
    public int DpadByte { get; init; }
    public int L2AnalogByte { get; init; }
    public int R2AnalogByte { get; init; }
    public int TouchpadOffset { get; init; }
}
