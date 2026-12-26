// PORTED_CLASS: MarkupAttributes.VerticalGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class VerticalGroupAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb26c0
        public VerticalGroupAttribute(string path, float space = 0f)
        {
            Path = path;
            Type = LayoutGroupType.Vertical;
            Space = space;
        }
    }
}
