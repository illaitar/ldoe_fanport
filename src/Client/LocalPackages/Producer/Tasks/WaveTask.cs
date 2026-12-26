// PORTED_CLASS: LocalPackages.Producer.Tasks.WaveTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Threading;
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using LocalPackages.Producer.Common.Blackboard;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using Models.Unit;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class WaveTask : ProducerTask<WaveTaskDescription>
    {
        private const int NearPlayerSpawnAttempts = 8;

        private static int _instanceCounter;
        private static readonly Func<object, List<WaveSpawnEntry>> BuildSpawns =
            raw => WaveTaskDescription.BuildSpawns(raw);

        private BoundDataInstanceCache<List<WaveSpawnEntry>> _spawnsCache;
        private readonly System.Random _zoneRandom;
        private readonly Dictionary<string, ShuffledBag<Vector3>> _poiBags;
        private readonly List<CharacterModel> _spawnedCharacters;
        private readonly CharacterModelHandler _characterDiedHandler;
        private LocationModel _location;
        private int _aliveCount;
        private int _totalSpawned;
        private bool _tracksClear;

        // PORTED_RVA: 0x48df57c
        public override bool IsInstant => !_tracksClear;

        // PORTED_RVA: 0x48df58c
        public override bool NeedsTick => _tracksClear;

        // PORTED_RVA: 0x48de3e4
        public WaveTask(WaveTaskDescription description, IProducerContext context)
            : base(description, context)
        {
            _poiBags = new Dictionary<string, ShuffledBag<Vector3>>();
            _spawnedCharacters = new List<CharacterModel>();
            int instanceId = Interlocked.Increment(ref _instanceCounter);
            int idHash = (description?.Id?.GetHashCode()).GetValueOrDefault();
            bool deterministic = description != null && description.DeterministicSeed;
            _zoneRandom = new System.Random(PerInstanceSeed.Compute(
                idHash,
                instanceId,
                deterministic,
                PerInstanceSeed.LaunchEntropy));
            _characterDiedHandler = OnCharacterDied;
        }

        // PORTED_RVA: 0x48de678
        internal override void OnGraphCompiled(CompiledProducerGraph graph, int nodeIndex)
        {
            _tracksClear = graph != null
                && graph.TryGetNext(Description.Id, WaveTaskDescription.ClearedFlowPort, out string nextId)
                && !string.IsNullOrEmpty(nextId);
        }

        // PORTED_RVA: 0x48de754
        protected override void OnStart()
        {
            _location = Context.Location;
            _aliveCount = int.MaxValue;
            if (_location == null)
            {
                _aliveCount = 0;
                CompleteSpawnedAndClear();
                return;
            }

            IEntity player = Context.Entity ?? _location.Context.Player;
            string group = Values.Read("group", Description.Group);
            bool cleanupOnEnd = Values.Read("cleanup_on_end", Description.CleanupOnEnd);
            bool cleanupOnLeave = Values.Read("cleanup_on_leave", Description.CleanupOnLeave);
            List<WaveSpawnEntry> spawns = GetBoundDataInstance(
                "spawns",
                Description.SpawnsRaw,
                ref _spawnsCache,
                BuildSpawns,
                Description.Spawns);

            int spawnedCount = 0;
            foreach (WaveSpawnEntry spawn in spawns)
            {
                if (spawn.Count < 1)
                {
                    continue;
                }

                for (int i = 0; i < spawn.Count; i++)
                {
                    Vector3 spawnPos = GetSpawnPosition(spawn, player);
                    float rotation = UnityEngine.Random.Range(0f, 360f);
                    CharacterModel character = _location.Characters.AddAvatar(
                        spawn.EntityId,
                        spawnPos,
                        _location,
                        player,
                        rotation,
                        string.Empty);
                    character.InitPosition();

                    if (spawn.LinkProducerBlackboard)
                    {
                        Context.BlackboardLinks?.Attach(character.Blackboard);
                    }

                    if (!string.IsNullOrEmpty(spawn.Behaviour))
                    {
                        character.SetBehaviour(spawn.Behaviour);
                    }

                    foreach (BlackboardInjectionEntry entry in spawn.BlackboardInjections)
                    {
                        entry.ApplyTo(character, Context);
                    }

                    string uid = _location.Characters.GetIndex(character);
                    SpawnedEntity spawned = new SpawnedEntity
                    {
                        NodeId = Description.Id,
                        Group = group,
                        CleanupOnEnd = cleanupOnEnd,
                        CleanupOnLeave = cleanupOnLeave,
                        LocationId = _location.Description?.Id,
                        Uid = uid,
                        Location = _location
                    };
                    TrackSpawn(spawned);
                    Context.EntityTracker.WatchCharacter(spawned, character, cleanupOnLeave);

                    if (TaskState != ProducerTaskState.Running)
                    {
                        return;
                    }

                    if (_tracksClear)
                    {
                        character.Died += _characterDiedHandler;
                    }

                    _spawnedCharacters.Add(character);
                    spawnedCount++;

                    if (!string.IsNullOrEmpty(spawn.ProducerId))
                    {
                        OwnerScopedProducerLauncher.Start(
                            Context,
                            Description.Id,
                            spawn.ProducerId,
                            Context.EntityContext?.ProducerScopes?.ForOwner(character),
                            uid);
                    }
                }
            }

            _aliveCount = spawnedCount;
            _totalSpawned = spawnedCount;
            if (!_tracksClear || spawnedCount == 0)
            {
                CompleteSpawnedAndClear();
            }
            else
            {
                Activate(WaveTaskDescription.SpawnedFlowPort);
            }
        }

        // PORTED_RVA: 0x48df38c
        private void CompleteSpawnedAndClear()
        {
            if (_tracksClear)
            {
                Activate(WaveTaskDescription.SpawnedFlowPort);
                Complete(WaveTaskDescription.ClearedFlowPort);
            }
            else
            {
                Complete(WaveTaskDescription.SpawnedFlowPort);
            }
        }

        // PORTED_RVA: 0x48df4e0
        private void OnCharacterDied(CharacterModel character)
        {
            character.Died -= _characterDiedHandler;
            _aliveCount--;
            if (_aliveCount == 0)
            {
                Complete(WaveTaskDescription.ClearedFlowPort);
            }
        }

        // PORTED_RVA: 0x48df594
        protected override bool CanComplete() => false;

        // PORTED_RVA: 0x48df59c
        protected override void OnUpdate()
        {
            if (_aliveCount == 0)
            {
                Complete(WaveTaskDescription.ClearedFlowPort);
            }
        }

        // PORTED_RVA: 0x48df614
        protected override void OnStop()
        {
            ClearRuntimeState();
        }

        // PORTED_RVA: 0x48df744
        protected override void OnComplete()
        {
            ClearRuntimeState();
        }

        // PORTED_RVA: 0x48df748
        protected override void OnReset()
        {
            ClearRuntimeState();
        }

        // PORTED_RVA: 0x48df74c
        internal override bool IsSpawnAlive(SpawnedEntity spawn)
        {
            return SpawnedCharacters.IsAlive(spawn);
        }

        // PORTED_RVA: 0x48df758
        internal override void CleanupSpawn(SpawnedEntity spawn)
        {
            SpawnedCharacters.Remove(spawn);
        }

        // PORTED_RVA: 0x48df764
        internal override void CleanupSpawnOnLeave(SpawnedEntity spawn)
        {
            SpawnedCharacters.RemoveWithCorpse(spawn);
        }

        // PORTED_RVA: 0x48df618
        private void ClearRuntimeState()
        {
            for (int i = 0; i < _spawnedCharacters.Count; i++)
            {
                CharacterModel character = _spawnedCharacters[i];
                if (character != null)
                {
                    character.Died -= _characterDiedHandler;
                }
            }

            _poiBags.Clear();
            _spawnedCharacters.Clear();
            _spawnsCache?.Reset();
            _location = null;
            _aliveCount = 0;
            _totalSpawned = 0;
        }

        // PORTED_RVA: 0x48df770
        public override string GetRuntimeDisplayValue()
        {
            return TaskState == ProducerTaskState.Running
                ? string.Format("Живых: {0}", _aliveCount)
                : null;
        }

        // PORTED_RVA: 0x48df428
        private Vector3 GetSpawnPosition(WaveSpawnEntry spawn, IEntity player)
        {
            switch (spawn.SpawnType)
            {
                case SpawnType.Zone:
                    return GetZonePosition(spawn);
                case SpawnType.Global:
                    return spawn.SpawnPosition;
                case SpawnType.NearPlayer:
                    return GetNearPlayerPosition(spawn, player);
                case SpawnType.Edge:
                    return GetEdgePosition(spawn);
                case SpawnType.Random:
                    return GetRandomPosition();
                case SpawnType.Poi:
                    return GetPoiPosition(spawn);
                default:
                    return Vector3.zero;
            }
        }

        // PORTED_RVA: 0x48df7f4
        private Vector3 GetNearPlayerPosition(WaveSpawnEntry spawn, IEntity player)
        {
            if (player == null)
            {
                return Vector3.zero;
            }

            CharacterModel character = player.Get<CharacterModel>("character");
            if (character == null)
            {
                return Vector3.zero;
            }

            Vector3 origin = character.Position;
            Vector3 candidate = origin;
            for (int i = 0; i < NearPlayerSpawnAttempts; i++)
            {
                Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
                candidate = new Vector3(
                    origin.x + dir.x * spawn.SpawnRadius,
                    origin.y,
                    origin.z + dir.y * spawn.SpawnRadius);
                if (!spawn.SnapToNavMesh)
                {
                    return candidate;
                }

                if (_location.CheckPointOnNavMesh(candidate, -1, null, true))
                {
                    return candidate;
                }
            }

            IEither<Unit, Vector3> nearest = _location.FindNearestPointOnNavMesh(candidate, spawn.SpawnRadius, -1);
            return nearest.IsRight ? nearest.AsRight : candidate;
        }

        // PORTED_RVA: 0x48dfff4
        private Vector3 GetZonePosition(WaveSpawnEntry spawn)
        {
            if (string.IsNullOrEmpty(spawn.SpawnZoneId))
            {
                return Vector3.zero;
            }

            string locationId = ResolveSpawnLocationId(spawn);
            if (string.IsNullOrEmpty(locationId))
            {
                return Vector3.zero;
            }

            IEntityContext entityContext = Context.EntityContext;
            if (entityContext?.References?.Locations != null
                && entityContext.References.Locations.TryGetValue(locationId, out LocationDescription locationDesc)
                && locationDesc.SpawnZones != null
                && locationDesc.SpawnZones.TryGetValue(spawn.SpawnZoneId, out SpawnZoneDescription zone))
            {
                return zone.GetRandomPositionInZone(_zoneRandom);
            }

            return Vector3.zero;
        }

        // PORTED_RVA: 0x48e026c
        private Vector3 GetPoiPosition(WaveSpawnEntry spawn)
        {
            if (string.IsNullOrEmpty(spawn.PoiId) || string.IsNullOrEmpty(spawn.PointGroup))
            {
                return Vector3.zero;
            }

            string bagKey = spawn.PoiId + ":" + spawn.PointGroup;
            if (_poiBags.TryGetValue(bagKey, out ShuffledBag<Vector3> bag))
            {
                return _location.ActiveMajorMinorPointsOfInterests[spawn.PoiId].AdjustPosition(bag.Next());
            }

            if (_location.ActiveMajorMinorPointsOfInterests.TryGetValue(spawn.PoiId, out MajorMinorPointOfInterestModel poi)
                && poi.Description.SpawnPoints.TryGetValue(spawn.PointGroup, out List<Vector3> points)
                && points.Count != 0)
            {
                bag = new ShuffledBag<Vector3>(points);
                _poiBags[bagKey] = bag;
                return _location.ActiveMajorMinorPointsOfInterests[spawn.PoiId].AdjustPosition(bag.Next());
            }

            return Vector3.zero;
        }

        // PORTED_RVA: 0x48e04ec
        private string ResolveSpawnLocationId(WaveSpawnEntry spawn)
        {
            string spawnLocationId = spawn.SpawnLocationId;
            if (string.IsNullOrEmpty(spawnLocationId))
            {
                return _location?.Description?.Id;
            }

            Dictionary<string, string> locations = Context.Get<Dictionary<string, string>>("producer_locations");
            if (locations != null && locations.TryGetValue(spawnLocationId, out string mappedId))
            {
                return mappedId;
            }

            return spawnLocationId;
        }

        // PORTED_RVA: 0x48dfad8
        private Vector3 GetEdgePosition(WaveSpawnEntry spawn)
        {
            IEntityContext entityContext = Context.EntityContext;
            if (entityContext?.References?.Locations == null
                || _location == null
                || !entityContext.References.Locations.TryGetValue(_location.Description.Id, out LocationDescription locationDesc))
            {
                return Vector3.zero;
            }

            bool maxEdge = UnityEngine.Random.Range(0, 2) != 0;
            bool fixedX = UnityEngine.Random.Range(0, 2) != 0;
            float t = UnityEngine.Random.Range(0f, 1f);

            if (fixedX)
            {
                float x = maxEdge
                    ? locationDesc.MaxBorderX - spawn.SpawnBorder
                    : locationDesc.MinBorderX + spawn.SpawnBorder;
                float z = locationDesc.MinBorderZ + locationDesc.ZRange * t;
                return new Vector3(x, 0f, z);
            }

            float xPos = locationDesc.MinBorderX + locationDesc.XRange * t;
            float zPos = maxEdge
                ? locationDesc.MaxBorderZ - spawn.SpawnBorder
                : locationDesc.MinBorderZ + spawn.SpawnBorder;
            return new Vector3(xPos, 0f, zPos);
        }

        // PORTED_RVA: 0x48dfdb4
        private Vector3 GetRandomPosition()
        {
            IEntityContext entityContext = Context.EntityContext;
            if (entityContext?.References?.Locations != null
                && _location == null == false
                && entityContext.References.Locations.TryGetValue(_location.Description.Id, out LocationDescription locationDesc))
            {
                return new Vector3(
                    UnityEngine.Random.Range(locationDesc.MinBorderX, locationDesc.MaxBorderX),
                    0f,
                    UnityEngine.Random.Range(locationDesc.MinBorderZ, locationDesc.MaxBorderZ));
            }

            return Vector3.zero;
        }

        // PORTED_RVA: 0x48e0640
        private static void ResetStatics()
        {
            _instanceCounter = 0;
        }
    }
}
