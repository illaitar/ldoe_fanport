// PORTED_CLASS: SortOptionAttribute
using System;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
public class SortOptionAttribute : Attribute
{
    public readonly int SortPriority;

    // PORTED_RVA: 0x88a9058
    public SortOptionAttribute(int priority)
    {
        SortPriority = priority;
    }
}
