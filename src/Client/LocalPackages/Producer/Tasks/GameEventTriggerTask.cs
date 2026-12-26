// PORTED_CLASS: LocalPackages.Producer.Tasks.GameEventTriggerTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class GameEventTriggerTask : ProducerTask<GameEventTriggerTaskDescription>
    {
        // PORTED_RVA: 0x4796840
        public override bool IsInstant => true;

        // PORTED_RVA: 0x47967e0
        public GameEventTriggerTask(GameEventTriggerTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4796848
        protected override void OnStart()
        {
            string eventId = Values.ReadInput("event_id", Description.EventId);
            if (!string.IsNullOrEmpty(eventId))
            {
                GameEventsManager manager = Context.GameEventsManager;
                if (manager != null)
                {
                    manager.TriggerEvent(eventId);
                    _ = LogsTrace;
                    return;
                }
            }

            Fail();
        }

        // PORTED_RVA: 0x47969c8
        protected override bool CanComplete() => true;
    }
}
