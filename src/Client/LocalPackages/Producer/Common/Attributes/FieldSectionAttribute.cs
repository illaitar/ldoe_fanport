// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.FieldSectionAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class FieldSectionAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8dbc
        public string Title { get; }

        // PORTED_RVA: 0x44d8dc4
        public FieldSectionAttribute(string title)
        {
            Title = title;
        }
    }
}
