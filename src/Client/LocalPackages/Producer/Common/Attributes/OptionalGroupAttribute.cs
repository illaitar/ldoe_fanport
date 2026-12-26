// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.OptionalGroupAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class OptionalGroupAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d9254
        public string Label { get; }

        // PORTED_RVA: 0x44d925c
        public string GroupKey { get; }

        // PORTED_RVA: 0x44d9264
        public OptionalGroupAttribute(string label, string groupKey)
        {
            Label = label;
            GroupKey = groupKey;
        }
    }
}
