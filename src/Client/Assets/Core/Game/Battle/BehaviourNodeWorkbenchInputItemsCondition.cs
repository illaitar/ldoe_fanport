// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeWorkbenchInputItemsCondition
using System.Collections.Generic;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeWorkbenchInputItemsCondition : TypedDescription, IBehaviourConditionDescription
    {
        // PORTED_RVA: 0x4a48928
        public string WorkbenchId { get; set; }

        // PORTED_RVA: 0x4a48938
        public List<WorkbenchItemAmountRequirement> Items { get; } = new List<WorkbenchItemAmountRequirement>();

        // PORTED_RVA: 0x4a48940
        public BehaviourNodeWorkbenchInputItemsCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            WorkbenchId = descrNode.GetString("workbench_id", "");
            IDictionary<string, object> itemsNode = descrNode.TryGetNode("items");
            if (itemsNode != null)
            {
                foreach (string itemId in itemsNode.Keys)
                {
                    int amount = itemsNode.GetInt(itemId, 0);
                    if (amount > 0)
                    {
                        Items.Add(new WorkbenchItemAmountRequirement(itemId, amount));
                    }
                }
            }
        }

        // PORTED_RVA: 0x4a48e4c
        public bool Check(Player player)
        {
            if (!BehaviourNodeDialogHelper.TryGetCurrentWorkbench(player, out IWorkbench workbench))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(WorkbenchId) && workbench.Id != WorkbenchId)
            {
                return false;
            }

            foreach (WorkbenchItemAmountRequirement item in Items)
            {
                if (string.IsNullOrEmpty(item.ItemId) || item.Amount < 1)
                {
                    return false;
                }

                if (workbench.InputInventories.GetStackAmount(item.ItemId) < item.Amount)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
