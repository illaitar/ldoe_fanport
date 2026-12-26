// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CanPlaceStackToPlayerInventoryRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CanPlaceStackToPlayerInventoryRequirement : Requirement
    {
        private readonly string _playerInventory;
        private readonly string _rewardStack;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x4752b80
        public CanPlaceStackToPlayerInventoryRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _playerInventory = descrNode.GetString("player_inventory", "");
            _rewardStack = descrNode.GetString("reward_stack", "");
            _amount = BuildDescription<IAmount>(descrNode.GetValue("amount", 1));
        }

        // PORTED_RVA: 0x4752d68
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = entity.Context.Player.PlayerInventories.Get(_playerInventory);
            int stackAmount = (int)_amount.Generate(entity, arguments);
            IInventoryStack stack = entity.Context.References.GetInventoryStack(_rewardStack, stackAmount);
            return CheckHaveEnoughCells(inventories, stack, stackAmount);
        }

        // PORTED_RVA: 0x4752f68
        private bool CheckHaveEnoughCells(IInventories inventories, IInventoryStack stack, int stackAmount)
        {
            if (inventories == null || stack == null)
            {
                return false;
            }
            int availableSpace = 0;
            for (int i = 0; i < inventories.InventoryParts.Count; i++)
            {
                IInventory part = inventories.InventoryParts[i];
                for (int j = 0; j < part.Cells.Count; j++)
                {
                    IInventoryCell cell = part.Cells[j];
                    if (cell.IsEmpty() && cell.Check(stack))
                    {
                        availableSpace += inventories.GetStackMaxAmountInCell(stack);
                    }
                    else if (!cell.IsEmpty() && cell.Check(stack) && inventories.CheckMerge(cell.Stack, stack))
                    {
                        availableSpace += inventories.GetStackMaxAmountInCell(cell.Stack) - cell.Stack.GetAmount();
                    }
                    if (availableSpace >= stackAmount)
                    {
                        return true;
                    }
                }
                if (availableSpace >= stackAmount)
                {
                    return true;
                }
            }
            return availableSpace >= stackAmount;
        }
    }
}
