// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.ContentDropdownAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class ContentDropdownAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8b0c
        public string ContentType { get; }

        // PORTED_RVA: 0x44d8b14
        // PORTED_RVA: 0x44d8b1c
        public string PreferredKind { get; set; }

        // PORTED_RVA: 0x44d8b24
        public ContentDropdownAttribute(string contentType)
        {
            ContentType = contentType;
        }
    }
}
