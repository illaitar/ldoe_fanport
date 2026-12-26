// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EntityLimitedInventoryStackCellReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EntityLimitedInventoryStackCellReward : EntityLimitedInventoryStackReward
    {
        private readonly int _part;
        private readonly int _cell;

        // PORTED_RVA: 0x46e9b60
        public EntityLimitedInventoryStackCellReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _part = descrNode.GetInt("part");
            _cell = descrNode.GetInt("cell");
        }

        // PORTED_RVA: 0x46e9c8c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = GetInventories(entity);
            IInventoryCell cell = inventories.InventoryParts[_part].Cells[_cell];
            IInventoryStack stack = GetInventoryStack(entity, arguments);
            int initAmount = stack.GetAmount();
            int restAmount;
            if (cell.IsEmpty())
            {
                cell.Add(stack);
                restAmount = 0;
            }
            else
            {
                inventories.Merge(cell.Stack as LimitedInventoryStack, stack as LimitedInventoryStack);
                restAmount = stack.GetAmount();
            }
            return new LimitedInventoryStackRewardResult(Type, stack.GetDescription().Id, initAmount, restAmount);
        }
    }
}
