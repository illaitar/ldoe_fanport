// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeInventoryItemDraggingCondition
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeInventoryItemDraggingCondition : TypedDescription, IBehaviourConditionDescription
    {
        // PORTED_RVA: 0x4a46600
        public string StackId { get; set; }

        // PORTED_RVA: 0x4a46610
        public BehaviourNodeInventoryItemDraggingCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            StackId = descrNode.GetString("stack_id", "");
        }

        // PORTED_RVA: 0x4a466d4
        public bool Check(Player player)
        {
            if (string.IsNullOrEmpty(StackId))
            {
                return false;
            }

            InventoryViewModel inventoryViewModel = player.Context.ModelView.InventoryViewModel;
            if (inventoryViewModel.CurrentDrag.Item == null)
            {
                return false;
            }

            IInventoryCell cell = inventoryViewModel.CurrentDragBegin.Item;
            if (cell == null || cell.IsEmpty() || cell.Stack == null || cell.Stack.IsEmpty())
            {
                return false;
            }

            return cell.Stack.Id == StackId;
        }
    }
}
