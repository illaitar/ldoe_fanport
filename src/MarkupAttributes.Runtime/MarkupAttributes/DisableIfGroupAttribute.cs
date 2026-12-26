// PORTED_CLASS: MarkupAttributes.DisableIfGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class DisableIfGroupAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb1e0c
        public DisableIfGroupAttribute(string path, string memberName)
        {
            Path = path;
            Type = LayoutGroupType.DisableIf;
            Condition = new ConditionDescriptor(memberName, false);
        }

        // PORTED_RVA: 0x8cb1eb4
        public DisableIfGroupAttribute(string path, string memberName, object value)
        {
            Path = path;
            Type = LayoutGroupType.DisableIf;
            Condition = new ConditionDescriptor(memberName, false, value);
        }

        // PORTED_RVA: 0x8cb1f5c
        protected DisableIfGroupAttribute(string path, bool fixedValue)
        {
            Path = path;
            Type = LayoutGroupType.DisableIf;
            Condition = new ConditionDescriptor(fixedValue);
        }
    }
}
