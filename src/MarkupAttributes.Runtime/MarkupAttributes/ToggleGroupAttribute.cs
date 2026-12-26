// PORTED_CLASS: MarkupAttributes.ToggleGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class ToggleGroupAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb258c
        public ToggleGroupAttribute(string path, bool foldable = false, bool box = true, float space = 0f)
        {
            Path = path;
            Type = LayoutGroupType.Vertical;
            Toggle = true;
            HeaderFlags = foldable ? (MarkupHeaderFlags.Label | MarkupHeaderFlags.Foldable) : MarkupHeaderFlags.Label;
            BodyStyle = box ? MarkupBodyStyle.Box : MarkupBodyStyle.ContentBox;
            Space = space;
        }

        // PORTED_RVA: 0x8cb2604
        public static ToggleGroupAttribute CreateForShader(string path, bool foldable, bool box, string shaderKeyword)
        {
            ToggleGroupAttribute attribute = new ToggleGroupAttribute(path, foldable, box, 0f);
            attribute.ToggleShaderKeyword = shaderKeyword;
            return attribute;
        }
    }
}
