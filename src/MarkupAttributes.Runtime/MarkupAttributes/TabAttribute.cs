// PORTED_CLASS: MarkupAttributes.TabAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class TabAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb2448
        public TabAttribute(string path)
        {
            Path = path;
            Type = LayoutGroupType.Tab;
        }
    }
}
