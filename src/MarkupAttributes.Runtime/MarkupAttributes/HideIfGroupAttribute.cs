// PORTED_CLASS: MarkupAttributes.HideIfGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class HideIfGroupAttribute : LayoutGroupAttribute
    {
        // PORTED_RVA: 0x8cb20ec
        public HideIfGroupAttribute(string path, string memberName)
        {
            Path = path;
            Type = LayoutGroupType.HideIf;
            Condition = new ConditionDescriptor(memberName, false);
        }

        // PORTED_RVA: 0x8cb2194
        public HideIfGroupAttribute(string path, string memberName, object value)
        {
            Path = path;
            Type = LayoutGroupType.HideIf;
            Condition = new ConditionDescriptor(memberName, false, value);
        }
    }
}
