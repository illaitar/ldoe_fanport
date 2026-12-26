// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.EncountersFinder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class EncountersFinder
    {
        private readonly EntityContext _context;
        private readonly EncountersStageDescription _description;
        private readonly IReadOnlyDictionary<string, string> _activeEncounters;
        private readonly IReadOnlyDictionary<string, int> _completedEncountersCooldowns;
        private readonly GlobalMapEventsHandler _globalMapEventsHandler;
        private readonly IEncountersProvider _encountersProvider;
        private readonly IDebugLogger _logger;
        private readonly List<RegionalLocationDescription> _preferredLocations;
        private readonly PointsGroupCapacity _capacity;

        // PORTED_RVA: 0x5e0f8a8
        public EncountersFinder(EntityContext context, EncountersStageDescription description, IReadOnlyDictionary<string, string> activeEncounters, IReadOnlyDictionary<string, int> completedEncountersCooldowns, GlobalMapEventsHandler globalMapEventsHandler, IDebugLogger logger)
        {
            _capacity = new PointsGroupCapacity();
            _context = context;
            _description = description;
            _activeEncounters = activeEncounters;
            _completedEncountersCooldowns = completedEncountersCooldowns;
            _globalMapEventsHandler = globalMapEventsHandler;
            _encountersProvider = description.EncountersProvider.CreateProvider(context);
            _logger = logger;
            _preferredLocations = new List<RegionalLocationDescription>(_description.EncountersProvider.LocationsPool.Count);
        }

        // PORTED_RVA: 0x5e0fa64
        public RegionalEncounterDescription Find(int maxBossPoints, out string requirementType)
        {
            IReadOnlyList<RegionalLocationDescription> preferredLocations = GetPreferredLocations(true);
            _encountersProvider.TryGet(preferredLocations, out IEnumerable<RegionalLocationDescription> outputLocations);
            if (TryGetStrongPreferredEncounter(outputLocations, maxBossPoints, out RegionalEncounterDescription encounter))
            {
                requirementType = "strong";
                return encounter;
            }

            requirementType = "weak";
            return GetWeakPreferredEncounter(outputLocations, maxBossPoints);
        }

        // PORTED_RVA: 0x5e107c0
        public int CountPlaceableLocations()
        {
            string currentLocationId = GetCurrentLocationId();
            _capacity.Clear();
            int count = 0;
            foreach (RegionalLocationDescription location in _description.EncountersProvider.LocationsPool.Values)
            {
                if (IsAvailableLocation(location.Id, currentLocationId, false) && TryReservePoint(location.Id))
                {
                    count++;
                }
            }

            return count;
        }

        // PORTED_RVA: 0x5e0fbc8
        private IReadOnlyList<RegionalLocationDescription> GetPreferredLocations(bool excludeIfContainsEncounter)
        {
            string currentLocationId = GetCurrentLocationId();
            _preferredLocations.Clear();
            foreach (RegionalLocationDescription location in _description.EncountersProvider.LocationsPool.Values)
            {
                if (IsAvailableLocation(location.Id, currentLocationId, excludeIfContainsEncounter) && HasFreePoint(location.Id))
                {
                    _preferredLocations.Add(location);
                }
            }

            return _preferredLocations;
        }

        // PORTED_RVA: 0x5e10980
        private string GetCurrentLocationId()
        {
            if (_description.EncountersProvider is SerialEncountersProviderDescription)
            {
                return null;
            }

            GlobalMapMovement movement = _context.Player.GlobalMapMovement;
            return (movement.IsMoving ? movement.LastGlobalMapLocationDescription : movement.GlobalMapLocationDescription).Id;
        }

        // PORTED_RVA: 0x5e10a28
        private bool IsAvailableLocation(string locationId, string currentLocationId, bool excludeIfContainsEncounter)
        {
            if (currentLocationId == locationId)
            {
                return false;
            }

            if (excludeIfContainsEncounter && _activeEncounters.ContainsKey(locationId))
            {
                return false;
            }

            return _globalMapEventsHandler.IsLocationAvailable(locationId);
        }

        // PORTED_RVA: 0x5e10ba8
        private bool HasFreePoint(string locationId)
        {
            if (_globalMapEventsHandler.HasPointAssociation(locationId))
            {
                return true;
            }

            if (!_globalMapEventsHandler.TryGetPointsGroup(locationId, out string pointsGroup))
            {
                return true;
            }

            return _globalMapEventsHandler.CountFreePoints(pointsGroup) > 0;
        }

        // PORTED_RVA: 0x5e10b20
        private bool TryReservePoint(string locationId)
        {
            if (_globalMapEventsHandler.HasPointAssociation(locationId))
            {
                return true;
            }

            if (!_globalMapEventsHandler.TryGetPointsGroup(locationId, out string pointsGroup))
            {
                return true;
            }

            int freePointsCount = _globalMapEventsHandler.CountFreePoints(pointsGroup);
            return _capacity.TryReserve(pointsGroup, freePointsCount);
        }

        // PORTED_RVA: 0x5e0fe3c
        private bool TryGetStrongPreferredEncounter(IEnumerable<RegionalLocationDescription> preferredLocations, int maxBossPoints, out RegionalEncounterDescription strongPreferredEncounter)
        {
            strongPreferredEncounter = null;
            foreach (RegionalLocationDescription location in preferredLocations)
            {
                if (_encountersProvider.TryGet(location.EncountersPool.Values.Where(encounter => StrongRequirement(encounter, maxBossPoints)), out IEnumerable<RegionalEncounterDescription> outputEncounters))
                {
                    strongPreferredEncounter = outputEncounters.FirstOrDefault();
                    break;
                }
            }

            return strongPreferredEncounter != null;
        }

        // PORTED_RVA: 0x5e10320
        private RegionalEncounterDescription GetWeakPreferredEncounter(IEnumerable<RegionalLocationDescription> preferredLocations, int maxBossPoints)
        {
            foreach (RegionalLocationDescription location in preferredLocations)
            {
                if (_encountersProvider.TryGet(location.EncountersPool.Values.Where(encounter => WeakRequirement(encounter, maxBossPoints)), out IEnumerable<RegionalEncounterDescription> outputEncounters))
                {
                    return outputEncounters.FirstOrDefault();
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5e10c24
        private bool StrongRequirement(RegionalEncounterDescription encounter, int maxBossPoints)
        {
            if (!WeakRequirement(encounter, maxBossPoints))
            {
                return false;
            }

            if (_completedEncountersCooldowns.ContainsKey(encounter.Id))
            {
                return false;
            }

            if (!encounter.AvailabilityRequirement.Check(_context.Player, _context.Arguments))
            {
                return false;
            }

            if (_globalMapEventsHandler.EncountersExclusionTable.TryGetValue(encounter.Id, out ValueTuple<bool, HashSet<string>> exclusion)
                && !exclusion.Item1
                && _activeEncounters.Values.Any(questId => exclusion.Item2.Contains(questId)))
            {
                return false;
            }

            return true;
        }

        // PORTED_RVA: 0x5e10f74
        private bool WeakRequirement(RegionalEncounterDescription encounter, int maxBossPoints)
        {
            if (_context.Player.QuestsCollection.GetQuestInfo(encounter.Id).InProgress)
            {
                return false;
            }

            if (_completedEncountersCooldowns.ContainsKey(encounter.Id) && !encounter.CanBeRestarted)
            {
                return false;
            }

            if (_description.EncountersInfo[encounter.Id].BossPoints > maxBossPoints)
            {
                return false;
            }

            if (_globalMapEventsHandler.EncountersExclusionTable.TryGetValue(encounter.Id, out ValueTuple<bool, HashSet<string>> exclusion)
                && exclusion.Item1
                && _activeEncounters.Values.Any(questId => exclusion.Item2.Contains(questId)))
            {
                return false;
            }

            return true;
        }
    }
}
