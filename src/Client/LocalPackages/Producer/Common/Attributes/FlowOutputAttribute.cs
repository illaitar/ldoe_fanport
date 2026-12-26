// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.FlowOutputAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class FlowOutputAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8df4
        public string DisplayName { get; }

        // PORTED_RVA: 0x44d8dfc
        public bool IsOptional { get; }

        // PORTED_RVA: 0x44d8e04
        public FlowOutputAttribute(string displayName = default, bool isOptional = false)
        {
            DisplayName = displayName;
            IsOptional = isOptional;
        }
    }
}
