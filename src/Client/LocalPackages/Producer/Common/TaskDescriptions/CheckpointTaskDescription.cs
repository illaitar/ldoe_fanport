// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.CheckpointTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Producer, ProducerGraphKind.Quest)]
    [NodeCategory("Поток")]
    [NodeDisplay("Checkpoint", "Saved — сразу после записи этапа; Restored — старт с этого этапа после загрузки", 0.3f, 0.65f, 0.65f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "checkpoint")]
    public sealed class CheckpointTaskDescription : ProducerTaskDescription
    {
        [FlowOutput("Saved", false)]
        public const string ContinuePort = "out";

        [FlowOutput("Restored", false)]
        public const string ResumePort = "resume";

        // PORTED_RVA: 0x44e24d8
        [FieldLabel("Checkpoint ID")]
        public string CheckpointId { get; }

        // PORTED_RVA: 0x44e24e0
        public CheckpointTaskDescription(IDictionary<string, object> node) : base(node)
        {
            CheckpointId = node.GetString("checkpoint_id", string.Empty);
        }

        // PORTED_RVA: 0x44e2590
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(CheckpointId))
            {
                context.ErrorAt("checkpoint-id", "checkpoint_id", "Укажите стабильный ID контрольной точки");
            }
        }
    }
}
