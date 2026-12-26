// PORTED_CLASS: Models.Rewards.EntityContext
using System;
using Framework.Legacy.Ecs.Entity;

namespace Models.Rewards
{
    public struct EntityContext : IEntityContext
    {
        // PORTED_RVA: 0x8aee89c
        public IEntity Entity { get; }

        // PORTED_RVA: 0x8aee8a4
        public Random Random { get; }

        // PORTED_RVA: 0x8aee8ac
        public EntityContext(IEntity entity, Random random)
        {
            Entity = entity;
            Random = random;
        }

        // PORTED_RVA: 0x8aee8dc
        public EntityContext(IEntity entity)
        {
            Entity = entity;
            Random = new Random();
        }
    }
}
