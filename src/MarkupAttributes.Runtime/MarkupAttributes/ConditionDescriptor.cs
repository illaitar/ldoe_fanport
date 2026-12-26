// PORTED_CLASS: MarkupAttributes.ConditionDescriptor
using System;

namespace MarkupAttributes
{
    public class ConditionDescriptor
    {
        public bool? fixedValue;
        public string memberName;
        public bool isInverted;
        public object value;
        public bool hasValue;

        // PORTED_RVA: 0x8cb199c
        internal ConditionDescriptor(string memberName, bool isInverted)
        {
            this.memberName = memberName;
            this.isInverted = isInverted;
        }

        // PORTED_RVA: 0x8cb19d8
        internal ConditionDescriptor(string memberName, bool isInverted, object value)
        {
            this.memberName = memberName;
            this.isInverted = isInverted;
            this.value = value;
            hasValue = true;
        }

        // PORTED_RVA: 0x8cb1a38
        internal ConditionDescriptor(bool fixedValue)
        {
            this.fixedValue = fixedValue;
        }
    }
}
