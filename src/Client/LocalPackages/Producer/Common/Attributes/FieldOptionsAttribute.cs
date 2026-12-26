// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.FieldOptionsAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class FieldOptionsAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8d4c
        public string[] Options { get; }

        // PORTED_RVA: 0x44d8d54
        public FieldOptionsAttribute(params string[] options)
        {
            Options = options;
        }
    }
}
