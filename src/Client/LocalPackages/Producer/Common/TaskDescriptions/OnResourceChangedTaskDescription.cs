// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.OnResourceChangedTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("События")]
    [NodeDisplay("On Resource Changed", "Срабатывает, когда меняется ресурс игрока, и отдаёт изменение со знаком и новое значение", 0.6f, 0.38f, 0.75f, true, true, 2)]
    [NodeHint("{resource_id|?} {direction|any}")]
    [NodeSearchAliases("resource", "changed", "currency", "amount", "event", "событие", "ресурс", "валюта", "изменился")]
    [ProducerType(typeof(IProducerTaskDescription), "on_resource_changed")]
    public sealed class OnResourceChangedTaskDescription : ProducerEventTaskDescription
    {
        public const string NodeType = "on_resource_changed";

        // PORTED_RVA: 0x44ee858
        public static readonly FlowPort DeltaOutputPort = new FlowPort("delta");
        public static readonly FlowPort ValueOutputPort = new FlowPort("value");

        // PORTED_RVA: 0x44ee578
        [ContentDropdown("player_resources")]
        [FieldLabel("Resource")]
        public ProducerInput<string> ResourceId { get; }

        // PORTED_RVA: 0x44ee584
        [FieldLabel(null)]
        public ResourceChangeDirection Direction { get; }

        // PORTED_RVA: 0x44ee58c
        [FieldExclude]
        [ValueOutput("Delta")]
        public int Delta => 0;

        // PORTED_RVA: 0x44ee594
        [FieldExclude]
        [ValueOutput("Value")]
        public int Value => 0;

        // PORTED_RVA: 0x44ee59c
        public OnResourceChangedTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            ResourceId = StringInput(descrNode, "resource_id", string.Empty);
            Direction = ParseEnumField(descrNode, "direction", "any", ResourceChangeDirection.Any);
        }

        // PORTED_RVA: 0x44ee6c4
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(ResourceId.FallbackValue) && !context.HasRootInputBinding("resource_id"))
            {
                context.ErrorAt("on-resource-changed-resource", "resource_id", "On Resource Changed нужен Resource, за которым он следит");
            }
        }
    }
}
