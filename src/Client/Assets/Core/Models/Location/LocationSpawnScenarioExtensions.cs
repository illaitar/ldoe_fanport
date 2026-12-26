// PORTED_CLASS: Assets.Core.Models.Location.LocationSpawnScenarioExtensions
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.LocationEvent;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public static class LocationSpawnScenarioExtensions
    {
        // PORTED_RVA: 0x5cff49c
        // PORTED_RVA: 0x5cffeec
        // PORTED_RVA: 0x5d050d0
        public static IEnumerable<KeyValuePair<string, IAmount>> GetResourceObjects(this IEnumerable<(LocationSpawnScenario, string)> scenarios, IEnumerable<KeyValuePair<string, IAmount>> descriptionResourceObjects)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string _) in scenarios)
            {
                if (scenario.HasResourceObjects)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, IAmount> pair in scenario.ResourceObjects.Select(pair => new KeyValuePair<string, IAmount>(pair.Key, pair.Value.Amount)))
                    {
                        yield return pair;
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, IAmount> pair in descriptionResourceObjects)
                {
                    yield return pair;
                }
            }
        }

        // PORTED_RVA: 0x5cff52c
        // PORTED_RVA: 0x5d009d0
        public static IEnumerable<(string, SimpleObjectGenerateDescription, (IAmount, List<Vector4>)?, string, string)> GetDecorObjects(this IEnumerable<(LocationSpawnScenario, string)> scenarios, IReadOnlyDictionary<string, IAmount> decorObjects, IReadOnlyDictionary<string, List<Vector4>> decorPlaces)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string scenarioKey) in scenarios)
            {
                if (scenario.HasDecorObjects)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, SimpleObjectGenerateDescription> kvp in scenario.DecorObjects)
                    {
                        yield return (kvp.Key, kvp.Value, null, scenario.Id, scenarioKey);
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, IAmount> kvp in decorObjects)
                {
                    List<Vector4> places = decorPlaces.GetValueOrDefault(kvp.Key);
                    yield return (kvp.Key, null, (kvp.Value, places), string.Empty, string.Empty);
                }
            }
        }

        // PORTED_RVA: 0x5cff610
        // PORTED_RVA: 0x5d03a84
        public static IEnumerable<(string, LocationObjectGenerateDescription, string, string)> GetLocationObjects(this IEnumerable<(LocationSpawnScenario, string)> scenarios, IReadOnlyDictionary<string, LocationObjectGenerateDescription> descriptionLocationObjects)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string scenarioKey) in scenarios)
            {
                if (scenario.HasLocationObjects)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, LocationObjectGenerateDescription> kvp in scenario.LocationObjects)
                    {
                        yield return (kvp.Key, kvp.Value, scenarioKey, scenario.Id);
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, LocationObjectGenerateDescription> kvp in descriptionLocationObjects)
                {
                    yield return (kvp.Key, kvp.Value, string.Empty, string.Empty);
                }
            }
        }

        // PORTED_RVA: 0x5cff6e0
        // PORTED_RVA: 0x5d0452c
        public static IEnumerable<KeyValuePair<string, (string, string, bool, LootObjectGenerateDescription, IAmount)>> GetLootObjects(this IEnumerable<(LocationSpawnScenario, string)> scenarios, IEnumerable<KeyValuePair<string, IAmount>> locationLootObjects)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string scenarioKey) in scenarios)
            {
                if (scenario.HasLootObjects)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, LootObjectGenerateDescription> kvp in scenario.LootObjects)
                    {
                        yield return new KeyValuePair<string, (string, string, bool, LootObjectGenerateDescription, IAmount)>(
                            kvp.Key,
                            (scenarioKey, scenario.Id, kvp.Value.Places.Count != 0, kvp.Value, kvp.Value.Amount));
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, IAmount> kvp in locationLootObjects)
                {
                    yield return new KeyValuePair<string, (string, string, bool, LootObjectGenerateDescription, IAmount)>(
                        kvp.Key,
                        (string.Empty, string.Empty, false, null, kvp.Value));
                }
            }
        }

        // PORTED_RVA: 0x5cff770
        // PORTED_RVA: 0x5d0156c
        public static IEnumerable<KeyValuePair<string, (string, bool, SimpleObjectGenerateDescription, IAmount)>> GetDragBoxes(this IEnumerable<(LocationSpawnScenario, string)> scenarios, IEnumerable<KeyValuePair<string, IAmount>> descriptionDragBoxObjects)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string scenarioKey) in scenarios)
            {
                if (scenario.HasDragBoxes)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, SimpleObjectGenerateDescription> kvp in scenario.DragBoxObjects)
                    {
                        yield return new KeyValuePair<string, (string, bool, SimpleObjectGenerateDescription, IAmount)>(
                            kvp.Key,
                            (scenarioKey, true, kvp.Value, kvp.Value.Amount));
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, IAmount> kvp in descriptionDragBoxObjects)
                {
                    yield return new KeyValuePair<string, (string, bool, SimpleObjectGenerateDescription, IAmount)>(
                        kvp.Key,
                        (string.Empty, false, null, kvp.Value));
                }
            }
        }

        // PORTED_RVA: 0x5cff840
        // PORTED_RVA: 0x5d000dc
        public static IEnumerable<LocationCharacterDescription> GetAvatars(this IEnumerable<(LocationSpawnScenario, string)> scenarios, IEnumerable<LocationCharacterDescription> locationDescriptionAvatars)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string _) in scenarios)
            {
                if (scenario.HasAvatarsObjects)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (LocationCharacterDescription avatar in scenario.Avatars)
                    {
                        yield return avatar;
                    }
                }
            }
            if (!overridden)
            {
                foreach (LocationCharacterDescription avatar in locationDescriptionAvatars)
                {
                    yield return avatar;
                }
            }
        }

        // PORTED_RVA: 0x5cff910
        // PORTED_RVA: 0x5d06aac
        public static IEnumerable<(string, SpawnZoneDescription, string)> GetSpawnZones(this IEnumerable<(LocationSpawnScenario, string)> scenarios, IReadOnlyDictionary<string, SpawnZoneDescription> descriptionSpawnZones)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string scenarioKey) in scenarios)
            {
                if (scenario.HasSpawnZones)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, SpawnZoneDescription> kvp in scenario.SpawnZones)
                    {
                        yield return (kvp.Key, kvp.Value, scenarioKey);
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, SpawnZoneDescription> kvp in descriptionSpawnZones)
                {
                    yield return (kvp.Key, kvp.Value, string.Empty);
                }
            }
        }

        // PORTED_RVA: 0x5cff9a0
        // PORTED_RVA: 0x5d0751c
        public static IEnumerable<KeyValuePair<string, (LocationTransportDescription, string)>> GetTransports(this IEnumerable<(LocationSpawnScenario, string)> scenarios, Dictionary<string, LocationTransportDescription> locationDescriptionTransports)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string scenarioKey) in scenarios)
            {
                if (scenario.HasTransports)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, LocationTransportDescription> kvp in scenario.Transports)
                    {
                        yield return new KeyValuePair<string, (LocationTransportDescription, string)>(kvp.Key, (kvp.Value, scenarioKey));
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, LocationTransportDescription> kvp in locationDescriptionTransports)
                {
                    yield return new KeyValuePair<string, (LocationTransportDescription, string)>(kvp.Key, (kvp.Value, string.Empty));
                }
            }
        }

        // PORTED_RVA: 0x5cffa30
        // PORTED_RVA: 0x5d03128
        public static IEnumerable<KeyValuePair<string, ILocationEventDescription>> GetLocationEvents(this IEnumerable<(LocationSpawnScenario, string)> scenarios, IEnumerable<KeyValuePair<string, ILocationEventDescription>> descriptionEvents)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string _) in scenarios)
            {
                if (scenario.HasEvents)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, ILocationEventDescription> kvp in scenario.Events)
                    {
                        yield return kvp;
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, ILocationEventDescription> kvp in descriptionEvents)
                {
                    yield return kvp;
                }
            }
        }

        // PORTED_RVA: 0x5cffb00
        // PORTED_RVA: 0x5d02858
        public static IEnumerable<(string, Vector3, string)> GetEntranceSlots(this IEnumerable<(LocationSpawnScenario, string)> scenarios, LocationViewDescription viewDescription)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string scenarioKey) in scenarios)
            {
                if (scenario.HasEntranceSlots)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, Vector3> kvp in scenario.EntranceSlots)
                    {
                        yield return (kvp.Key, kvp.Value, scenarioKey);
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, Vector3> kvp in viewDescription.EntranceSlots)
                {
                    yield return (kvp.Key, kvp.Value, string.Empty);
                }
            }
        }

        // PORTED_RVA: 0x5cffbd0
        // PORTED_RVA: 0x5d02058
        public static IEnumerable<KeyValuePair<string, IAmount>> GetEntranceHeights(this IEnumerable<(LocationSpawnScenario, string)> scenarios, LocationViewDescription viewDescription)
        {
            bool overridden = false;
            foreach ((LocationSpawnScenario scenario, string _) in scenarios)
            {
                if (scenario.HasEntranceHeights)
                {
                    overridden = overridden || scenario.IsOverride;
                    foreach (KeyValuePair<string, IAmount> kvp in scenario.EntranceHeights)
                    {
                        yield return kvp;
                    }
                }
            }
            if (!overridden)
            {
                foreach (KeyValuePair<string, IAmount> kvp in viewDescription.EntranceHeights)
                {
                    yield return kvp;
                }
            }
        }

        // PORTED_RVA: 0x5cffca0
        // PORTED_RVA: 0x5cfff74
        // PORTED_RVA: 0x5d05c94
        public static IEnumerable<string> GetSpawnScenarioIds(this IEnumerable<LocationSpawnScenarioRule> scenarioSpawnRules, IPlayer player, IArguments arguments, List<string> requestedScenarioIds)
        {
            HashSet<string> incompatibleScenarios = new HashSet<string>();
            HashSet<string> yieldedScenarios = new HashSet<string>();
            foreach (LocationSpawnScenarioRule rule in scenarioSpawnRules)
            {
                if (!IsRulePassed(rule, player, arguments, requestedScenarioIds))
                {
                    continue;
                }
                incompatibleScenarios.Add(rule.IncompatibleScenarioIds);
                foreach (string id in rule.Scenario.ScenarioIds())
                {
                    if (!incompatibleScenarios.Contains(id) && yieldedScenarios.Add(id))
                    {
                        yield return id;
                    }
                }
                if (rule.ChildScenarios.Count > 0)
                {
                    foreach (string id in rule.ChildScenarios.SelectMany(childScenario => childScenario.ScenarioIds()))
                    {
                        if (yieldedScenarios.Add(id))
                        {
                            yield return id;
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x5cffd60
        private static bool IsRulePassed(LocationSpawnScenarioRule rule, IPlayer player, IArguments arguments, List<string> requestedScenarioIds)
        {
            if (rule.InvalidStart == null)
            {
                if (!rule.IsOnRequest)
                {
                    return rule.Requirement.Check(player, arguments);
                }
                if (requestedScenarioIds != null && rule.OnRequestScenarioId != null)
                {
                    return requestedScenarioIds.Contains(rule.OnRequestScenarioId);
                }
            }
            return false;
        }
    }
}
