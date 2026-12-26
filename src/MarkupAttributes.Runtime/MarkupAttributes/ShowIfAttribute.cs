// PORTED_CLASS: MarkupAttributes.ShowIfAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class ShowIfAttribute : HideIfAttribute
    {
        // PORTED_RVA: 0x8cb1bcc
        public ShowIfAttribute(string memberName) : base(memberName)
        {
            Condition.isInverted = true;
        }

        // PORTED_RVA: 0x8cb1bf4
        public ShowIfAttribute(string memberName, object value) : base(memberName, value)
        {
            Condition.isInverted = true;
        }
    }
}
