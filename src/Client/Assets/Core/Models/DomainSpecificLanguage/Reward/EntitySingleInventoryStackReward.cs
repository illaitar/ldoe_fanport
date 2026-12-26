// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EntitySingleInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EntitySingleInventoryStackReward : SingleInventoryStackReward
    {
        // PORTED_RVA: 0x46ea55c
        public EntitySingleInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46ea81c
        protected override IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}
