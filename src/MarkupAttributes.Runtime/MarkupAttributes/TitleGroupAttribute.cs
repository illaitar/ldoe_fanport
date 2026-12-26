// PORTED_CLASS: MarkupAttributes.TitleGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class TitleGroupAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb251c
        public TitleGroupAttribute(string path, bool contentBox = false, bool underline = true, float space = 3f)
        {
            Path = path;
            Type = LayoutGroupType.Vertical;
            HeaderFlags = underline ? (MarkupHeaderFlags.Label | MarkupHeaderFlags.Underline) : MarkupHeaderFlags.Label;
            BodyStyle = contentBox ? MarkupBodyStyle.ContentBox : MarkupBodyStyle.None;
            Space = space;
        }
    }
}
