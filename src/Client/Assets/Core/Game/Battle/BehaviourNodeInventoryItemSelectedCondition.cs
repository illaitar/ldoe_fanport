// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeInventoryItemSelectedCondition
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeInventoryItemSelectedCondition : TypedDescription, IBehaviourConditionDescription
    {
        public string Item;

        // PORTED_RVA: 0x4a47318
        public BehaviourNodeInventoryItemSelectedCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            Item = descrNode.GetString("item", "");
        }

        // PORTED_RVA: 0x4a473dc
        public bool Check(Player player)
        {
            InventoryViewModel inventoryViewModel = player.Context.ModelView.InventoryViewModel;
            if (inventoryViewModel == null || inventoryViewModel.CurrentSelected == null)
            {
                return false;
            }

            IInventoryCell cell = inventoryViewModel.CurrentSelected.Item;
            if (cell == null || cell.Stack == null)
            {
                return false;
            }

            return cell.Stack.Id == Item;
        }
    }
}
