// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerInventoryLimitedStackAddAmountReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerInventoryLimitedStackAddAmountReward : Reward
    {
        private readonly IAmount _amount;
        private readonly string _inventory;
        private readonly int _part;
        private readonly int _cell;

        // PORTED_RVA: 0x5c9e43c
        public PlayerInventoryLimitedStackAddAmountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
            _inventory = descrNode.GetString("inventory", "");
            _part = descrNode.GetInt("part", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x5c9e624
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            IInventories inventories = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory);
            LimitedInventoryStack stack = (LimitedInventoryStack)inventories.InventoryParts[_part].Cells[_cell].Stack;
            double amount = _amount.Generate(entity, arguments);
            int maxAmount = inventories.GetStackMaxAmountInCell(stack);
            stack.ChangeAmount(Math.Min((int)amount, maxAmount - stack.GetAmount()));
            if (stack.GetAmount() <= 0)
            {
                inventories.RemoveStack(stack);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
