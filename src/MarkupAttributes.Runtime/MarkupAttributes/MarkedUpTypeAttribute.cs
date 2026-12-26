// PORTED_CLASS: MarkupAttributes.MarkedUpTypeAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
    public class MarkedUpTypeAttribute : Attribute
    {
        // PORTED_RVA: 0x8cb23c8
        // PORTED_RVA: 0x8cb23d0
        public bool ShowControl { get; protected set; }

        // PORTED_RVA: 0x8cb23d8
        // PORTED_RVA: 0x8cb23e0
        public bool IndentChildren { get; protected set; }

        // PORTED_RVA: 0x8cb23e8
        public MarkedUpTypeAttribute(bool showControl = true, bool indentChildren = true)
        {
            ShowControl = showControl;
            IndentChildren = indentChildren;
        }
    }
}
