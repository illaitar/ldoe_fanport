// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.ValueOutputAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class ValueOutputAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d9374
        public string DisplayName { get; }

        // PORTED_RVA: 0x44d937c
        // PORTED_RVA: 0x44d9384
        public string TypeField { get; set; }

        // PORTED_RVA: 0x44d938c
        public ValueOutputAttribute(string displayName = default)
        {
            DisplayName = displayName;
        }
    }
}
