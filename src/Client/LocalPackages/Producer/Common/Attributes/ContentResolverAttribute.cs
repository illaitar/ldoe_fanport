// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.ContentResolverAttribute
using System;
using System.Diagnostics;

namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
    [Conditional("UNITY_EDITOR")]
    public class ContentResolverAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8b8c
        public ContentResolverAttribute(string contentType)
        {
        }

        // PORTED_RVA: 0x44d8b94
        public ContentResolverAttribute(string fieldName, string contentType)
        {
        }
    }
}
