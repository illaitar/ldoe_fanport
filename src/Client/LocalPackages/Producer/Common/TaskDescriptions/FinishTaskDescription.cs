// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.FinishTaskDescription
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeDisplay("Outcome", "Заканчивает ветку или весь продюсер с явным исходом", 0.32f, 0.38f, 0.46f, true, false, 2)]
    [ProducerType(typeof(IProducerTaskDescription), "finish")]
    public class FinishTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "finish";
        public const string OutcomeKey = "outcome";
        public const string EndBranchOutcome = "end";
        public const string CompletedOutcome = "completed";
        public const string StoppedOutcome = "stopped";

        // PORTED_RVA: 0x44e3924
        [FieldLabel("Status")]
        [FieldOptions("end:EndBranch", "completed:CompleteProducer", "stopped:StopProducer")]
        public string Outcome { get; }

        // PORTED_RVA: 0x44e392c
        [DynamicType]
        [FieldLabel("Result")]
        [ShowWhen("Outcome", "completed", "stopped")]
        public ProducerInput<object> Result { get; }

        // PORTED_RVA: 0x44e3938
        [FieldExclude]
        public bool FinishesProducer =>
            string.Equals(Outcome, "completed", StringComparison.Ordinal)
            || string.Equals(Outcome, "stopped", StringComparison.Ordinal);

        // PORTED_RVA: 0x44e39c4
        public FinishTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Outcome = descrNode.GetString("outcome", string.Empty);
            Result = DynamicInput(descrNode, "result", null, true);
        }

        // PORTED_RVA: 0x44e3ab4
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(Outcome))
            {
                context.ErrorAt("finish-outcome", "outcome", "У Outcome не выбран статус: возьми EndBranch, CompleteProducer или StopProducer");
                return;
            }

            if (!string.Equals(Outcome, "end", StringComparison.Ordinal) && !FinishesProducer)
            {
                context.ErrorAt("finish-outcome", "outcome", "Статус Outcome '" + Outcome + "' не поддерживается: возьми EndBranch, CompleteProducer или StopProducer");
            }
        }
    }
}
