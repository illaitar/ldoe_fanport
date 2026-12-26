// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.ShowWhenAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
    public class ShowWhenAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d92e0
        public string PropertyName { get; }

        // PORTED_RVA: 0x44d92e8
        public object[] Values { get; }

        // PORTED_RVA: 0x44d92f0
        public ShowWhenAttribute(string propertyName, params object[] values)
        {
            PropertyName = propertyName;
            Values = values;
        }
    }
}
