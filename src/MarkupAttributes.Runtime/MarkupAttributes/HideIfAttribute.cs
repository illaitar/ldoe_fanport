// PORTED_CLASS: MarkupAttributes.HideIfAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class HideIfAttribute : Attribute
    {
        // PORTED_RVA: 0x8cb1aac
        // PORTED_RVA: 0x8cb1ab4
        public ConditionDescriptor Condition { get; protected set; }

        // PORTED_RVA: 0x8cb1abc
        public HideIfAttribute(string memberName)
        {
            Condition = new ConditionDescriptor(memberName, false);
        }

        // PORTED_RVA: 0x8cb1b48
        public HideIfAttribute(string memberName, object value)
        {
            Condition = new ConditionDescriptor(memberName, false, value);
        }
    }
}
