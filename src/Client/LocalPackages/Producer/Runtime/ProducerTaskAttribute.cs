// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerTaskAttribute
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;

namespace LocalPackages.Producer.Runtime
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class ProducerTaskAttribute : Attribute
    {
        // PORTED_RVA: 0x5f114f0
        public Type DescriptionType { get; }

        // PORTED_RVA: 0x5f114f8
        public ProducerTaskAttribute(Type descriptionType)
        {
            DescriptionType = descriptionType;
        }
    }
}
