// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SpawnGlobalMapEventTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Спавн")]
    [NodeDisplay("Spawn Global Map Event", "Спавнит событие локации на глобальной карте", 0.2f, 0.7f, 0.5f, true, true, 1)]
    [NodeHint("Создаёт {event_description_id}")]
    [ProducerType(typeof(IProducerTaskDescription), "spawn_global_map_event")]
    public class SpawnGlobalMapEventTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x4620f5c
        [ContentDropdown("global_map_events")]
        [FieldLabel(null)]
        public string EventDescriptionId { get; }

        // PORTED_RVA: 0x4620f64
        public SpawnGlobalMapEventTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            EventDescriptionId = descrNode.GetString("event_description_id", string.Empty);
        }

        // PORTED_RVA: 0x4621018
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(EventDescriptionId) && !context.HasRootInputBinding("event_description_id"))
            {
                context.ErrorAt("global-map-event-id", "event_description_id", "Spawn Global Map Event нужен Event Description Id");
            }
        }
    }
}
