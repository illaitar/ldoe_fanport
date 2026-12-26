// PORTED_CLASS: LocalPackages.Producer.Tasks.SpawnAvatarTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using Extensions;
using LocalPackages.Producer.Common.Blackboard;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class SpawnAvatarTask : ProducerTask<SpawnAvatarTaskDescription>
    {
        private static int _instanceCounter;
        private static readonly Func<object, IList<IReward>> BuildRewards = raw =>
        {
            List<IReward> list = new List<IReward>();
            if (!(raw is IEnumerable enumerable) || raw is string)
            {
                return list;
            }

            foreach (object item in enumerable)
            {
                if (!(item is IDictionary<string, object> dict))
                {
                    continue;
                }

                string type = dict.GetString("type", string.Empty);
                if (string.IsNullOrWhiteSpace(type))
                {
                    continue;
                }

                IReward reward = FactoryManager.Factory.Build<IReward>(type, new object[] { dict });
                if (reward != null)
                {
                    list.Add(reward);
                }
            }

            return list;
        };

        private readonly System.Random _zoneRandom;
        private BoundDataInstanceCache<IList<IReward>> _rewardsCache;
        private readonly List<CharacterModel> _spawnedCharacters;
        private readonly CharacterModelHandler _characterDiedHandler;
        private string _generatedTrackingKey;
        private string _trackingKey;
        private LocationModel _location;
        private int _aliveCount;
        private int _deadCount;
        private int _requiredDeathCount;
        private string _avatarId;

        // PORTED_RVA: 0x48da9d0
        public override bool NeedsTick => Description.WaitForDeath;

        // PORTED_RVA: 0x48d91c0
        public SpawnAvatarTask(SpawnAvatarTaskDescription description, IProducerContext context)
            : base(description, context)
        {
            _spawnedCharacters = new List<CharacterModel>();
            int instanceId = Interlocked.Increment(ref _instanceCounter);
            int? idHash = description != null && description.Id != null
                ? new int?(description.Id.GetHashCode())
                : null;
            bool deterministic = description != null && description.DeterministicSeed;
            _zoneRandom = new System.Random(PerInstanceSeed.Compute(
                idHash.GetValueOrDefault(),
                instanceId,
                deterministic,
                PerInstanceSeed.LaunchEntropy));
            _characterDiedHandler = OnCharacterDied;
        }

        // PORTED_RVA: 0x48d9400
        protected override void OnStart()
        {
            _location = Context.Location;
            _aliveCount = int.MaxValue;
            _deadCount = 0;
            _requiredDeathCount = Description.RequiredDeathCount.Read(Values);
            _avatarId = Values.Read("avatar_id", Description.AvatarId);
            if (_location == null)
            {
                _aliveCount = 0;
                return;
            }

            _trackingKey = string.IsNullOrEmpty(Description.TrackingKey)
                ? GeneratedTrackingKey()
                : Description.TrackingKey;

            int count = Description.Count.Read(Values);
            IEntity player = Context.Entity ?? _location.Context.Player;
            ProducerBlackboardLinks links = Description.LinkProducerBlackboard ? Context.BlackboardLinks : null;
            IList<IReward> rewards = GetBoundDataInstance("rewards", Description.RewardsRaw, ref _rewardsCache, BuildRewards, Description.Rewards);

            int spawned = 0;
            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    Vector3 spawnPos = GetSpawnPosition(player);
                    float rotation = Description.RandomRotation
                        ? UnityEngine.Random.Range(0f, 360f)
                        : Description.Rotation;

                    if (Description.SpawnType == SpawnType.Poi)
                    {
                        spawnPos = _location.AdjustPositionRelativeToPointOfInterest(spawnPos, Description.PoiId, true);
                        if (!Description.RandomRotation)
                        {
                            rotation = _location.AdjustRotationRelativeToPointOfInterest(rotation, Description.PoiId);
                        }
                    }

                    CharacterModel character;
                    if (!Description.SpawnAsDog)
                    {
                        character = _location.Characters.AddAvatar(_avatarId, spawnPos, _location, player, rotation, string.Empty);
                        character.InitPosition();
                        character.SpawnPosition = spawnPos;
                        if (links != null)
                        {
                            links.Attach(character.Blackboard);
                        }

                        if (!string.IsNullOrEmpty(Description.Behaviour))
                        {
                            character.SetBehaviour(Description.Behaviour);
                        }
                    }
                    else
                    {
                        character = _location.Context.Player.DogsModel.SpawnDog(
                            _location,
                            null,
                            _avatarId,
                            0,
                            spawnPos,
                            rotation,
                            Description.Behaviour,
                            links);
                    }

                    if (!string.IsNullOrEmpty(Description.LocationObjectId))
                    {
                        character.SetLocationObjectId(Description.LocationObjectId);
                    }

                    if (Description.BlackboardInjections != null)
                    {
                        foreach (BlackboardInjectionEntry entry in Description.BlackboardInjections)
                        {
                            entry.ApplyTo(character, Context);
                        }
                    }

                    AvatarTuneTask.ApplyStates(character, Description.States);
                    AvatarTuneTask.ApplyStats(character, Description.Stats);

                    if (rewards != null)
                    {
                        foreach (IReward reward in rewards)
                        {
                            reward.Award(character, Context.Arguments);
                        }
                    }

                    string uid = _location.Characters.GetIndex(character);
                    Context.EntityTracker.Track(_trackingKey, uid);

                    SpawnedEntity spawn = new SpawnedEntity
                    {
                        NodeId = Description.Id,
                        Group = Description.Group,
                        CleanupOnEnd = Description.CleanupOnEnd,
                        CleanupOnLeave = Description.CleanupOnLeave,
                        LocationId = _location.Description?.Id,
                        Uid = uid,
                        Location = _location
                    };
                    TrackSpawn(spawn);
                    Context.EntityTracker.WatchCharacter(spawn, character, Description.CleanupOnEnd || Description.CleanupOnLeave);

                    if (TaskState != ProducerTaskState.Running)
                    {
                        return;
                    }

                    if (Description.WaitForDeath)
                    {
                        character.Died += _characterDiedHandler;
                    }

                    _spawnedCharacters.Add(character);

                    if (!string.IsNullOrEmpty(Description.ProducerId))
                    {
                        OwnerScopedProducerLauncher.Start(
                            Context,
                            Description.Id,
                            Description.ProducerId,
                            Context.EntityContext?.ProducerScopes?.ForOwner(character),
                            uid);
                    }

                    spawned = i + 1;
                }
            }

            _ = LogsTrace;
            _aliveCount = Description.WaitForDeath ? spawned : 0;
        }

        // PORTED_RVA: 0x48da510
        private string GeneratedTrackingKey()
        {
            if (_generatedTrackingKey == null)
            {
                _generatedTrackingKey = string.Format("spawn_avatar_{0}_{1}", Description.Id, GetHashCode());
            }

            return _generatedTrackingKey;
        }

        // PORTED_RVA: 0x48da880
        private void OnCharacterDied(CharacterModel character)
        {
            character.Died -= _characterDiedHandler;
            _deadCount++;
            _aliveCount--;
            if (_requiredDeathCount > 0 && _deadCount >= _requiredDeathCount)
            {
                ClearRuntimeState();
                Complete();
            }
        }

        // PORTED_RVA: 0x48daa28
        protected override bool CanComplete()
        {
            return _requiredDeathCount > 0
                ? _deadCount >= _requiredDeathCount
                : _aliveCount == 0;
        }

        // PORTED_RVA: 0x48daa54
        protected override void OnStop()
        {
            ClearRuntimeState();
        }

        // PORTED_RVA: 0x48daa58
        protected override void OnComplete()
        {
            ReleaseSpawnedCharacters();
        }

        // PORTED_RVA: 0x48dab40
        protected override void OnReset()
        {
            ClearRuntimeState();
        }

        // PORTED_RVA: 0x48dab44
        internal override bool IsSpawnAlive(SpawnedEntity spawn)
        {
            return SpawnedCharacters.IsAlive(spawn);
        }

        // PORTED_RVA: 0x48dab50
        internal override void CleanupSpawn(SpawnedEntity spawn)
        {
            SpawnedCharacters.Remove(spawn);
        }

        // PORTED_RVA: 0x48dab5c
        internal override void CleanupSpawnOnLeave(SpawnedEntity spawn)
        {
            SpawnedCharacters.RemoveWithCorpse(spawn);
        }

        // PORTED_RVA: 0x48da8f0
        private void ClearRuntimeState()
        {
            ReleaseSpawnedCharacters();
            if (!string.IsNullOrEmpty(_trackingKey))
            {
                Context.EntityTracker.Clear(_trackingKey);
            }

            _trackingKey = null;
        }

        // PORTED_RVA: 0x48daa5c
        private void ReleaseSpawnedCharacters()
        {
            for (int i = 0; i < _spawnedCharacters.Count; i++)
            {
                CharacterModel character = _spawnedCharacters[i];
                if (character != null)
                {
                    character.Died -= _characterDiedHandler;
                }
            }

            _spawnedCharacters.Clear();
            _location = null;
            _aliveCount = 0;
            _deadCount = 0;
            _requiredDeathCount = 0;
            _avatarId = null;
        }

        // PORTED_RVA: 0x48dab68
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            if (_requiredDeathCount > 0)
            {
                return string.Format("Мёртвых: {0}/{1}", _deadCount, _requiredDeathCount);
            }

            return string.Format("Живых: {0}", _aliveCount);
        }

        // PORTED_RVA: 0x48da5ec
        private Vector3 GetSpawnPosition(IEntity player)
        {
            switch (Description.SpawnType)
            {
                case SpawnType.Zone:
                    return GetZonePosition();
                case SpawnType.Global:
                case SpawnType.Poi:
                    return Values.Read("spawn_position", Description.SpawnPosition);
                case SpawnType.NearPlayer:
                    if (player != null)
                    {
                        CharacterModel character = player.Get<CharacterModel>("character");
                        if (character != null)
                        {
                            Vector3 position = character.Position;
                            Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
                            float radius = Description.SpawnRadius;
                            return new Vector3(
                                position.x + dir.x * radius,
                                position.y + 0f,
                                position.z + dir.y * radius);
                        }
                    }
                    break;
                case SpawnType.Edge:
                    return GetEdgePosition();
                case SpawnType.Random:
                    return GetRandomPosition();
            }

            return Vector3.zero;
        }

        // PORTED_RVA: 0x48db1f8
        private Vector3 GetZonePosition()
        {
            if (string.IsNullOrEmpty(Description.SpawnZoneId))
            {
                return Vector3.zero;
            }

            string locationId = ResolveSpawnLocationId();
            if (string.IsNullOrEmpty(locationId))
            {
                return Vector3.zero;
            }

            IEntityContext entityContext = Context.EntityContext;
            if (entityContext?.References?.Locations != null
                && entityContext.References.Locations.TryGetValue(locationId, out LocationDescription locationDesc)
                && locationDesc.SpawnZones != null
                && locationDesc.SpawnZones.TryGetValue(Description.SpawnZoneId, out SpawnZoneDescription zone))
            {
                return zone.GetRandomPositionInZone(_zoneRandom);
            }

            return Vector3.zero;
        }

        // PORTED_RVA: 0x48db49c
        private string ResolveSpawnLocationId()
        {
            string spawnLocationId = Description.SpawnLocationId;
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

        // PORTED_RVA: 0x48dac64
        private Vector3 GetEdgePosition()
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
                    ? locationDesc.MaxBorderX - Description.SpawnBorder
                    : locationDesc.MinBorderX + Description.SpawnBorder;
                float z = locationDesc.MinBorderZ + locationDesc.ZRange * t;
                return new Vector3(x, 0f, z);
            }

            float xPos = locationDesc.MinBorderX + locationDesc.XRange * t;
            float zPos = maxEdge
                ? locationDesc.MaxBorderZ - Description.SpawnBorder
                : locationDesc.MinBorderZ + Description.SpawnBorder;
            return new Vector3(xPos, 0f, zPos);
        }

        // PORTED_RVA: 0x48dafb8
        private Vector3 GetRandomPosition()
        {
            IEntityContext entityContext = Context.EntityContext;
            if (entityContext?.References?.Locations != null
                && _location != null
                && entityContext.References.Locations.TryGetValue(_location.Description.Id, out LocationDescription locationDesc))
            {
                return new Vector3(
                    UnityEngine.Random.Range(locationDesc.MinBorderX, locationDesc.MaxBorderX),
                    0f,
                    UnityEngine.Random.Range(locationDesc.MinBorderZ, locationDesc.MaxBorderZ));
            }

            return Vector3.zero;
        }

        // PORTED_RVA: 0x48db60c
        private static void ResetStatics()
        {
            _instanceCounter = 0;
        }
    }
}
