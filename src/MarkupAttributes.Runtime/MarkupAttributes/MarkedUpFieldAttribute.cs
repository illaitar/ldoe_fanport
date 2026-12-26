// PORTED_CLASS: MarkupAttributes.MarkedUpFieldAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class MarkedUpFieldAttribute : MarkedUpTypeAttribute
    {
        // PORTED_RVA: 0x8cb2418
        public MarkedUpFieldAttribute(bool showControl = true, bool indentChildren = true) : base(showControl, indentChildren)
        {
        }
    }
}
