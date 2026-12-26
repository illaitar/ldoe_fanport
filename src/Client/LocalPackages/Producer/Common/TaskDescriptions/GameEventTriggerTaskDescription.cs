// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.GameEventTriggerTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("События")]
    [NodeDisplay("Send Game Event", "Шлёт игровое событие с данными", 0.8f, 0.5f, 0.3f, true, true, 1)]
    [NodeHint("Шлёт {event_id}")]
    [NodeSearchAliases("emit", "fire", "publish", "send event", "game event trigger")]
    [ProducerType(typeof(IProducerTaskDescription), "game_event_trigger")]
    public class GameEventTriggerTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e3ff0
        [EventIdDropdown(true)]
        public string EventId { get; }

        // PORTED_RVA: 0x44e3ff8
        [EventFieldsPanel(EventFieldsPanelMode.Value, "EventId")]
        public IDictionary<string, object> EventData { get; }

        // PORTED_RVA: 0x44e4000
        public GameEventTriggerTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            EventId = descrNode.GetString("event_id", string.Empty);
            EventData = descrNode.TryGetNode("event_data") ?? new Dictionary<string, object>();
        }

        // PORTED_RVA: 0x44e4128
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(EventId) && !context.HasRootInputBinding("event_id"))
            {
                context.ErrorAt("game-event-trigger-event-id", "event_id", "Send Game Event нужен Event Id");
            }

            if (EventData != null && EventData.Count > 0)
            {
                context.WarningAt("game-event-trigger-data-ignored", "event_data", "Текущая реализация рантайма не отправляет Event Data");
            }
        }
    }
}
