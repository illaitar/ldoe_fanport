// PORTED_CLASS: MarkupAttributes.HorizontalGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class HorizontalGroupAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb228c
        public HorizontalGroupAttribute(string path, float labelWidth, float space = 0f)
        {
            Path = path;
            Type = LayoutGroupType.Horizontal;
            LabelWidth = labelWidth;
            Space = space;
        }
    }
}
