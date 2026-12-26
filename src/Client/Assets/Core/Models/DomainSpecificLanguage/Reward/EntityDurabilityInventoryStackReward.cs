// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EntityDurabilityInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EntityDurabilityInventoryStackReward : DurabilityInventoryStackReward
    {
        // PORTED_RVA: 0x46e8a20
        public EntityDurabilityInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46e8a24
        protected override IInventories GetInventories(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}
