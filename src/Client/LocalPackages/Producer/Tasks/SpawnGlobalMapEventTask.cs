// PORTED_CLASS: LocalPackages.Producer.Tasks.SpawnGlobalMapEventTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.GlobalMapMovementModel;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class SpawnGlobalMapEventTask : ProducerTask<SpawnGlobalMapEventTaskDescription>
    {
        private string _eventDescriptionId;

        // PORTED_RVA: 0x48dbfbc
        public override bool IsInstant => true;

        // PORTED_RVA: 0x48dbf5c
        public SpawnGlobalMapEventTask(SpawnGlobalMapEventTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x48dbfc4
        protected override void OnStart()
        {
            _eventDescriptionId = Values.Read("event_description_id", Description.EventDescriptionId);
            if (!string.IsNullOrEmpty(_eventDescriptionId))
            {
                GlobalMapMovement movement = Context.EntityContext?.Player?.GlobalMapMovement;
                if (movement != null)
                {
                    KeyValuePair<GlobalMapLocationDescription, GlobalMapMovement.PossibleEvent>? found = movement.TryGetEvent(_eventDescriptionId);
                    if (found.HasValue)
                    {
                        movement.SpawnEventBehaviour(found.Value.Key, found.Value.Value);
                        _ = LogsTrace;
                        return;
                    }
                }
            }

            Fail();
        }

        // PORTED_RVA: 0x48dc28c
        protected override bool CanComplete() => true;

        // PORTED_RVA: 0x48dc294
        protected override void OnStop()
        {
        }
    }
}
