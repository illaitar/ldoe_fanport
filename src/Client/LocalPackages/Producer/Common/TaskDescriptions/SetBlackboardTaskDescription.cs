// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SetBlackboardTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeDisplay("Set Blackboard", "Пишет значение в переменную blackboard или меняет число на шаг", 0.3f, 0.7f, 0.5f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "set_blackboard")]
    public class SetBlackboardTaskDescription : ProducerTaskDescription
    {
        [FieldLabel("Operation")]
        public SetBlackboardOperation operation;

        [BlackboardKey(Unfiltered = true)]
        [FieldLabel("Key")]
        public string key;

        [FieldExclude]
        public ProducerInput<object> value;

        // PORTED_RVA: 0x461dd7c
        public SetBlackboardTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            operation = ParseEnumField(descrNode, "operation", "set", SetBlackboardOperation.Set);
            key = descrNode.GetString("key", string.Empty);
            value = DynamicInput(descrNode, "value", null, false);
        }

        // PORTED_RVA: 0x461dee0
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                context.ErrorAt("set-blackboard-key", "key", "Set Blackboard нужен ключ, в который он пишет");
                return;
            }

            if (operation == SetBlackboardOperation.Set)
            {
                return;
            }

            if (context.Producer?.Blackboard != null
                && context.Producer.Blackboard.TryGetValue(key, out object declared)
                && declared != null
                && !(declared is int)
                && !(declared is float))
            {
                context.ErrorAt("set-blackboard-adjust-target", "key", string.Format("{0} меняет только числа: ключ '{1}' должен хранить int или float", operation, key));
            }

            if (context.HasRootInputBinding("value"))
            {
                return;
            }

            if (!TryGetStep(value.FallbackValue, out float step))
            {
                context.ErrorAt("set-blackboard-adjust-step", "value", string.Format("{0} нужен шаг: задай число в Value", operation));
            }
            else if (float.IsNaN(step) || float.IsInfinity(step))
            {
                context.ErrorAt("set-blackboard-adjust-step", "value", "Шаг должен быть конечным числом");
            }
            else if (step == 0f)
            {
                context.WarningAt("set-blackboard-adjust-zero", "value", string.Format("{0} с шагом 0 не меняет переменную", operation));
            }
        }

        // PORTED_RVA: 0x461e580
        public static bool TryGetStep(object raw, out float step)
        {
            if (raw is int i)
            {
                step = i;
                return true;
            }

            if (raw is float f)
            {
                step = f;
                return true;
            }

            if (raw is double d)
            {
                step = (float)d;
                return true;
            }

            if (raw is long l)
            {
                step = l;
                return true;
            }

            step = 0f;
            return false;
        }
    }
}
