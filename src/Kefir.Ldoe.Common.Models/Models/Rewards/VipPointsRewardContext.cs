// PORTED_CLASS: Models.Rewards.VipPointsRewardContext
using System;
using Framework.Legacy.Ecs.Entity;

namespace Models.Rewards
{
    public readonly struct VipPointsRewardContext : IEntityContext
    {
        // PORTED_RVA: 0x8af26b4
        public IEntity Entity { get; }
        // PORTED_RVA: 0x8af26bc
        public Random Random { get; }
        // PORTED_RVA: 0x8af26c4
        public int VipPoints { get; }
        // PORTED_RVA: 0x8af26cc
        public string ShopActionId { get; }
    }
}
