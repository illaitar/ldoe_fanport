// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.EventIdDropdownAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class EventIdDropdownAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8cd4
        public bool TriggerableOnly { get; }

        // PORTED_RVA: 0x44d8cdc
        public EventIdDropdownAttribute(bool triggerableOnly = false)
        {
            TriggerableOnly = triggerableOnly;
        }
    }
}
