// PORTED_CLASS: LdoeClient.Models.Battle.ClientClientWorldEntities
#pragma warning disable 0649
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using Models.WorldEntities;

namespace LdoeClient.Models.Battle
{
    public class ClientClientWorldEntities : IWorldEntities, IEnumerable<IEntity>, IEnumerable
    {
        private WorldEntitiesHandler Added;
        private WorldEntitiesHandler Removed;
        private readonly IDictionary<int, IEntity> _entities = new Dictionary<int, IEntity>();
        private readonly IDictionary<IEntity, int> _indexes = new Dictionary<IEntity, int>();

        // PORTED_RVA: 0x8a06db0
        public IEntity this[int index]
        {
            get
            {
                return _entities[index];
            }
        }

        // PORTED_RVA: 0x8a06a04
        public IEnumerator<IEntity> GetEnumerator()
        {
            return _entities.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8a06b1c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8a06b20
        public bool Contains(int index)
        {
            return _entities.ContainsKey(index);
        }

        // PORTED_RVA: 0x8a06bcc
        public void Remove(IEntity entity)
        {
            int index = _indexes[entity];
            _indexes.Remove(entity);
            _entities.Remove(index);
            CallRemoved(entity, index);
        }

        // PORTED_RVA: 0x8a06e58
        public void Add(IEntity entity, int index)
        {
            _entities.Add(index, entity);
            _indexes.Add(entity, index);
            CallAdded(entity, index);
        }

        // PORTED_RVA: 0x8a06fe0
        public void Clear()
        {
            _entities.Clear();
            _indexes.Clear();
        }

        // PORTED_RVA: 0x8a06fc4
        private void CallAdded(IEntity entity, int index)
        {
            if (Added != null)
            {
                Added(entity, index);
            }
        }

        // PORTED_RVA: 0x8a06d94
        private void CallRemoved(IEntity entity, int index)
        {
            if (Removed != null)
            {
                Removed(entity, index);
            }
        }

        // PORTED_RVA: 0x8a070fc
        public ClientClientWorldEntities()
        {
        }
    }
}
