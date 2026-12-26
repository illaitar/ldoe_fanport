// PORTED_CLASS: Assets.Core.Models.Location.Spawners.SpawnerDescription
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Pools;
using Assets.Core.Models.Users;
using Client.Models.Location;
using Core.Models.Typed;
using Extensions;
using UnityEngine;
using Random = System.Random;

namespace Assets.Core.Models.Location.Spawners
{
    public abstract class SpawnerDescription : TypedDescription, ISpawnerDescription, ITypedDescription, IDescription, global::Assets.Core.Models.Identified.IIdentified, ITyped
    {
        private readonly SpawnerPoolDescription _alwaysPickedPool;
        private readonly SpawnerPoolDescription _lastWeightedPool;
        private readonly double _totalWeight;

        // PORTED_RVA: 0x5d17f60
        public IReadOnlyList<SpawnerPoolDescription> Pools { get; }
        // PORTED_RVA: 0x5d17f68
        public bool IsOnRequest { get; }
        // PORTED_RVA: 0x5d17f70
        public string InvalidStart { get; }

        // PORTED_RVA: 0x5d18708
        private bool HasAnyPickablePool => _alwaysPickedPool != null || _totalWeight > 0.0;

        // PORTED_RVA: 0x5d18bf4
        protected virtual bool FiltersByNavMesh => true;

        // PORTED_RVA: 0x5d18bfc
        protected virtual bool JoinsSpawnerParty => false;

        // PORTED_RVA: 0x5d14598
        protected SpawnerDescription(string id, IDictionary<string, object> descrNode, IReadOnlyList<SpawnerPoolDescription> pools)
            : base(id, descrNode)
        {
            Pools = pools;
            string start = descrNode.GetString("start", string.Empty);
            IsOnRequest = start == "on_request";
            if (!IsOnRequest && !string.IsNullOrEmpty(start))
            {
                InvalidStart = start;
            }
            if (pools.Count == 1)
            {
                _alwaysPickedPool = pools[0];
                return;
            }
            int weightedCount = 0;
            for (int i = 0; i < pools.Count; i++)
            {
                SpawnerPoolDescription pool = pools[i];
                if (pool.Weight > 0.0)
                {
                    weightedCount++;
                    _lastWeightedPool = pool;
                    _totalWeight += pool.Weight;
                }
            }
            if (weightedCount == 1)
            {
                _alwaysPickedPool = _lastWeightedPool;
            }
        }

        // PORTED_RVA: 0x5d17f78
        public void Spawn(SpawnerContext context, Random random)
        {
            SpawnerPoolDescription pool = DrawPool(random, context.Quota);
            if (pool == null)
            {
                return;
            }
            if (pool.IsEmpty)
            {
                context.Quota?.TrySpend(pool.PoolId);
                return;
            }
            if (pool.Rows.Count == 0)
            {
                return;
            }
            using (PooledList<Vector3> places = PooledList<Vector3>.Get())
            {
                CollectPlaces(context, random, places.List);
                if (places.List.Count != 0)
                {
                    SpawnZone zone = LocationSpawnHelper.BuildSpawnZone(context.Location, places.List, random, FiltersByNavMesh);
                    if (zone.SpawnPointsCount != 0 && SpawnRows(context.Location, pool, zone, random))
                    {
                        SpendQuota(context, pool);
                    }
                    zone.Release();
                }
            }
        }

        // PORTED_RVA: 0x5d18728
        private void SpendQuota(SpawnerContext context, SpawnerPoolDescription pool)
        {
            context.Quota?.TrySpend(pool.PoolId);
        }

        // PORTED_RVA: 0x5d1826c
        public SpawnerPoolDescription DrawPool(Random random, PoolQuota quota)
        {
            if (quota == null)
            {
                return PickPool(random);
            }
            if (Pools.Count == 1)
            {
                SpawnerPoolDescription single = Pools[0];
                return quota.Remaining(single.PoolId) >= 1 ? single : null;
            }
            int availableCount = 0;
            SpawnerPoolDescription lastAvailable = null;
            double availableWeight = 0.0;
            for (int i = 0; i < Pools.Count; i++)
            {
                SpawnerPoolDescription pool = Pools[i];
                if (pool.Weight > 0.0 && quota.Remaining(pool.PoolId) > 0)
                {
                    availableCount++;
                    availableWeight += pool.Weight;
                    lastAvailable = pool;
                }
            }
            if (availableCount < 2)
            {
                return lastAvailable;
            }
            double roll = random.NextDouble();
            double accumulated = 0.0;
            for (int i = 0; i < Pools.Count; i++)
            {
                SpawnerPoolDescription pool = Pools[i];
                if (pool.Weight > 0.0 && quota.Remaining(pool.PoolId) > 0)
                {
                    accumulated += pool.Weight;
                    if (roll * availableWeight < accumulated)
                    {
                        return pool;
                    }
                }
            }
            return lastAvailable;
        }

