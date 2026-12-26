// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.IntMappingAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class IntMappingAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8fec
        public string KeyLabel { get; }

        // PORTED_RVA: 0x44d8ff4
        public string ValueLabel { get; }

        // PORTED_RVA: 0x44d8ffc
        public IntMappingAttribute(string keyLabel = "Key", string valueLabel = "Value")
        {
            KeyLabel = keyLabel;
            ValueLabel = valueLabel;
        }
    }
}
