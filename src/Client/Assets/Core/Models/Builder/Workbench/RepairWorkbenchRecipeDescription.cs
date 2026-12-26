// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.RepairWorkbenchRecipeDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class RepairWorkbenchRecipeDescription : WorkbenchRecipeDescription
    {
        private readonly IAmount _repairDurabilityAmount;

        // PORTED_RVA: 0x5ea3960
        public RepairWorkbenchRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _repairDurabilityAmount = BuildTypedDescription<IAmount>(
                descrNode.GetValue("repair_durability_amount", (object)0));
        }

        // PORTED_RVA: 0x5ea3a94
        public override void Make(IEntity player, IWorkbench workbench)
        {
            IDurabilityInventoryStack durabilityStack = GetDurabilityInventoryStack(player.Context.References, workbench);
            if (durabilityStack == null)
            {
                return;
            }

            Arguments.Arguments arguments = new Arguments.Arguments(null);
            arguments.AddEntity("player", player);
            arguments.AddEntity("location", workbench.Context.Location);
            AwardRepairRecipe(player, workbench, arguments, durabilityStack);
        }

        // PORTED_RVA: 0x5ea3c70
        private IDurabilityInventoryStack GetDurabilityInventoryStack(References refs, IWorkbench workbench)
        {
            foreach (IInventory inventory in workbench.InputInventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack is IDurabilityInventoryStack durabilityStack)
                    {
                        return durabilityStack;
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5ea3f84
        private void AwardRepairRecipe(
            IEntity player,
            IWorkbench workbench,
            Arguments.Arguments arguments,
            IDurabilityInventoryStack currentStack)
        {
            _reward.Award(workbench, arguments);
            IInventoryStack rewardStack = GetRepairedRewardStack(player, arguments, currentStack);
            workbench.InputInventories.RemoveStack(currentStack);
            workbench.OutputInventories.Add(rewardStack);
        }

        // PORTED_RVA: 0x5ea422c
        private IInventoryStack GetRepairedRewardStack(
            IEntity player,
            Arguments.Arguments arguments,
            IDurabilityInventoryStack currentStack)
        {
            int maxDurability = currentStack.GetMaximumDurability();
            int currentDurability = Math.Max(0, currentStack.Durability);
            int delta = (int)_repairDurabilityAmount.Generate(player, arguments);
            int targetDurability = Math.Min(maxDurability, currentDurability + delta);
            currentStack.ChangeDurability(targetDurability - currentStack.Durability);
            return currentStack;
        }
    }
}
