// PORTED_CLASS: MarkupAttributes.ShowIfGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class ShowIfGroupAttribute : HideIfGroupAttribute
    {
        // PORTED_RVA: 0x8cb223c
        public ShowIfGroupAttribute(string path, string memberName) : base(path, memberName)
        {
            Condition.isInverted = true;
        }

        // PORTED_RVA: 0x8cb2264
        public ShowIfGroupAttribute(string path, string memberName, object value) : base(path, memberName, value)
        {
            Condition.isInverted = true;
        }
    }
}
