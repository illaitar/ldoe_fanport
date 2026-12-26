// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EntityLimitedInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EntityLimitedInventoryStackReward : LimitedInventoryStackReward
    {
        private readonly string _inventory;

        // PORTED_RVA: 0x46e9bfc
        public EntityLimitedInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x46ea1d4
        protected override IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}
