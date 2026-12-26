// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeInventoryItemExistCondition
using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeInventoryItemExistCondition : TypedDescription, IBehaviourConditionDescription
    {
        public string Item;
        public InventoryType InventoryType;

        // PORTED_RVA: 0x4a46914
        public BehaviourNodeInventoryItemExistCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            Item = descrNode.GetString("item", "");
            InventoryType = (InventoryType)descrNode.GetInt("inventory_type", 0);
        }

        // PORTED_RVA: 0x4a46a08
        public bool Check(Player player)
        {
            InventoryViewModel inventoryViewModel = player.Context.ModelView.InventoryViewModel;
            if (inventoryViewModel == null)
            {
                return false;
            }

            foreach (IInventoryCell cell in inventoryViewModel.Slots.Keys)
            {
                if (cell == null || cell.IsEmpty() || cell.Stack == null || cell.Stack.IsEmpty())
                {
                    continue;
                }

                switch (InventoryType)
                {
                    case InventoryType.Player:
                        if (cell.Entity != null && cell.Entity.Id == "player_avatar_object" && cell.Stack.Id == Item)
                        {
                            return true;
                        }
                        break;
                    case InventoryType.Loot:
                        if ((cell.Entity == null || cell.Entity.Id != "player_avatar_object") && cell.Stack.Id == Item)
                        {
                            return true;
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return false;
        }
    }
}
