// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.FieldPlaceholderAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class FieldPlaceholderAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8d84
        public string Hint { get; }

        // PORTED_RVA: 0x44d8d8c
        public FieldPlaceholderAttribute(string hint)
        {
            Hint = hint;
        }
    }
}
