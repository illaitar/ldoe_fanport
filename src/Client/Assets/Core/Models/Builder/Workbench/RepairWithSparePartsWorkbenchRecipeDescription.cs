// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.RepairWithSparePartsWorkbenchRecipeDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class RepairWithSparePartsWorkbenchRecipeDescription : WorkbenchRecipeDescription
    {
        // PORTED_RVA: 0x5e9d220
        public List<ValueTuple<string, IAmount>> SpareParts { get; }

        // PORTED_RVA: 0x5e9d228
        public RepairWithSparePartsWorkbenchRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("spare_parts");
            SpareParts = new List<ValueTuple<string, IAmount>>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                string key = node.First().Key;
                IAmount amount = BuildTypedDescription<IAmount>(node.GetValue<object>(key));
                SpareParts.Add(new ValueTuple<string, IAmount>(key, amount));
            }
        }

        // PORTED_RVA: 0x5e9d7d4
        public override void Make(IEntity player, IWorkbench workbench)
        {
            RepairRewardStack(player, workbench);
            base.Make(player, workbench);
            _reward.Award(workbench, player.Context.Arguments);
        }

        // PORTED_RVA: 0x5e9dd38
        public int CalcDurabilityPercentsInSpareParts(IEntity entity, IWorkbench workbench, IDurabilityInventoryStack repairingStack)
        {
            int maxDurability = repairingStack.GetMaximumDurability();
            int startPercent = maxDurability != 0 ? (repairingStack.Durability * 100) / maxDurability : 0;

            float totalPercent = 0f;
            for (int i = 0; i < SpareParts.Count; i++)
            {
                IInventoryCell cell = workbench.InputInventories.InventoryParts[0].Cells[i];
                if (!cell.IsEmpty() && cell.Stack.Id == SpareParts[i].Item1)
                {
                    totalPercent += GetRepairPercentsByStack(entity, cell.Stack) * cell.Stack.GetAmount();
                }
            }

            return Math.Min((int)totalPercent, 100 - startPercent);
        }

        // PORTED_RVA: 0x5e9e398
        public int GetRepairPercentsByStack(IEntity entity, IInventoryStack stack)
        {
            Arguments.Arguments args = new Arguments.Arguments(entity.Context.Arguments);
            IAmount amount = null;
            foreach (ValueTuple<string, IAmount> sparePart in SpareParts)
            {
                if (stack.Id == sparePart.Item1)
                {
                    amount = sparePart.Item2;
                    break;
                }
            }

            if (amount == null)
            {
                return 0;
            }

            args.Set("inventory_stack", stack);
            double value = amount.Generate(entity.Context.Player, args);
            return value <= 0.0
                ? (int)value
                : (int)Math.Max(Math.Round(value, MidpointRounding.AwayFromZero), 1.0);
        }

        // PORTED_RVA: 0x5e9e840
        protected override void PayPrice(IEntity player, IWorkbench workbench)
        {
            workbench.InputInventories.ClearCells();
        }

        // PORTED_RVA: 0x5e9d93c
        private void RepairRewardStack(IEntity entity, IWorkbench workbench)
        {
            IDurabilityInventoryStack durabilityStack = workbench.OutputInventories.InventoryParts[0].Cells[0].Stack as IDurabilityInventoryStack;
            int percents = CalcDurabilityPercentsInSpareParts(entity, workbench, durabilityStack);
            int maxDurability = durabilityStack.GetMaximumDurability();
            durabilityStack.ChangeDurability((int)(percents * 0.01f * maxDurability));
        }
    }
}
