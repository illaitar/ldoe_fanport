// PORTED_CLASS: Assets.Core.Ecs.System.SystemContainer`1
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Identified;

namespace Assets.Core.Ecs.System
{
    public class SystemContainer<T> : ISystem, IIdentified
    {
        private readonly Dictionary<string, System<T>> _systems;
        private readonly Dictionary<string, System<T>> _systemsToAdd;
        private readonly HashSet<string> _systemsToRemove;

        // PORTED_RVA: 0x7b9b0cc
        public string Id { get; }

        // PORTED_RVA: 0x7b9b0d4
        public int Count => _systems.Count;

        // PORTED_RVA: 0x7b9b0f4
        public IEnumerable<T> Items => GetItems();

        // PORTED_RVA: 0x7b9b104
        public SystemContainer(string id, IEnumerable<System<T>> systems)
        {
            Id = id;
            _systems = systems.ToDictionary((System<T> system) => system.Id, (System<T> system) => system);
            _systemsToAdd = new Dictionary<string, System<T>>();
            _systemsToRemove = new HashSet<string>();
        }

        // PORTED_RVA: 0x7b9b480
        public bool TryGetSystem(string systemId, out System<T> system)
        {
            return _systems.TryGetValue(systemId, out system);
        }

        // PORTED_RVA: 0x7b9b4a0
        public bool ContainsSystem(string systemId)
        {
            return _systems.ContainsKey(systemId);
        }

        // PORTED_RVA: 0x7b9b4c0
        public void AddSystem(System<T> system)
        {
            _systemsToAdd[system.Id] = system;
            _systemsToRemove.Remove(system.Id);
        }

        // PORTED_RVA: 0x7b9b548
        public void RemoveSystem(string id)
        {
            _systemsToRemove.Add(id);
        }

        // PORTED_RVA: 0x7b9b5a0
        public void Pause(bool pause)
        {
            foreach (System<T> value in _systems.Values)
            {
                value.Pause(pause);
            }
        }

        // PORTED_RVA: 0x7b9b6b4
        public void Update(double deltaTime)
        {
            foreach (System<T> value in _systems.Values)
            {
                value.Update(deltaTime);
            }
            foreach (System<T> value2 in _systemsToAdd.Values)
            {
                _systems.Add(value2.Id, value2);
            }
            _systemsToAdd.Clear();
            foreach (string item in _systemsToRemove)
            {
                _systems.Remove(item);
            }
            _systemsToRemove.Clear();
        }

        // PORTED_RVA: 0x7b9ba74
        public void Add(T item)
        {
            foreach (System<T> value in _systems.Values)
            {
                value.Add(item);
            }
        }

        // PORTED_RVA: 0x7b9bb9c
        public void Remove(T item)
        {
            foreach (System<T> value in _systems.Values)
            {
                value.Remove(item);
            }
        }

        // PORTED_RVA: 0x7b9bcc4
        private IEnumerable<T> GetItems()
        {
            foreach (System<T> value in _systems.Values)
            {
                foreach (T item in value.Items)
                {
                    yield return item;
                }
            }
        }

        // PORTED_RVA: 0x7b9bd40
        public void Clear()
        {
            foreach (System<T> value in _systems.Values)
            {
                value.Clear();
            }
            _systems.Clear();
        }
    }
}
