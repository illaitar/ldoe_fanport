// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearInventoryReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearInventoryReward : Reward
    {
        protected readonly string _inventory;

        // PORTED_RVA: 0x46da3f4
        public ClearInventoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x46da484
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            GetInventories(entity).ClearCells();
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46da588
        protected virtual IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}
