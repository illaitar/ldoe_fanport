// PORTED_CLASS: MarkupAttributes.EnableIfGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class EnableIfGroupAttribute : DisableIfGroupAttribute
    {
        // PORTED_RVA: 0x8cb1ff0
        public EnableIfGroupAttribute(string path, string memberName) : base(path, memberName)
        {
            Condition.isInverted = true;
        }

        // PORTED_RVA: 0x8cb2018
        public EnableIfGroupAttribute(string path, string memberName, object value) : base(path, memberName, value)
        {
            Condition.isInverted = true;
        }
    }
}
