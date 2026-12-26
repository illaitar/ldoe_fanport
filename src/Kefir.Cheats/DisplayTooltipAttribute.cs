// PORTED_CLASS: DisplayTooltipAttribute
using System;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
public sealed class DisplayTooltipAttribute : Attribute
{
    public readonly string Tooltip;

    // PORTED_RVA: 0x88a9028
    public DisplayTooltipAttribute(string tooltip)
    {
        Tooltip = tooltip;
    }
}
