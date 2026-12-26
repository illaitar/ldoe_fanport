// PORTED_CLASS: MarkupAttributes.FoldoutAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class FoldoutAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb2088
        public FoldoutAttribute(string path, bool box = true, float space = 0f)
        {
            Path = path;
            Type = LayoutGroupType.Vertical;
            HeaderFlags = MarkupHeaderFlags.Label | MarkupHeaderFlags.Foldable;
            BodyStyle = box ? MarkupBodyStyle.Box : MarkupBodyStyle.ContentBox;
            Space = space;
        }
    }
}
