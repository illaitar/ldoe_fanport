// PORTED_CLASS: MarkupAttributes.DisableIfAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class DisableIfAttribute : Attribute
    {
        // PORTED_RVA: 0x8cb1c1c
        // PORTED_RVA: 0x8cb1c24
        public ConditionDescriptor Condition { get; protected set; }

        // PORTED_RVA: 0x8cb1c2c
        public DisableIfAttribute(string memberName)
        {
            Condition = new ConditionDescriptor(memberName, false);
        }

        // PORTED_RVA: 0x8cb1cb8
        public DisableIfAttribute(string memberName, object value)
        {
            Condition = new ConditionDescriptor(memberName, false, value);
        }

        // PORTED_RVA: 0x8cb1d3c
        protected DisableIfAttribute(bool fixedValue)
        {
            Condition = new ConditionDescriptor(fixedValue);
        }
    }
}
