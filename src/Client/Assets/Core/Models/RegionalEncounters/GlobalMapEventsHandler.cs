// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.GlobalMapEventsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Client.Models.Common;
using UnityEngine.Pool;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class GlobalMapEventsHandler : BaseCoreController, IUpdated
    {
        private readonly EntityContext _context;
        private readonly IReadOnlyDictionary<string, string> _activeEncounters;
        private readonly EncounterLifetimes _lifetimes;
        private readonly IDebugLogger _logger;
        private readonly Dictionary<IGlobalMapEvent, IGlobalMapEventCommand> _eventCommands;

        // PORTED_RVA: 0x5e05a14
        // PORTED_RVA: 0x5e05ac4
        public event Action<GlobalMapLocationDescription> ExternalEventEnded = delegate { };

        // PORTED_RVA: 0x5e05b74
        // PORTED_RVA: 0x5e05c24
        public event Action<string> VisitedLocationDespawned = delegate { };

        // PORTED_RVA: 0x5e05cd4
        public EncountersProviderDescription Description { get; }

        // PORTED_RVA: 0x5e05cdc
        public IReadOnlyDictionary<string, ValueTuple<bool, HashSet<string>>> EncountersExclusionTable { get; }

        // PORTED_RVA: 0x5e05ce4
        public GlobalMapEventsHandler(EntityContext context, EncountersStageDescription description, IReadOnlyDictionary<string, string> activeEncounters, EncounterLifetimes lifetimes, IDebugLogger logger)
        {
            _context = context;
            Description = description.EncountersProvider;
            _activeEncounters = activeEncounters;
            _lifetimes = lifetimes;
            _logger = logger;
            EncountersExclusionTable = description.CreateEncountersExclusionTable(this);
            _eventCommands = new Dictionary<IGlobalMapEvent, IGlobalMapEventCommand>();
            foreach (KeyValuePair<string, HashSet<string>> _ in description.EncountersExclusionGroups)
            {
            }
        }

        // PORTED_RVA: 0x5e061b8
        protected override void OnActivate()
        {
            _context.Player.GlobalMapMovement.EventEnded += CallEventEnded;
            _context.Player.GlobalMapMovement.EventResumed += OnEventResumed;
        }

        // PORTED_RVA: 0x5e062c4
        public void Update(double deltaTime)
        {
            ExecuteCommands();
        }

        // PORTED_RVA: 0x5e06594
        public void FlushCommands()
        {
            ExecuteCommands();
        }

        // PORTED_RVA: 0x5e062c8
        private void ExecuteCommands()
        {
            if (_eventCommands.Count == 0)
            {
                return;
            }

            _context.Player.GlobalMapMovement.FreezeMarkChanges();
            foreach (IGlobalMapEventCommand command in _eventCommands.Values)
            {
                if (command.Valid)
                {
                    command.Execute();
                }
            }

            _eventCommands.Clear();
            _context.Player.GlobalMapMovement.UnfreezeMarkChanges();
        }

        // PORTED_RVA: 0x5e06598
        public bool IsLocationAvailable(string locationId)
        {
            if (!TryGetEvent(locationId, out IGlobalMapEvent @event) || @event.IsVisible)
            {
                return true;
            }

            if (@event.Description is RegionalEncountersGlobalMapEventDescription regionalEventDescription)
            {
                return regionalEventDescription.BaseCheck(_context.Player);
            }

            return _context.Player.GlobalMapMovement.TryGetEvent(@event.Description, out GlobalMapMovement.PossibleEvent _)
                && @event.Description.Check(_context.Player);
        }

        // PORTED_RVA: 0x5e06af4
        public bool HasPointAssociation(string locationId)
        {
            return _context.Player.GlobalMapMovement.MapPoints.ExistLocationAssociation(locationId);
        }

        // PORTED_RVA: 0x5e06b34
        public int CountFreePoints(string pointsGroup)
        {
            return _context.Player.GlobalMapMovement.MapPoints.CountFreePoints(pointsGroup);
        }

        // PORTED_RVA: 0x5e06b74
        public int CountGroupPoints(string pointsGroup)
        {
            return _context.Player.GlobalMapMovement.MapPoints.CountGroupPoints(pointsGroup);
        }

        // PORTED_RVA: 0x5e06bb4
        public bool TryGetPointsGroup(string locationId, out string pointsGroup)
        {
            pointsGroup = null;
            if (!TryGetEvent(locationId, out IGlobalMapEvent @event))
            {
                return false;
            }

            GlobalMapDescription globalMap = _context.References.GlobalMaps.Single().Value;
            pointsGroup = globalMap.Events[@event.Id].PointsGroup;
            return true;
        }

        // PORTED_RVA: 0x5e01814
        public bool HaveCommonEventMapPoints(HashSet<string> encountersIds)
        {
            GlobalMapDescription globalMap = _context.References.GlobalMaps.Single().Value;
            Dictionary<string, List<int>> pointGroups = globalMap.MapPoints.Groups;
            Dictionary<string, IGlobalMapEventDescription> events = globalMap.Events;
            using (CollectionPool<HashSet<int>, int>.Get(out HashSet<int> usedPoints))
            {
                foreach (string encounterId in encountersIds)
                {
                    if (TryGetEventLocationByEncounter(encounterId, out string eventId))
                    {
                        string pointsGroup = events[eventId].PointsGroup;
                        List<int> points = pointGroups[pointsGroup];
                        if (usedPoints.Overlaps(points))
                        {
                            return true;
                        }

                        usedPoints.Add(points);
                    }
                }
            }

            return false;

            // PORTED_RVA: 0x5e06d8c
            bool TryGetEventLocationByEncounter(string encounterId, out string eventId)
            {
                eventId = null;
                foreach (RegionalLocationDescription location in Description.LocationsPool.Values)
                {
                    if (!location.OptionalEventId.IsLeft && location.EncountersPool.ContainsKey(encounterId))
                    {
                        eventId = location.EventId;
                        return true;
                    }
                }

                return false;
            }
        }

        // PORTED_RVA: 0x5e06ff8
        public void MarkLocationAsUsed(string locationId, string questId)
        {
            if (TryGetEvent(locationId, out IGlobalMapEvent @event))
            {
                _eventCommands[@event] = new RefreshEventCommand(_context, @event, locationId, questId, true, _logger, this);
            }
        }

        // PORTED_RVA: 0x5e070e0
        public void MarkLocationAsUnused(string locationId)
        {
            if (TryGetEvent(locationId, out IGlobalMapEvent @event))
            {
                _eventCommands[@event] = new DeferredDespawnRegionalEncountersEventCommand(_context, @event, locationId, _lifetimes, _logger);
            }
        }

        // PORTED_RVA: 0x5e071b8
        public void MarkLocationAsUnusedWithoutDeferred(string locationId)
        {
            if (TryGetEvent(locationId, out IGlobalMapEvent @event))
            {
                _eventCommands[@event] = new DespawnRegionalEncountersEventCommand(_context, @event, locationId, _logger);
            }
        }

        // PORTED_RVA: 0x5e07280
        private bool IsEncounterActive(string locationId)
        {
            return _activeEncounters.ContainsKey(locationId);
        }

        // PORTED_RVA: 0x5e068d0
        private bool TryGetEvent(string locationId, out IGlobalMapEvent @event)
        {
            @event = null;
            if (!Description.LocationsPool.TryGetValue(locationId, out RegionalLocationDescription location) || location.OptionalEventId.IsLeft)
            {
                return false;
            }

            @event = _context.Player.GlobalMapMovement.LocationEvents[location.OptionalEventId.AsRight];
            return true;
        }

        // PORTED_RVA: 0x5e07328
        private void CallEventEnded(IGlobalMapEvent @event, GlobalMapLocationDescription mapLocation)
        {
            if (!TryGetEvent(mapLocation.Id, out IGlobalMapEvent _))
            {
                return;
            }

            if (@event.Description is RegionalEncountersGlobalMapEventDescription)
            {
                FreeOpenedLocation(mapLocation);
                if (!IsEncounterActive(mapLocation.Id) && _lifetimes.Release(mapLocation.Id))
                {
                    VisitedLocationDespawned(mapLocation.Id);
                }
            }
            else
            {
                ExternalEventEnded(mapLocation);
            }
        }

        // PORTED_RVA: 0x5e07484
        private void FreeOpenedLocation(GlobalMapLocationDescription mapLocation)
        {
            if (_lifetimes.TryGetOpenedLevel(mapLocation.Id, out int level))
            {
                _context.GlobalMap.TryToFreeLocation(mapLocation.Id, level, true, true);
                _lifetimes.ForgetOpenedLevel(mapLocation.Id);
            }
            else if (mapLocation.LevelIds.Count == 1)
            {
                _context.GlobalMap.TryToFreeLocation(mapLocation.Id, true, true);
            }
        }

        // PORTED_RVA: 0x5e0777c
        private void OnEventResumed(IGlobalMapEvent @event, GlobalMapLocationDescription mapLocation)
        {
            if (!TryGetEvent(mapLocation.Id, out IGlobalMapEvent _))
            {
                return;
            }

            if (IsEncounterActive(mapLocation.Id))
            {
                _eventCommands[@event] = new ResetRegionalEncountersEventCommand(_context, @event, mapLocation.Id, Description.AllowLocationResetOnEventResumed, _logger);
            }
            else
            {
                _eventCommands[@event] = new DeferredDespawnRegionalEncountersEventCommand(_context, @event, mapLocation.Id, _lifetimes, _logger);
            }
        }

        // PORTED_RVA: 0x5e078c0
        protected override void OnDeactivate()
        {
            _context.Player.GlobalMapMovement.EventEnded -= CallEventEnded;
            _context.Player.GlobalMapMovement.EventResumed -= OnEventResumed;
            ExecuteCommands();
        }
    }
}
