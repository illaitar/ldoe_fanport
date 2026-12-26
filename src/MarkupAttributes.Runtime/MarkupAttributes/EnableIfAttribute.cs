// PORTED_CLASS: MarkupAttributes.EnableIfAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class EnableIfAttribute : DisableIfAttribute
    {
        // PORTED_RVA: 0x8cb1db4
        public EnableIfAttribute(string memberName) : base(memberName)
        {
            Condition.isInverted = true;
        }

        // PORTED_RVA: 0x8cb1ddc
        public EnableIfAttribute(string memberName, object value) : base(memberName, value)
        {
            Condition.isInverted = true;
        }
    }
}
