// PORTED_CLASS: DisplayNameAttribute
using System;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
public class DisplayNameAttribute : System.ComponentModel.DisplayNameAttribute
{
    public readonly string Name;

    // PORTED_RVA: 0x88a8fb0
    public DisplayNameAttribute(string name) : base(name)
    {
        Name = name;
    }
}
