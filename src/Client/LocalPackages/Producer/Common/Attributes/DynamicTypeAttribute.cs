// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.DynamicTypeAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class DynamicTypeAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8c44
        // PORTED_RVA: 0x44d8c4c
        public string LinkedTo { get; set; }

        // PORTED_RVA: 0x44d8c54
        // PORTED_RVA: 0x44d8c5c
        public string TypeKey { get; set; }

        // PORTED_RVA: 0x44d8c64
        // PORTED_RVA: 0x44d8c6c
        public string[] Choices { get; set; }

        // PORTED_RVA: 0x44d8c74
        // PORTED_RVA: 0x44d8c7c
        public bool NumericOnly { get; set; }

        // PORTED_RVA: 0x44d8c84
        public DynamicTypeAttribute()
        {
        }
    }
}
