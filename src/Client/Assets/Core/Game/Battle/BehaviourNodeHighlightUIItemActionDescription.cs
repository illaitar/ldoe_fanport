// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeHighlightUIItemActionDescription
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.UIHighlightTips;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeHighlightUIItemActionDescription : BehaviourNodeActionDescription
    {
        public string Item;
        public InventoryType InventoryType;
        public UIHighlightType HighlightType;

        // PORTED_RVA: 0x4a43b90
        public BehaviourNodeHighlightUIItemActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Item = descrNode.GetString("item", "");
            InventoryType = (InventoryType)descrNode.GetInt("inventory_type", 0);
            HighlightType = (UIHighlightType)descrNode.GetInt("highlight_type", 0);
        }

        // PORTED_RVA: 0x4a43c80
        public override bool Do(Player player)
        {
            InventoryViewModel inventoryViewModel = player.Context.ModelView.InventoryViewModel;
            if (inventoryViewModel == null)
            {
                return false;
            }

            foreach (KeyValuePair<IInventoryCell, InventoryCellController> pair in inventoryViewModel.Slots)
            {
                IInventoryCell cell = pair.Key;
                InventoryCellController controller = pair.Value;
                if (cell == null || cell.IsEmpty() || cell.Stack == null || cell.Stack.IsEmpty())
                {
                    continue;
                }

                if (InventoryType == InventoryType.Loot)
                {
                    if (cell.Entity != null && cell.Entity.Id == "player_avatar_object")
                    {
                        continue;
                    }

                    if (cell.Stack.Id == Item)
                    {
                        player.Context.ModelView.UIHighlightTipModelView.HighlightTip(new UIHighlightTipDescription(controller.gameObject, HighlightType));
                        return true;
                    }
                }
                else if (InventoryType == InventoryType.Player)
                {
                    if (cell.Entity != null && cell.Entity.Id == "player_avatar_object" && cell.Stack.Id == Item)
                    {
                        if (player.Context.ModelView.UIHighlightTipModelView.LastStartedUIHighlightTipModel.TipDescription is UIHighlightTipDescription tipDescription &&
                            tipDescription.CustomContainer == controller.gameObject)
                        {
                            return false;
                        }

                        player.Context.ModelView.UIHighlightTipModelView.HighlightTip(new UIHighlightTipDescription(controller.gameObject, HighlightType));
                        return true;
                    }
                }
            }

            return true;
        }
    }
}
