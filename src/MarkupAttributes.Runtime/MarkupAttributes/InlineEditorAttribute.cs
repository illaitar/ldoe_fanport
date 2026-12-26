// PORTED_CLASS: MarkupAttributes.InlineEditorAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class InlineEditorAttribute : Attribute
    {
        // PORTED_RVA: 0x8cb22dc
        // PORTED_RVA: 0x8cb22e4
        public InlineEditorMode Mode { get; private set; }

        // PORTED_RVA: 0x8cb22ec
        public InlineEditorAttribute(InlineEditorMode mode = InlineEditorMode.Box)
        {
            Mode = mode;
        }
    }
}
