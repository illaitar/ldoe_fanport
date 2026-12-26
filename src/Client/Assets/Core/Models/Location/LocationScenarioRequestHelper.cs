// PORTED_CLASS: Assets.Core.Models.Location.LocationScenarioRequestHelper
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location
{
    public static class LocationScenarioRequestHelper
    {
        public const string StorageKey = "location_scenario_requests";

        // PORTED_RVA: 0x5cfc094
        public static bool TryRequest(IDictionary<string, LocationDescription> locations, PlayerStorageModels storages, string locationId, string scenarioId, string ownerId, out string error)
        {
            if (string.IsNullOrEmpty(ownerId))
            {
                error = "Сценарий '" + scenarioId + "' на локации '" + locationId + "' запрошен без владельца";
                return false;
            }
            if (!locations.TryGetValue(locationId, out LocationDescription location))
            {
                error = "Локация '" + locationId + "' не найдена";
                return false;
            }
            if (HasOnRequestRule(location, scenarioId))
            {
                AddOwner(storages, locationId, scenarioId, ownerId);
                error = null;
                return true;
            }
            error = "На локации '" + locationId + "' нет правила сценария '" + scenarioId + "' со start: on_request и простым id";
            return false;
        }

        // PORTED_RVA: 0x5cfc4c0
        public static bool AddOwner(PlayerStorageModels storages, string locationId, string scenarioId, string ownerId)
        {
            PlayerStorageModel storage = storages.GetModel(StorageKey);
            IDictionary<string, object> requests = RequestsOf(storage, locationId);
            List<string> owners = requests.GetStringList(scenarioId, new List<string>());
            if (owners.Contains(ownerId))
            {
                return false;
            }
            owners.Add(ownerId);
            Dictionary<string, object> updated = new Dictionary<string, object>(requests);
            updated[scenarioId] = owners;
            storage.SetProperty(locationId, updated);
            return true;
        }

        // PORTED_RVA: 0x5cfc7e4
        public static bool Release(PlayerStorageModels storages, string locationId, string scenarioId, string ownerId)
        {
            if (!TryGetRequests(storages, locationId, out PlayerStorageModel storage, out IDictionary<string, object> requests))
            {
                return false;
            }
            List<string> owners = requests.GetStringList(scenarioId, null);
            if (owners == null || !owners.Remove(ownerId))
            {
                return false;
            }
            Dictionary<string, object> updated = new Dictionary<string, object>(requests);
            if (owners.Count < 1)
            {
                updated.Remove(scenarioId);
            }
            else
            {
                updated[scenarioId] = owners;
            }
            Store(storage, locationId, updated);
            return true;
        }

        // PORTED_RVA: 0x5cfcb94
        public static bool ReleaseAllOwners(PlayerStorageModels storages, string locationId, string scenarioId)
        {
            if (!TryGetRequests(storages, locationId, out PlayerStorageModel storage, out IDictionary<string, object> requests))
            {
                return false;
            }
            if (!requests.ContainsKey(scenarioId))
            {
                return false;
            }
            Dictionary<string, object> updated = new Dictionary<string, object>(requests);
            updated.Remove(scenarioId);
            Store(storage, locationId, updated);
            return true;
        }

        // PORTED_RVA: 0x5cfcd04
        public static bool ReleaseOwner(PlayerStorageModels storages, string ownerId)
        {
            if (!storages.HasModel(StorageKey))
            {
                return false;
            }
            PlayerStorageModel storage = storages.GetModel(StorageKey);
            List<string> locationIds = new List<string>(storage.PropertiesNode.Keys);
            bool released = false;
            for (int i = 0; i < locationIds.Count; i++)
            {
                string locationId = locationIds[i];
                IDictionary<string, object> requests = RequestsOf(storage, locationId);
                List<string> scenarioIds = new List<string>(requests.Keys);
                for (int j = 0; j < scenarioIds.Count; j++)
                {
                    released |= Release(storages, locationId, scenarioIds[j], ownerId);
                }
            }
            return released;
        }

        // PORTED_RVA: 0x5cfcf70
        public static List<string> GetRequested(PlayerStorageModels storages, string locationId)
        {
            if (!TryGetRequests(storages, locationId, out PlayerStorageModel _, out IDictionary<string, object> requests))
            {
                return null;
            }
            List<string> result = null;
            foreach (KeyValuePair<string, object> kvp in requests)
            {
                List<string> owners = requests.GetStringList(kvp.Key, null);
                if (owners != null && owners.Count > 0)
                {
                    if (result == null)
                    {
                        result = new List<string>();
                    }
                    result.Add(kvp.Key);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5cfd34c
        public static List<string> GetOwners(PlayerStorageModels storages, string locationId, string scenarioId)
        {
            if (!TryGetRequests(storages, locationId, out PlayerStorageModel _, out IDictionary<string, object> requests))
            {
                return new List<string>();
            }
            return requests.GetStringList(scenarioId, new List<string>());
        }

        // PORTED_RVA: 0x5cfd420
        public static void CollectOwners(PlayerStorageModels storages, HashSet<string> owners)
        {
            if (!storages.HasModel(StorageKey))
            {
                return;
            }
            PlayerStorageModel storage = storages.GetModel(StorageKey);
            List<string> locationIds = new List<string>(storage.PropertiesNode.Keys);
            for (int i = 0; i < locationIds.Count; i++)
            {
                IDictionary<string, object> requests = RequestsOf(storage, locationIds[i]);
                foreach (KeyValuePair<string, object> kvp in requests)
                {
                    owners.UnionWith(requests.GetStringList(kvp.Key, new List<string>()));
                }
            }
        }

        // PORTED_RVA: 0x5cfd890
        public static bool ClearAll(PlayerStorageModels storages)
        {
            if (!storages.HasModel(StorageKey))
            {
                return false;
            }
            PlayerStorageModel storage = storages.GetModel(StorageKey);
            List<string> locationIds = new List<string>(storage.PropertiesNode.Keys);
            if (locationIds.Count < 1)
            {
                return false;
            }
            for (int i = 0; i < locationIds.Count; i++)
            {
                storage.RemoveProperty(locationIds[i]);
            }
            return true;
        }

        // PORTED_RVA: 0x5cfc3fc
        public static bool HasOnRequestRule(LocationDescription location, string scenarioId)
        {
            List<LocationSpawnScenarioRule> rules = location.LocationScenarioSpawnRules;
            for (int i = 0; i < rules.Count; i++)
            {
                if (scenarioId != null && rules[i].OnRequestScenarioId == scenarioId)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5cfc95c
        private static bool TryGetRequests(PlayerStorageModels storages, string locationId, out PlayerStorageModel storage, out IDictionary<string, object> requests)
        {
            storage = null;
            requests = null;
            if (!storages.HasModel(StorageKey))
            {
                return false;
            }
            storage = storages.GetModel(StorageKey);
            if (!storage.PropertiesNode.ContainsKey(locationId))
            {
                return false;
            }
            requests = RequestsOf(storage, locationId);
            return requests.Count > 0;
        }

        // PORTED_RVA: 0x5cfc6d8
        public static IDictionary<string, object> RequestsOf(PlayerStorageModel storage, string locationId)
        {
            if (storage.PropertiesNode.TryGetValue(locationId, out object value) && value is IList)
            {
                return EmptyRaw.Default;
            }
            return storage.PropertiesNode.TryGetNode(locationId);
        }

        // PORTED_RVA: 0x5cfcae0
        private static void Store(PlayerStorageModel storage, string locationId, Dictionary<string, object> requests)
        {
            if (requests.Count < 1)
            {
                storage.RemoveProperty(locationId);
            }
            else
            {
                storage.SetProperty(locationId, requests);
            }
        }
    }
}
