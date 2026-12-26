// PORTED_CLASS: Assets.Core.Ecs.Engine.Engine
using System.Collections.Generic;
using Assets.Core.Ecs.System;

namespace Assets.Core.Ecs.Engine
{
    public class Engine : IEngine
    {
        private readonly IDictionary<string, ISystem> _systems = new Dictionary<string, ISystem>();
        private readonly List<ISystem> _systemsUpdate = new List<ISystem>();
        private readonly List<ISystem> _removedSystems = new List<ISystem>();
        private bool _isUpdate;
        private bool _pause;

        // PORTED_RVA: 0x5b6849c
        public void Add(ISystem system)
        {
            _systems.Add(system.Id, system);
            _systemsUpdate.Add(system);
        }

        // PORTED_RVA: 0x5b68648
        public void Remove(string systemId)
        {
            if (_systems.TryGetValue(systemId, out ISystem value))
            {
                Remove(value);
            }
        }

        // PORTED_RVA: 0x5b68914
        public void Pause()
        {
            _pause = true;
        }

        // PORTED_RVA: 0x5b68920
        public void Unpause()
        {
            _pause = false;
        }

        // PORTED_RVA: 0x5b68718
        public void Remove(ISystem system)
        {
            if (system == null)
            {
                return;
            }
            if (!_pause && _isUpdate)
            {
                _removedSystems.Add(system);
                return;
            }
            _systems.Remove(system.Id);
            _systemsUpdate.Remove(system);
        }

        // PORTED_RVA: 0x5b68928
        public void Update(double deltaTime)
        {
            if (_pause)
            {
                return;
            }
            _isUpdate = true;
            for (int i = 0; i < _systemsUpdate.Count; i++)
            {
                _systemsUpdate[i].Update(deltaTime);
            }
            for (int j = 0; j < _removedSystems.Count; j++)
            {
                ISystem system = _removedSystems[j];
                _systems.Remove(system.Id);
                _systemsUpdate.Remove(system);
            }
            _removedSystems.Clear();
            _isUpdate = false;
        }

        // PORTED_RVA: 0x5b68bdc
        public ISystem GetSystem(string id)
        {
            return _systems[id];
        }

        // PORTED_RVA: 0x661eaa0
        public T GetSystem<T>(string id) where T : ISystem
        {
            return (T)_systems[id];
        }

        // PORTED_RVA: 0x661ed08
        public bool TryGetSystem<T>(string id, out T system) where T : ISystem
        {
            if (_systems.TryGetValue(id, out ISystem value) && value is T)
            {
                system = (T)value;
                return true;
            }
            system = default(T);
            return false;
        }

        // PORTED_RVA: 0x5b68c84
        public Engine()
        {
        }
    }
}
