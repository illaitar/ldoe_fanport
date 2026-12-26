// PORTED_CLASS: LocalPackages.Producer.Common.Registries.Attributes.ProducerTypeAttribute
using System;
namespace LocalPackages.Producer.Common.Registries.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class ProducerTypeAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x5f2117c
        public global::System.Type InterfaceType { get; }

        // PORTED_RVA: 0x5f21184
        public string TypeId { get; }

        // PORTED_RVA: 0x5f2118c
        public ProducerTypeAttribute(global::System.Type interfaceType, string typeId = default)
        {
            InterfaceType = interfaceType;
            TypeId = typeId;
        }
    }
}
