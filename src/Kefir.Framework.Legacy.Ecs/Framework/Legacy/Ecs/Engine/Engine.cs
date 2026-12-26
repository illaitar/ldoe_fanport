// PORTED_CLASS: Framework.Legacy.Ecs.Engine.Engine
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.System;
using Framework.Legacy.Ecs.Systems;

namespace Framework.Legacy.Ecs.Engine
{
    public class Engine : IEngine, ISystems
    {
        private readonly IDictionary<string, ISystem> _dictionary;
        private readonly LinkedList<IUpdateSystem> _collection;
        private readonly IDictionary<string, LinkedListNode<IUpdateSystem>> _collectionCache;
        private readonly ICollection<Action> _commands;

        // PORTED_RVA: 0x88f866c
        public Engine()
        {
            _dictionary = new Dictionary<string, ISystem>();
            _collection = new LinkedList<IUpdateSystem>();
            _collectionCache = new Dictionary<string, LinkedListNode<IUpdateSystem>>();
            _commands = new List<Action>();
        }

        // PORTED_RVA: 0x88f7744
        public void Add(ISystem system)
        {
            _dictionary.Add(system.Id, system);
        }

        // PORTED_RVA: 0x88f7868
        public void Remove(ISystem system)
        {
            _dictionary.Remove(system.Id);
        }

        // PORTED_RVA: 0x88f7988
        // PORTED_RVA: 0x88f7bd4
        // PORTED_RVA: 0x88f87f0
        public void Add(IUpdateSystem system)
        {
            _dictionary.Add(system.Id, system);
            _commands.Add(() => AddCommand(system));
        }

        // PORTED_RVA: 0x88f7bdc
        // PORTED_RVA: 0x88f7e20
        // PORTED_RVA: 0x88f880c
        public void Remove(IUpdateSystem system)
        {
            _dictionary.Remove(system.Id);
            _commands.Add(() => RemoveCommand(system));
        }

        // PORTED_RVA: 0x88f7e28
        private void AddCommand(IUpdateSystem system)
        {
            LinkedListNode<IUpdateSystem> node = _collection.AddLast(system);
            _collectionCache.Add(system.Id, node);
        }

        // PORTED_RVA: 0x88f7f78
        private void RemoveCommand(IUpdateSystem system)
        {
            string id = system.Id;
            LinkedListNode<IUpdateSystem> node = _collectionCache[id];
            _collectionCache.Remove(id);
            _collection.Remove(node);
        }

        // PORTED_RVA: 0x88f8130
        public void Update(ITick tick)
        {
            foreach (Action command in _commands)
            {
                command();
            }

            _commands.Clear();

            foreach (IUpdateSystem system in _collection)
            {
                system.Update(tick);
            }
        }

        // PORTED_RVA: 0x88f85c4
        public ISystem Get(string key)
        {
            return _dictionary[key];
        }
    }
}
