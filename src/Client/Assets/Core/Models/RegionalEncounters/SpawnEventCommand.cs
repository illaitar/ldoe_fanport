// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.SpawnEventCommand
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class SpawnEventCommand : IGlobalMapEventCommand
    {
        private readonly EntityContext _context;
        private readonly IGlobalMapEvent _event;
        private readonly string _locationId;
        private readonly string _questId;
        private readonly IDebugLogger _logger;
        private readonly GlobalMapEventsHandler _globalMapEventsHandler;

        public bool Valid
        {
            // PORTED_RVA: 0x5e04e80
            get => !_context.Player.GlobalMapMovement.MapPoints.ExistLocationAssociation(_locationId);
        }

        // PORTED_RVA: 0x5e04854
        public SpawnEventCommand(EntityContext context, IGlobalMapEvent @event, string locationId, string questId, IDebugLogger logger, GlobalMapEventsHandler globalMapEventsHandler)
        {
            _context = context;
            _event = @event;
            _locationId = locationId;
            _questId = questId;
            _logger = logger;
            _globalMapEventsHandler = globalMapEventsHandler;
        }

        // PORTED_RVA: 0x5e04ecc
        // PORTED_RVA: 0x5e050ec
        public void Execute()
        {
            GlobalMapMovement movement = _context.Player.GlobalMapMovement;
            if (!movement.TryGetEvent(_event.Description, out GlobalMapMovement.PossibleEvent possibleEvent))
            {
                if (!TryCompleteAlreadyExistedExclusionEvent())
                {
                    return;
                }

                if (!movement.TryGetEvent(_event.Description, out possibleEvent))
                {
                    return;
                }
            }

            GlobalMapLocationDescription locationDescription = _context.GlobalMap.Description.Locations[_locationId];
            movement.SpawnEventBehaviour(locationDescription, possibleEvent);

            bool TryCompleteAlreadyExistedExclusionEvent()
            {
                if (!_globalMapEventsHandler.EncountersExclusionTable.TryGetValue(_questId, out ValueTuple<bool, HashSet<string>> exclusion) || !exclusion.Item1)
                {
                    return false;
                }

                GlobalMapDescription globalMapDescription = _context.References.GlobalMaps.Single().Value;
                Dictionary<string, List<int>> groups = globalMapDescription.MapPoints.Groups;
                Dictionary<string, IGlobalMapEventDescription> events = globalMapDescription.Events;
                HashSet<int> targetGroupPoints = groups[events[_event.Id].PointsGroup].ToHashSet();

                foreach (IGlobalMapEvent activeEvent in movement.Events.Values)
                {
                    if (activeEvent.MapLocation == null)
                    {
                        continue;
                    }

                    if (_globalMapEventsHandler.Description.LocationsPool.TryGetValue(activeEvent.MapLocation.Id, out RegionalLocationDescription regionalLocation)
                        && !exclusion.Item2.ContainsAny(regionalLocation.EncountersPool.Keys))
                    {
                        continue;
                    }

                    if (targetGroupPoints.Overlaps(groups[events[activeEvent.Id].PointsGroup]))
                    {
                        activeEvent.Complete(_context.Player);
                        return true;
                    }
                }

                return false;
            }
        }
    }
}
