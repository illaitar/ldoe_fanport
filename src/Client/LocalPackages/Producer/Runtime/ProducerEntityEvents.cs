// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerEntityEvents
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerEntityEvents
    {
        private abstract class Watch
        {
            protected readonly ProducerEntityEvents Events;
            private readonly string _entityId;

            // PORTED_RVA: 0x5d90450
            public SpawnedEntity Spawn { get; }

            // PORTED_RVA: 0x5d90458
            public LocationObjectModel Model { get; }

            // PORTED_RVA: 0x5d90460
            public LocationModel Location { get; }

            // PORTED_RVA: 0x5d90468
            protected Watch(ProducerEntityEvents events, SpawnedEntity spawn, LocationObjectModel model, string entityId)
            {
                Events = events;
                Spawn = spawn;
                Model = model;
                Location = spawn.Location;
                _entityId = entityId;
            }

            // PORTED_RVA: 0x5d8f1b4
            public ProducerEntityEvent ToEvent(ProducerEntityEventKind kind, int amount)
            {
                return new ProducerEntityEvent(kind, Spawn, Model, _entityId, amount);
            }

            public abstract void Release();
        }

        private sealed class CharacterWatch : Watch
        {
            private readonly CharacterModelHandler _died;
            private readonly CharacterModelHitHandler _hit;
            private readonly bool _transient;
            private readonly bool _wasSerializable;
            private CharacterModel _character;

            // PORTED_RVA: 0x5d8f260
            public CharacterWatch(ProducerEntityEvents events, SpawnedEntity spawn, CharacterModel character, bool transient, bool nonSerializable)
                : base(events, spawn, character, character.AvatarDescription != null ? character.AvatarDescription.Id : null)
            {
                _character = character;
                _transient = transient;
                _wasSerializable = character.IsSerializable;
                _died = OnDied;
                _hit = OnBeforeHit;
                character.Died += _died;
                character.OnBeforeHit += _hit;
                if (_transient || nonSerializable)
                {
                    character.SetSerializable(false);
                }
            }

            // PORTED_RVA: 0x5d904f4
            public override void Release()
            {
                if (_character == null)
                {
                    return;
                }

                _character.Died -= _died;
                _character.OnBeforeHit -= _hit;
                if (_transient && _character.IsDead)
                {
                    _character.SetSerializable(_wasSerializable);
                }

                _character = null;
            }

            // PORTED_RVA: 0x5d905f4
            private void OnBeforeHit(CharacterModel character, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
            {
                if (damage <= 0)
                {
                    return;
                }

                Events.Raise(this, ProducerEntityEventKind.Damaged, damage);
            }

            // PORTED_RVA: 0x5d90620
            private void OnDied(CharacterModel character)
            {
                Spawn.Killed = true;
                Release();
                if (Events.Drop(this))
                {
                    Events.Raise(this, ProducerEntityEventKind.Killed, 0);
                }
            }
        }

        private sealed class ObjectWatch : Watch
        {
            private readonly Action<int, int> _changed;
            private DataItem<int> _health;

            // PORTED_RVA: 0x5d8f7c8
            public ObjectWatch(ProducerEntityEvents events, SpawnedEntity spawn, LocationObjectModel model, DataItem<int> health)
                : base(events, spawn, model, model.Id)
            {
                _health = health;
                if (health == null)
                {
                    return;
                }

                _changed = OnHealthChanged;
                health.OnChange += _changed;
            }

            // PORTED_RVA: 0x5d90680
            public override void Release()
            {
                if (_health == null)
                {
                    return;
                }

                _health.OnChange -= _changed;
                _health = null;
            }

            // PORTED_RVA: 0x5d906f0
            private void OnHealthChanged(int oldValue, int newValue)
            {
                int delta = oldValue - newValue;
                if (delta <= 0)
                {
                    return;
                }

                Events.Raise(this, ProducerEntityEventKind.Damaged, delta);
                if (oldValue > 0 && newValue <= 0 && _health != null)
                {
                    Events.Raise(this, ProducerEntityEventKind.Destroyed, 0);
                }
            }
        }

        private sealed class LocationRemovals
        {
            private readonly LocationModel _location;
            private readonly IndexedCollection<CharacterModel, CharactersContext>.IndexedCollectionHandler _characterRemoved;
            private readonly IndexedCollection<LocationObjectModel, EntityContext>.IndexedCollectionHandler _objectRemoved;
            public int Watches;

            // PORTED_RVA: 0x5d901f0
            public LocationRemovals(ProducerEntityEvents events, LocationModel location)
            {
                _location = location;
                _characterRemoved = (_, character) => events.OnRemoved(character);
                _objectRemoved = (_, model) => events.OnRemoved(model);
                location.Characters.Removed += _characterRemoved;
                location.LocationObjects.Removed += _objectRemoved;
            }

            // PORTED_RVA: 0x5d8fdac
            public void Release()
            {
                _location.Characters.Removed -= _characterRemoved;
                _location.LocationObjects.Removed -= _objectRemoved;
            }
        }

        // PORTED_RVA: 0x5d90394
        private static readonly IProducerEntityEventListener[] NoListeners = Array.Empty<IProducerEntityEventListener>();

        private readonly IProducerEntityEventListener[][] _listeners;
        private readonly Dictionary<SpawnedEntity, Watch> _bySpawn = new Dictionary<SpawnedEntity, Watch>();
        private readonly Dictionary<LocationObjectModel, Watch> _byModel = new Dictionary<LocationObjectModel, Watch>();
        private readonly Dictionary<LocationModel, LocationRemovals> _locations = new Dictionary<LocationModel, LocationRemovals>();

        // PORTED_RVA: 0x5d8ec10
        internal int ListenerCount
        {
            get
            {
                int total = 0;
                for (int i = 0; i < _listeners.Length; i++)
                {
                    total += _listeners[i].Length;
                }

                return total;
            }
        }

        // PORTED_RVA: 0x5d8e994
        public ProducerEntityEvents()
        {
            _listeners = new IProducerEntityEventListener[Enum.GetValues(typeof(ProducerEntityEventKind)).Length][];
            for (int i = 0; i < _listeners.Length; i++)
            {
                _listeners[i] = NoListeners;
            }
        }

        // PORTED_RVA: 0x5d8ec74
        public void Subscribe(ProducerEntityEventKind kind, IProducerEntityEventListener listener)
        {
            if (listener == null)
            {
                return;
            }

            IProducerEntityEventListener[] current = _listeners[(int)kind];
            if (Array.IndexOf(current, listener) >= 0)
            {
                return;
            }

            IProducerEntityEventListener[] next = new IProducerEntityEventListener[current.Length + 1];
            Array.Copy(current, next, current.Length);
            next[current.Length] = listener;
            _listeners[(int)kind] = next;
        }

        // PORTED_RVA: 0x5d8edd8
        public void Unsubscribe(ProducerEntityEventKind kind, IProducerEntityEventListener listener)
        {
            IProducerEntityEventListener[] current = _listeners[(int)kind];
            int index = Array.IndexOf(current, listener);
            if (index < 0)
            {
                return;
            }

            if (current.Length == 1)
            {
                _listeners[(int)kind] = NoListeners;
                return;
            }

            IProducerEntityEventListener[] next = new IProducerEntityEventListener[current.Length - 1];
            Array.Copy(current, 0, next, 0, index);
            Array.Copy(current, index + 1, next, index, current.Length - index - 1);
            _listeners[(int)kind] = next;
        }

        // PORTED_RVA: 0x5d8ef78
        public void CollectWatched(List<ProducerEntityEvent> result)
        {
            foreach (Watch watch in _bySpawn.Values)
            {
                result.Add(watch.ToEvent(ProducerEntityEventKind.Spawned, 0));
            }
        }

        // PORTED_RVA: 0x5d8f1d4
        internal void WatchCharacter(SpawnedEntity spawn, CharacterModel character, bool transient, bool nonSerializable = false)
        {
            Register(new CharacterWatch(this, spawn, character, transient, nonSerializable));
        }

        // PORTED_RVA: 0x5d8f538
        internal void WatchObject(SpawnedEntity spawn, LocationObjectModel model)
        {
            DataItem<int> health = FindHealth(spawn.Location, model);
            Register(new ObjectWatch(this, spawn, model, health));
        }

        // PORTED_RVA: 0x5d8f8d0
        internal bool IsWatching(LocationObjectModel model)
        {
            return model != null && _byModel.ContainsKey(model);
        }

        // PORTED_RVA: 0x5d8f93c
        internal void Release(SpawnedEntity spawn)
        {
            if (spawn != null && _bySpawn.TryGetValue(spawn, out Watch watch))
            {
                Drop(watch);
            }
        }

        // PORTED_RVA: 0x5d8fab4
        internal void Clear()
        {
            foreach (Watch watch in _bySpawn.Values)
            {
                watch.Release();
            }

            foreach (LocationRemovals removals in _locations.Values)
            {
                removals.Release();
            }

            _bySpawn.Clear();
            _byModel.Clear();
            _locations.Clear();
        }

        // PORTED_RVA: 0x5d8f434
        private void Register(Watch watch)
        {
            Release(watch.Spawn);
            if (_byModel.TryGetValue(watch.Model, out Watch existing))
            {
                Drop(existing);
            }

            _bySpawn[watch.Spawn] = watch;
            _byModel[watch.Model] = watch;
            Retain(watch.Location);
            Raise(watch, ProducerEntityEventKind.Spawned, 0);
        }

        // PORTED_RVA: 0x5d8f9bc
        private bool Drop(Watch watch)
        {
            if (!_bySpawn.TryGetValue(watch.Spawn, out Watch current) || current != watch)
            {
                return false;
            }

            _bySpawn.Remove(watch.Spawn);
            _byModel.Remove(watch.Model);
            watch.Release();
            Free(watch.Location);
            return true;
        }

        // PORTED_RVA: 0x5d8ff2c
        private void Raise(Watch watch, ProducerEntityEventKind kind, int amount)
        {
            IProducerEntityEventListener[] listeners = _listeners[(int)kind];
            if (listeners.Length == 0)
            {
                return;
            }

            ProducerEntityEvent evt = watch.ToEvent(kind, amount);
            for (int i = 0; i < listeners.Length; i++)
            {
                listeners[i].OnEntityEvent(evt);
            }
        }

        // PORTED_RVA: 0x5d90158
        private void OnRemoved(LocationObjectModel model)
        {
            if (model != null && _byModel.TryGetValue(model, out Watch watch) && Drop(watch))
            {
                Raise(watch, ProducerEntityEventKind.Despawned, 0);
            }
        }

        // PORTED_RVA: 0x5d8fe38
        private void Retain(LocationModel location)
        {
            if (location == null || location.Characters == null || location.LocationObjects == null)
            {
                return;
            }

            if (!_locations.TryGetValue(location, out LocationRemovals removals))
            {
                removals = new LocationRemovals(this, location);
                _locations[location] = removals;
            }

            removals.Watches++;
        }

        // PORTED_RVA: 0x5d9009c
        private void Free(LocationModel location)
        {
            if (location == null || !_locations.TryGetValue(location, out LocationRemovals removals))
            {
                return;
            }

            removals.Watches--;
            if (removals.Watches <= 0)
            {
                removals.Release();
                _locations.Remove(location);
            }
        }

        // PORTED_RVA: 0x5d8f5f4
        private static DataItem<int> FindHealth(LocationModel location, LocationObjectModel model)
        {
            if (model?.Description == null || location == null)
            {
                return null;
            }

            var components = model.Description.Components;
            if (components == null)
            {
                return null;
            }

            foreach (IObjectComponentDescription component in components.Values)
            {
                if (component is ObjectHealthComponentDescription health)
                {
                    return health.GetLocationResource(location, model);
                }
            }

            return null;
        }
    }
}