        // PORTED_RVA: 0x5d18a50
        public SpawnerPoolDescription PickPool(Random random)
        {
            if (_alwaysPickedPool != null)
            {
                return _alwaysPickedPool;
            }
            if (_totalWeight <= 0.0)
            {
                return null;
            }
            double roll = random.NextDouble();
            double accumulated = 0.0;
            for (int i = 0; i < Pools.Count; i++)
            {
                SpawnerPoolDescription pool = Pools[i];
                if (pool.Weight > 0.0)
                {
                    accumulated += pool.Weight;
                    if (roll * _totalWeight < accumulated)
                    {
                        return pool;
                    }
                }
            }
            return _lastWeightedPool;
        }

        protected abstract void CollectPlaces(SpawnerContext context, Random random, List<Vector3> places);

        // PORTED_RVA: 0x5d18c04
        protected virtual float RotationFor(Random random)
        {
            return (float)random.NextDouble() * 360f;
        }

        // PORTED_RVA: 0x5d1450c
        protected static List<SpawnerPoolDescription> BuildAvatarsPools(string spawnerId, IDictionary<string, object> descrNode)
        {
            return BuildPools(spawnerId, descrNode, SpawnerPoolDescription.FromAvatars, false);
        }

        // PORTED_RVA: 0x5d17c08
        protected static List<SpawnerPoolDescription> BuildSingleAvatarPools(string spawnerId, IDictionary<string, object> descrNode)
        {
            return BuildPools(spawnerId, descrNode, SpawnerPoolDescription.FromSingleAvatar, true);
        }

        // PORTED_RVA: 0x5d18c10
        private static List<SpawnerPoolDescription> BuildPools(string spawnerId, IDictionary<string, object> descrNode, Func<string, string, IDictionary<string, object>, SpawnerPoolDescription> build, bool singlePlace)
        {
            IList<IDictionary<string, object>> rawPools = descrNode.GetNodeList(SpawnerPoolDescription.JsonKey);
            List<SpawnerPoolDescription> pools = new List<SpawnerPoolDescription>(rawPools.Count);
            for (int i = 0; i < rawPools.Count; i++)
            {
                pools.Add(BuildPool(spawnerId, rawPools[i], build, singlePlace));
            }
            return pools;
        }

        // PORTED_RVA: 0x5d18ea8
        private static SpawnerPoolDescription BuildPool(string spawnerId, IDictionary<string, object> rawPool, Func<string, string, IDictionary<string, object>, SpawnerPoolDescription> build, bool singlePlace)
        {
            string type = rawPool.GetString("type", string.Empty);
            if (type == "empty")
            {
                return SpawnerPoolDescription.FromEmpty(SpawnerPoolDescription.SpawnerOwner, spawnerId, rawPool);
            }
            string poolId = rawPool.GetString(SpawnerPoolDescription.PoolKey, string.Empty);
            SpawnerPoolDescription pool = !string.IsNullOrEmpty(poolId)
                ? SpawnerPoolDescription.FromBook(SpawnerPoolDescription.SpawnerOwner, spawnerId, poolId, rawPool, singlePlace)
                : build(SpawnerPoolDescription.SpawnerOwner, spawnerId, rawPool);
            if (string.IsNullOrEmpty(type) || type == "simple")
            {
                return pool;
            }
            return SpawnerPoolDescription.WithUnknownType(pool, SpawnerPoolDescription.SpawnerOwner, spawnerId, type);
        }

        // PORTED_RVA: 0x5d18758
        private bool SpawnRows(LocationModel location, SpawnerPoolDescription pool, SpawnZone zone, Random random)
        {
            bool spawnedAny = false;
            for (int i = 0; i < pool.Rows.Count; i++)
            {
                SpawnerPoolRowDescription row = pool.Rows[i];
                if (!CanSpawn(location, row.AvatarId))
                {
                    continue;
                }
                double amount = row.Character.Amount.Generate(location.Context.Player, location.Arguments);
                int count = (int)amount;
                if (double.IsPositiveInfinity(amount) || count <= 0)
                {
                    continue;
                }
                if (!zone.TryGetNextSpawnPoint(out Vector3 position))
                {
                    return spawnedAny;
                }
                int spawned = 0;
                while (true)
                {
                    SpawnCharacter(location, row.Character, position, RotationFor(random));
                    spawned++;
                    if (count <= spawned)
                    {
                        break;
                    }
                    if (!zone.TryGetNextSpawnPoint(out position))
                    {
                        return true;
                    }
                }
                spawnedAny = true;
            }
            return spawnedAny;
        }

        // PORTED_RVA: 0x5d19d9c
        private bool CanSpawn(LocationModel location, string avatarId)
        {
            if (string.IsNullOrEmpty(avatarId))
            {
                return false;
            }
            return location.Context.References.Avatars.ContainsKey(avatarId)
                && location.Context.References.AvatarsView.ContainsKey(avatarId);
        }

        // PORTED_RVA: 0x5d19e58
        private void SpawnCharacter(LocationModel location, LocationCharacterDescription character, Vector3 position, float rotation)
        {
            CharacterModel model = character.Generate(location, position, rotation);
            if (JoinsSpawnerParty)
            {
                location.AddToParty(Id, model);
            }
        }
    }
}
