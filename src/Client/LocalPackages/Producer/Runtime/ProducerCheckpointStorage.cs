// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerCheckpointStorage
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Users;

namespace LocalPackages.Producer.Runtime
{
    public static class ProducerCheckpointStorage
    {
        public const string PlayerStorageId = "producer";
        public const string PlayerStorageProperty = "checkpoints";
        public const string LocationStorageId = "producer_locations";
        public const string LocationLifecycleKey = "lifecycle_id";
        public const string LocationCheckpointsKey = "checkpoints";

        // PORTED_RVA: 0x5d8a368
        public static ProducerCheckpointStore ForPlayer(Player player)
        {
            if (player == null || player.PlayerStorages == null)
            {
                return null;
            }

            PlayerStorageModel storage = player.PlayerStorages.GetModel(PlayerStorageId);
            if (storage == null)
            {
                return null;
            }

            storage.PropertiesNode.TryGetValue(PlayerStorageProperty, out object raw);
            if (raw is ProducerCheckpointStore existing)
            {
                return existing;
            }

            ProducerCheckpointStore store = new ProducerCheckpointStore(raw, MarkChanged);
            storage.SetProperty(PlayerStorageProperty, store);
            return store;
        }

        // PORTED_RVA: 0x5d8a4e8
        public static ProducerCheckpointStore ForLocation(Player player, LocationModel location)
        {
            if (player == null || location == null || player.PlayerStorages == null)
            {
                return null;
            }

            PlayerStorageModel storage = player.PlayerStorages.GetModel(LocationStorageId);
            if (storage == null)
            {
                return null;
            }

            object raw = FindLocationCheckpoints(storage, location);
            if (raw is ProducerCheckpointStore existing)
            {
                return existing;
            }

            ProducerCheckpointStore store = new ProducerCheckpointStore(raw, MarkChanged);
            Dictionary<string, object> entry = new Dictionary<string, object>
            {
                [LocationLifecycleKey] = location.LifecycleId,
                [LocationCheckpointsKey] = store
            };
            storage.SetProperty(location.Id, entry);
            return store;
        }

        // PORTED_RVA: 0x5d8a8b8
        public static ProducerCheckpointStore FindForPlayer(Player player)
        {
            if (player?.PlayerStorages?.HasModel(PlayerStorageId) == true)
            {
                return ForPlayer(player);
            }

            return null;
        }

        // PORTED_RVA: 0x5d8a97c
        public static ProducerCheckpointStore FindForLocation(Player player, LocationModel location)
        {
            if (player == null || location == null || player.PlayerStorages?.HasModel(LocationStorageId) != true)
            {
                return null;
            }

            PlayerStorageModel storage = player.PlayerStorages.GetModel(LocationStorageId);
            if (!storage.PropertiesNode.ContainsKey(location.Id))
            {
                return null;
            }

            if (FindLocationCheckpoints(storage, location) != null)
            {
                return ForLocation(player, location);
            }

            storage.RemoveProperty(location.Id);
            return null;
        }

        // PORTED_RVA: 0x5d8a6e0
        private static object FindLocationCheckpoints(PlayerStorageModel storage, LocationModel location)
        {
            if (!storage.PropertiesNode.TryGetValue(location.Id, out object rawEntry))
            {
                return null;
            }

            if (!(rawEntry is IDictionary<string, object> entry))
            {
                return null;
            }

            if (!entry.TryGetValue(LocationLifecycleKey, out object lifecycleId) || !object.Equals(lifecycleId, location.LifecycleId))
            {
                return null;
            }

            return entry.TryGetValue(LocationCheckpointsKey, out object checkpoints) ? checkpoints : null;
        }

        // PORTED_RVA: 0x5d8aac4
        internal static void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }
    }
}
