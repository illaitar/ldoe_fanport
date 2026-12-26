// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.TrackingKeyAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class TrackingKeyAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d933c
        // PORTED_RVA: 0x44d9344
        public string AnyLabel { get; set; }

        // PORTED_RVA: 0x44d934c
        // PORTED_RVA: 0x44d9354
        public bool ExcludeOwner { get; set; }

        // PORTED_RVA: 0x44d935c
        public TrackingKeyAttribute()
        {
        }
    }
}
