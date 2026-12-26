// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.BlackboardKeyAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class BlackboardKeyAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8aec
        // PORTED_RVA: 0x44d8af4
        public bool Unfiltered { get; set; }

        // PORTED_RVA: 0x44d8afc
        public BlackboardKeyAttribute()
        {
        }
    }
}
