// PORTED_CLASS: MarkupAttributes.EndGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class EndGroupAttribute : Attribute
    {
        // PORTED_RVA: 0x8cb2048
        // PORTED_RVA: 0x8cb2050
        public string GroupName { get; private set; }

        // PORTED_RVA: 0x8cb2058
        public EndGroupAttribute(string groupName = null)
        {
            GroupName = groupName;
        }
    }
}
