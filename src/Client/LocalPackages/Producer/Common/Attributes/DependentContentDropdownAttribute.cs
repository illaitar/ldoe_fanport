// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.DependentContentDropdownAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class DependentContentDropdownAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8b9c
        public string DependsOnProperty { get; }

        // PORTED_RVA: 0x44d8ba4
        public string ContentType { get; }

        // PORTED_RVA: 0x44d8bac
        public string SubPath { get; }

        // PORTED_RVA: 0x44d8bb4
        public DependentContentDropdownAttribute(string dependsOnProperty, string contentType, string subPath)
        {
            DependsOnProperty = dependsOnProperty;
            ContentType = contentType;
            SubPath = subPath;
        }
    }
}
