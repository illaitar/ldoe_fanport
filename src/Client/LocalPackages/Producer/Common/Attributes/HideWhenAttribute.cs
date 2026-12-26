// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.HideWhenAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
    public class HideWhenAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8f90
        public string PropertyName { get; }

        // PORTED_RVA: 0x44d8f98
        public object[] Values { get; }

        // PORTED_RVA: 0x44d8fa0
        public HideWhenAttribute(string propertyName, params object[] values)
        {
            PropertyName = propertyName;
            Values = values;
        }
    }
}
