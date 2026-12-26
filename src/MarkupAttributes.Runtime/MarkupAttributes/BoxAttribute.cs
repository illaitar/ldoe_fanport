// PORTED_CLASS: MarkupAttributes.BoxAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class BoxAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb1928
        public BoxAttribute(string path, bool labeled = true, float space = 0f)
        {
            Path = path;
            Type = LayoutGroupType.Vertical;
            if (labeled)
            {
                HeaderFlags = MarkupHeaderFlags.Label;
            }

            BodyStyle = MarkupBodyStyle.Box;
            Space = space;
        }
    }
}
