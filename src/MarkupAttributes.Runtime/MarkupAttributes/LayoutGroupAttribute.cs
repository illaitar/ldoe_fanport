// PORTED_CLASS: MarkupAttributes.LayoutGroupAttribute
using System;

namespace MarkupAttributes
{
    public abstract class LayoutGroupAttribute : Attribute
    {
        // PORTED_RVA: 0x8cb2314
        // PORTED_RVA: 0x8cb231c
        public string Path { get; protected set; }

        // PORTED_RVA: 0x8cb2324
        // PORTED_RVA: 0x8cb232c
        public LayoutGroupType Type { get; protected set; }

        // PORTED_RVA: 0x8cb2334
        // PORTED_RVA: 0x8cb233c
        public MarkupHeaderFlags HeaderFlags { get; protected set; }

        // PORTED_RVA: 0x8cb2344
        // PORTED_RVA: 0x8cb234c
        public MarkupBodyStyle BodyStyle { get; protected set; }

        // PORTED_RVA: 0x8cb2354
        // PORTED_RVA: 0x8cb235c
        public float LabelWidth { get; protected set; }

        // PORTED_RVA: 0x8cb2364
        // PORTED_RVA: 0x8cb236c
        public float Space { get; protected set; }

        // PORTED_RVA: 0x8cb2374
        // PORTED_RVA: 0x8cb237c
        public string[] Tabs { get; protected set; }

        // PORTED_RVA: 0x8cb2384
        // PORTED_RVA: 0x8cb238c
        public ConditionDescriptor Condition { get; protected set; }

        // PORTED_RVA: 0x8cb2394
        // PORTED_RVA: 0x8cb239c
        public bool Toggle { get; protected set; }

        // PORTED_RVA: 0x8cb23a4
        // PORTED_RVA: 0x8cb23ac
        public string ToggleShaderKeyword { get; protected set; }

        // PORTED_RVA: 0x8cb23b4
        public bool HasCondition => Type == LayoutGroupType.DisableIf || Type == LayoutGroupType.HideIf;

        // PORTED_RVA: 0x8cb1994
        protected LayoutGroupAttribute()
        {
        }
    }
}
