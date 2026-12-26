// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.DelayTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Поток")]
    [NodeDisplay("Delay", "Держит ветку заданное время, потом пускает дальше", 0.4f, 0.6f, 0.8f, true, true, 1)]
    [NodeHint("Ждёт {duration} с")]
    [NodeSearchAliases("wait", "timer", "sleep", "cooldown")]
    [ProducerType(typeof(IProducerTaskDescription), "delay")]
    public class DelayTaskDescription : ProducerTaskDescription
    {
        [FieldLabel(null)]
        public ProducerInput<float> duration;

        // PORTED_RVA: 0x44e2eac
        public DelayTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            duration = FloatInput(descrNode, "duration", 1f);
        }

        // PORTED_RVA: 0x44e2f50
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!context.HasRootInputBinding("duration")
                && (duration.FallbackValue < 0f || float.IsNaN(duration.FallbackValue) || float.IsInfinity(duration.FallbackValue)))
            {
                context.ErrorAt("delay-duration", "duration", "Duration должен быть конечным неотрицательным числом");
            }
        }
    }
}
