// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.GateTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Поток")]
    [NodeDisplay("Gate", "Держит ветку, пока условие по blackboard не сойдётся", 0.7f, 0.3f, 0.3f, true, true, 1)]
    [NodeHint("Держит, пока значение не станет {expected_value}")]
    [NodeSearchAliases("block", "wait until", "condition")]
    [ProducerType(typeof(IProducerTaskDescription), "gate")]
    public class GateTaskDescription : ProducerTaskDescription
    {
        [DynamicType]
        [FieldLabel(null)]
        public ProducerInput<object> value;

        [DynamicType]
        [FieldLabel(null)]
        public ProducerInput<object> expectedValue;

        // PORTED_RVA: 0x44e43e8
        public GateTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            value = DynamicInput(descrNode, "value", null, false);
            expectedValue = DynamicInput(descrNode, "expected_value", true, true);
        }

        // PORTED_RVA: 0x44e44e4
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!context.HasRootInputBinding("value")
                && !context.HasRootInputBinding("expected_value")
                && !ValuesMatch(value.FallbackValue, expectedValue.FallbackValue))
            {
                context.ErrorAt("gate-static-condition", "value", "У Gate статичное условие, которое никогда не станет истинным: привяжи вход или сделай значения совпадающими");
            }
        }

        // PORTED_RVA: 0x44e46f4
        public static bool ValuesMatch(object value, object expected)
        {
            if (value == null || expected == null)
            {
                return value == null && expected == null;
            }

            if (value is int i1 && expected is int i2)
            {
                return i1 == i2;
            }

            if (IsNumeric(value) && IsNumeric(expected))
            {
                return Mathf.Approximately(ToFloat(value), ToFloat(expected));
            }

            if (value is int iv)
            {
                return BlackboardConversion.TryConvert(expected, out int ev) ? iv == ev : iv.Equals(expected);
            }

            if (value is float fv)
            {
                return BlackboardConversion.TryConvert(expected, out float efv) ? Mathf.Approximately(fv, efv) : fv.Equals(expected);
            }

            if (value is bool bv)
            {
                return BlackboardConversion.TryConvert(expected, out bool ebv) ? bv == ebv : bv.Equals(expected);
            }

            if (value is string sv)
            {
                return BlackboardConversion.TryConvert(expected, out string esv) && sv == esv;
            }

            return value.Equals(expected);
        }

        // PORTED_RVA: 0x44e49fc
        private static bool IsNumeric(object value)
        {
            return value is int || value is float;
        }

        // PORTED_RVA: 0x44e4a30
        private static float ToFloat(object value)
        {
            if (value is int i)
            {
                return i;
            }

            return (float)value;
        }
    }
}
