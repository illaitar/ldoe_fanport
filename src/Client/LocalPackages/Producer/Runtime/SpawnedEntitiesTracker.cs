// PORTED_CLASS: LocalPackages.Producer.Runtime.SpawnedEntitiesTracker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace LocalPackages.Producer.Runtime
{
    public class SpawnedEntitiesTracker
    {
        private static readonly IReadOnlyList<SpawnedEntity> EmptyGroup = Array.Empty<SpawnedEntity>();
        private readonly Dictionary<string, HashSet<string>> _trackedEntities = new Dictionary<string, HashSet<string>>();
        private readonly List<SpawnedEntity> _spawned = new List<SpawnedEntity>();
        private readonly Dictionary<string, List<SpawnedEntity>> _spawnedByGroup = new Dictionary<string, List<SpawnedEntity>>(StringComparer.Ordinal);

        // PORTED_RVA: 0x5f1a5a0
        public ProducerEntityEvents Events { get; } = new ProducerEntityEvents();

        // PORTED_RVA: 0x5f1a5a8
        public IReadOnlyList<SpawnedEntity> Spawned => _spawned;

        // PORTED_RVA: 0x5f1a5b0
        public int SpawnedCount => _spawned.Count;

        // PORTED_RVA: 0x5f1a5f8
        // PORTED_RVA: 0x5f1a600
        public bool RecreateCharactersOnResume { get; set; }

        // PORTED_RVA: 0x5f1ab24
        public SpawnedEntitiesTracker()
        {
        }

        // PORTED_RVA: 0x5f0ecb0
        public void TrackSpawn(SpawnedEntity spawn)
        {
            if (spawn == null)
                return;

            _spawned.Add(spawn);
            string group = spawn.Group ?? string.Empty;
            if (!_spawnedByGroup.TryGetValue(group, out List<SpawnedEntity> list))
            {
                list = new List<SpawnedEntity>();
                _spawnedByGroup[group] = list;
            }

            list.Add(spawn);
        }

        // PORTED_RVA: 0x5f0d68c
        public IReadOnlyList<SpawnedEntity> SpawnedInGroup(string group)
        {
            string key = group ?? string.Empty;
            return _spawnedByGroup.TryGetValue(key, out List<SpawnedEntity> list) ? list : EmptyGroup;
        }

        // PORTED_RVA: 0x5f1a608
        public void WatchCharacter(SpawnedEntity spawn, CharacterModel character, bool nonSerializable = false)
        {
            if (spawn == null || character == null)
                return;

            bool transient = RecreateCharactersOnResume && spawn.CleanupOnEnd;
            Events.WatchCharacter(spawn, character, transient, nonSerializable);
        }

        // PORTED_RVA: 0x5f1a648
        public void WatchObject(SpawnedEntity spawn, LocationObjectModel model)
        {
            if (spawn == null || model == null)
                return;

            Events.WatchObject(spawn, model);
        }

        // PORTED_RVA: 0x5f1a66c
        public bool WatchForeignCharacter(SpawnedEntity spawn, CharacterModel character)
        {
            if (spawn == null || character == null || Events.IsWatching(character))
                return false;

            Events.WatchCharacter(spawn, character, false, false);
            return true;
        }

        // PORTED_RVA: 0x5f1a6e0
        public bool WatchForeignObject(SpawnedEntity spawn, LocationObjectModel model)
        {
            if (spawn == null || model == null || Events.IsWatching(model))
                return false;

            Events.WatchObject(spawn, model);
            return true;
        }

        // PORTED_RVA: 0x5f1a74c
        public void Unwatch(SpawnedEntity spawn)
        {
            Events.Release(spawn);
        }

        // PORTED_RVA: 0x5f1a764
        public int KilledCount(string group)
        {
            IReadOnlyList<SpawnedEntity> list = group == null ? _spawned : SpawnedInGroup(group);
            int count = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Killed)
                    count++;
            }

            return count;
        }

        // PORTED_RVA: 0x5f1a8c8
        public void Track(string key, string entityIndex)
        {
            if (string.IsNullOrEmpty(key))
                return;

            if (!_trackedEntities.TryGetValue(key, out HashSet<string> set))
            {
                set = new HashSet<string>();
                _trackedEntities[key] = set;
            }

            set.Add(entityIndex);
        }

        // PORTED_RVA: 0x5f0a178
        public HashSet<string> GetAll(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            return _trackedEntities.TryGetValue(key, out HashSet<string> set) ? set : null;
        }

        // PORTED_RVA: 0x5f1a9e0
        public int Count(string key)
        {
            if (string.IsNullOrEmpty(key))
                return 0;

            return _trackedEntities.TryGetValue(key, out HashSet<string> set) ? set.Count : 0;
        }

        // PORTED_RVA: 0x5f1aa80
        public void Clear(string key)
        {
            if (string.IsNullOrEmpty(key))
                return;

            if (_trackedEntities.TryGetValue(key, out HashSet<string> set))
                set.Clear();
        }

        // PORTED_RVA: 0x5f0db90
        public void Untrack(SpawnedEntity spawn)
        {
            if (spawn == null || !_spawned.Remove(spawn))
                return;

            string group = spawn.Group ?? string.Empty;
            if (_spawnedByGroup.TryGetValue(group, out List<SpawnedEntity> list))
                list.Remove(spawn);

            Events.Release(spawn);
            if (string.IsNullOrEmpty(spawn.Uid))
                return;

            foreach (HashSet<string> set in _trackedEntities.Values)
                set.Remove(spawn.Uid);
        }

        // PORTED_RVA: 0x5f0dfbc
        public void ClearAll()
        {
            Events.Clear();
            _spawned.Clear();
            _spawnedByGroup.Clear();
        }
    }
}
