// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.RecyclingWorkbenchRecipeDescription
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class RecyclingWorkbenchRecipeDescription : WorkbenchRecipeDescription
    {
        // PORTED_RVA: 0x5e9bae8
        public List<string> OutputStacks { get; private set; }

        // PORTED_RVA: 0x5e9baf8
        public RecyclingWorkbenchRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            OutputStacks = descrNode.GetStringList("output_stacks");
        }

        // PORTED_RVA: 0x5e9bb80
        public override bool CheckAward(References references, IInventories inventories)
        {
            List<IInventoryCell> cells = inventories.InventoryParts[0].Cells;
            if (cells.Count < OutputStacks.Count)
            {
                return false;
            }

            for (int i = 0; i < OutputStacks.Count; i++)
            {
                IInventoryStack rewardStack = InnerGetRewardStack(
                    references,
                    new WorkbenchRecipeRewardStackContext(OutputStacks[i], 1));
                IInventoryCell cell = inventories.InventoryParts[0].Cells[i];
                if (!cell.IsEmpty())
                {
                    if (!inventories.CheckMerge(cell.Stack, rewardStack))
                    {
                        return false;
                    }

                    if (cell.Stack.GetAmount() >= inventories.GetStackMaxAmountInCell(cell.Stack))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // PORTED_RVA: 0x5e9c248
        public override void Make(IEntity player, IWorkbench workbench)
        {
            double durability = 1.0;
            if (workbench.InputInventories.CellsCount() == 1)
            {
                IInventoryCell firstCell = GetFirstCell(workbench.InputInventories);
                if (firstCell.Stack is IDurabilityInventoryStack durabilityStack)
                {
                    durability = (double)durabilityStack.Durability / durabilityStack.GetMaximumDurability();
                }
            }

            base.Make(player, workbench);
            Arguments.Arguments arguments = new Arguments.Arguments(null);
            arguments.AddEntity("player", player);
            arguments.AddDouble("durability", durability);
            AwardRecipe(workbench, player, arguments);
        }

        // PORTED_RVA: 0x5e9c600
        private static IInventoryCell GetFirstCell(IInventories inventories)
        {
            foreach (var inventory in inventories.InventoryParts)
            {
                foreach (var cell in inventory.Cells)
                {
                    return cell;
                }
            }

            return null;
        }
    }
}
