// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.ContentDropdownListAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class ContentDropdownListAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8b54
        public string ContentType { get; }

        // PORTED_RVA: 0x44d8b5c
        public ContentDropdownListAttribute(string contentType)
        {
            ContentType = contentType;
        }
    }
}
