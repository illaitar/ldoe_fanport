// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.EventFieldsPanelAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class EventFieldsPanelAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8c8c
        public global::LocalPackages.Producer.Common.Attributes.EventFieldsPanelMode Mode { get; }

        // PORTED_RVA: 0x44d8c94
        public string DependsOnProperty { get; }

        // PORTED_RVA: 0x44d8c9c
        public EventFieldsPanelAttribute(global::LocalPackages.Producer.Common.Attributes.EventFieldsPanelMode mode, string dependsOnProperty)
        {
            Mode = mode;
            DependsOnProperty = dependsOnProperty;
        }
    }
}
