// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.FieldLabelAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class FieldLabelAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8d0c
        public string Label { get; }

        // PORTED_RVA: 0x44d8d14
        public FieldLabelAttribute(string label = default)
        {
            Label = label;
        }
    }
}
