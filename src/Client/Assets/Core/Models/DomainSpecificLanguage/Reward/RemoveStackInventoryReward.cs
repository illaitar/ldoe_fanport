// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveStackInventoryReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveStackInventoryReward : Reward
    {
        protected readonly string _inventory;
        protected IAmount _amount;
        private string _stackId;

        // PORTED_RVA: 0x4714838
        public RemoveStackInventoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _amount = BuildTypedDescription<IAmount>(descrNode.GetNode("amount"));
            _stackId = descrNode.GetString("stack_id", "");
        }

        // PORTED_RVA: 0x4714978
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = GetInventories(entity);
            int amount = (int)_amount.Generate(entity, arguments);
            inventories.RemoveStackAmount(_stackId, amount);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4714b30
        protected virtual IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}
