// PORTED_CLASS: Models.EntitiesAgent.EntitiesAgent
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using Models.WorldEntities;

namespace Models.EntitiesAgent
{
    public class EntitiesAgent : IEntitiesAgent
    {
        private readonly IWorldEntities _worldEntities;

        public IEnumerable<IEntity> Entities
        {
            // PORTED_RVA: 0x8c1669c
            get => _worldEntities;
        }

        public IEntity this[int index]
        {
            // PORTED_RVA: 0x8c1674c
            get => _worldEntities[index];
        }

        // PORTED_RVA: 0x8c1666c
        public EntitiesAgent(IWorldEntities worldEntities)
        {
            _worldEntities = worldEntities;
        }

        // PORTED_RVA: 0x8c166a4
        public bool Contains(int index)
        {
            return _worldEntities.Contains(index);
        }
    }
}
