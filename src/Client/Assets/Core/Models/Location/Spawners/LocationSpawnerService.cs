// PORTED_CLASS: Assets.Core.Models.Location.Spawners.LocationSpawnerService
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Placement;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.Spawners
{
    public sealed class LocationSpawnerService
    {
        private readonly LocationModel _location;
        private readonly LocationSpawnerModel _model;
        private bool _isBattleLoaded;
        private bool _isSpawning;

        // PORTED_RVA: 0x5d16e8c
        public LocationSpawnerService(LocationModel location, LocationSpawnerModel model)
        {
            _location = location;
            _model = model;
        }

        // PORTED_RVA: 0x5d16ed0
        public void RunSpawners()
        {
            _isBattleLoaded = true;
            RunPendingSpawners();
        }

        // PORTED_RVA: 0x5d16f58
        public bool RunSpawner(string spawnerId, bool isSerialized)
        {
            if (string.IsNullOrEmpty(spawnerId))
            {
                return false;
            }
            if (!_location.Description.Spawners.TryGetValue(spawnerId, out ISpawnerDescription spawner) || !spawner.IsOnRequest)
            {
                return false;
            }
            if (!_model.TryRequest(spawnerId, isSerialized))
            {
                return false;
            }
            if (_isBattleLoaded)
            {
                RunPendingSpawners();
            }
            return true;
        }

        // PORTED_RVA: 0x5d1709c
        public void OnLeave()
        {
            _isBattleLoaded = false;
        }

        // PORTED_RVA: 0x5d16edc
        private void RunPendingSpawners()
        {
            if (_isSpawning)
            {
                return;
            }
            _isSpawning = true;
            RunStartSpawners();
            RunRequestedSpawners();
            _isSpawning = false;
        }

        // PORTED_RVA: 0x5d170a4
        private void RunStartSpawners()
        {
            if (_model.IsStartDone)
            {
                return;
            }
            IReadOnlyList<string> spawnerIds = _location.Description.SpawnerIds;
            if (spawnerIds.Count == 0)
            {
                return;
            }
            _model.MarkStartDone();
            SpawnerContext context = CreateSpawnerContext();
            using (PooledList<int> indices = PooledList<int>.Get())
            {
                PlaceSelection.Pick(spawnerIds.Count, spawnerIds.Count, new Random(SpawnerContext.OrderSeed(_location.Seed)), indices.List);
                for (int i = 0; i < indices.List.Count; i++)
                {
                    string spawnerId = spawnerIds[indices.List[i]];
                    ISpawnerDescription spawner = _location.Description.Spawners[spawnerId];
                    if (!spawner.IsOnRequest)
                    {
                        RunSpawner(context, spawnerId, spawner);
                    }
                }
            }
            _model.StoreQuota(context.Quota, _location.Description.SpawnerLimits);
        }

        // PORTED_RVA: 0x5d17580
        private void RunRequestedSpawners()
        {
            SpawnerContext context = null;
            for (int i = 0; i < _model.RequestCount; i++)
            {
                if (_model.IsFiredAt(i))
                {
                    continue;
                }
                string spawnerId = _model.RequestIdAt(i);
                if (_location.Description.Spawners.TryGetValue(spawnerId, out ISpawnerDescription spawner) && spawner.IsOnRequest)
                {
                    _model.MarkFiredAt(i);
                    context ??= CreateSpawnerContext();
                    RunSpawner(context, spawnerId, spawner);
                }
            }
            if (context != null)
            {
                _model.StoreQuota(context.Quota, _location.Description.SpawnerLimits);
            }
        }

        // PORTED_RVA: 0x5d17738
        private SpawnerContext CreateSpawnerContext()
        {
            SpawnerContext context = new SpawnerContext(_location);
            _model.RestoreQuota(context.Quota);
            return context;
        }

        // PORTED_RVA: 0x5d17840
        private void RunSpawner(SpawnerContext context, string spawnerId, ISpawnerDescription spawner)
        {
            spawner.Spawn(context, new Random(SeedHash.Of(spawnerId, _location.Seed)));
        }
    }
}
