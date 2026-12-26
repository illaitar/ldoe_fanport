// PORTED_CLASS: LocalPackages.Producer.Tasks.FindTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class FindTask : ProducerTask<FindTaskDescription>
    {
        private readonly Dictionary<string, SpawnedEntity> _watched = new Dictionary<string, SpawnedEntity>();
        private string _targetId;
        private string _trackingKey;

        // PORTED_RVA: 0x4795440
        private bool FindsLocationObjects => Description.Target == FindTarget.LocationObject;

        // PORTED_RVA: 0x479538c
        public FindTask(FindTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x47954a0
        protected override void OnStart()
        {
            _targetId = (FindsLocationObjects ? Description.LocationObjectId : Description.AvatarId).Read(Values);
            if (string.IsNullOrEmpty(_targetId) || string.IsNullOrEmpty(Description.TrackingKey))
            {
                Fail();
                return;
            }

            if (Context.Location != null)
            {
                _trackingKey = Description.TrackingKey;
                if (!TrackFound())
                {
                    return;
                }
            }

            Complete();
        }

        // PORTED_RVA: 0x4795754
        protected override void OnUpdate()
        {
            if (TrackFound())
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x479577c
        protected override bool CanComplete()
        {
            return false;
        }

        // PORTED_RVA: 0x4795670
        private bool TrackFound()
        {
            LocationModel location = Context.Location;
            if (location == null)
            {
                return false;
            }

            return FindsLocationObjects ? TrackLocationObjects(location) : TrackAvatars(location);
        }

        // PORTED_RVA: 0x4795784
        private bool TrackAvatars(LocationModel location)
        {
            if (!location.Characters.CharactersByIDs.TryGetValue(_targetId, out HashSet<CharacterModel> characters))
            {
                return false;
            }

            bool found = false;
            foreach (CharacterModel character in characters)
            {
                if (character == null || character.IsDead || character.IsDisposed)
                {
                    continue;
                }

                string index = location.Characters.GetIndex(character);
                Context.EntityTracker.Track(_trackingKey, index);
                found = true;

                if (!_watched.ContainsKey(index))
                {
                    SpawnedEntity spawn = CreateSpawn(index, location);
                    if (Context.EntityTracker.WatchForeignCharacter(spawn, character))
                    {
                        _watched[index] = spawn;
                    }
                }
            }

            return found;
        }

        // PORTED_RVA: 0x4795b50
        private bool TrackLocationObjects(LocationModel location)
        {
            if (location.LocationObjects == null)
            {
                return false;
            }

            bool found = false;
            foreach (LocationObjectModel obj in ProducerLocationQueries.ObjectsWithId(location, _targetId))
            {
                if (!location.LocationObjects.TryGetIndex(obj, out string index))
                {
                    continue;
                }

                Context.EntityTracker.Track(_trackingKey, index);
                found = true;

                if (!_watched.ContainsKey(index))
                {
                    SpawnedEntity spawn = CreateSpawn(index, location);
                    if (Context.EntityTracker.WatchForeignObject(spawn, obj))
                    {
                        _watched[index] = spawn;
                    }
                }
            }

            return found;
        }

        // PORTED_RVA: 0x4795f38
        private SpawnedEntity CreateSpawn(string index, LocationModel location)
        {
            return new SpawnedEntity
            {
                NodeId = Description.Id,
                Uid = index,
                LocationId = location.Description?.Id,
                Location = location
            };
        }

        // PORTED_RVA: 0x47961c0
        protected override void OnStop()
        {
            ClearTracked();
        }

        // PORTED_RVA: 0x4796470
        protected override void OnReset()
        {
            ClearTracked();
            _targetId = null;
        }

        // PORTED_RVA: 0x47961c4
        private void ClearTracked()
        {
            foreach (SpawnedEntity spawn in _watched.Values)
            {
                Context.EntityTracker?.Unwatch(spawn);
            }

            _watched.Clear();
            if (!string.IsNullOrEmpty(_trackingKey))
            {
                Context.EntityTracker?.Clear(_trackingKey);
                _trackingKey = null;
            }
        }

        // PORTED_RVA: 0x4796490
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            string prefix = FindsLocationObjects ? "Ищет объект локации '" : "Ищет аватара '";
            return prefix + _targetId + "'";
        }
    }
}
