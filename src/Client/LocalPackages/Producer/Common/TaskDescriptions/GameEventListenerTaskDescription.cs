// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.GameEventListenerTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeDisplay("On Game Event", "Слушает игровые события и считает их", 0.3f, 0.6f, 0.8f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "game_event_listener")]
    public class GameEventListenerTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e3cd8
        [EventIdDropdown(false)]
        public string EventId { get; }

        // PORTED_RVA: 0x44e3ce0
        [EventFieldsPanel(EventFieldsPanelMode.Filter, "EventId")]
        public IDictionary<string, object> EventFilter { get; }

        // PORTED_RVA: 0x44e3ce8
        [OptionalGroup("Use Counter", "counter")]
        public ProducerInput<int> TargetCount { get; }

        // PORTED_RVA: 0x44e3cf4
        [BlackboardKey]
        [OptionalGroup("Use Counter", "counter")]
        public int Counter { get; }

        // PORTED_RVA: 0x44e3cfc
        public GameEventListenerTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            EventId = descrNode.GetString("event_id", string.Empty);
            TargetCount = IntInput(descrNode, "target_count", 0);
            EventFilter = descrNode.TryGetNode("event_filter") ?? new Dictionary<string, object>();
        }

        // PORTED_RVA: 0x44e3e68
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(EventId) && !context.HasRootInputBinding("event_id"))
            {
                context.ErrorAt("game-event-listener-event-id", "event_id", "On Game Event нужен Event Id");
            }
        }
    }
}
