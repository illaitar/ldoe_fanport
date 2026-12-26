// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EntityWeaponInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EntityWeaponInventoryStackReward : WeaponInventoryStackReward
    {
        // PORTED_RVA: 0x46ea8dc
        public EntityWeaponInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46ea8e4
        protected override IInventories GetInventories(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}
