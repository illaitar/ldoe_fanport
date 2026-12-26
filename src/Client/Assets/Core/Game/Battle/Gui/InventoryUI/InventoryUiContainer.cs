// PORTED_CLASS: Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiContainer
namespace Assets.Core.Game.Battle.Gui.InventoryUI
{
    public class InventoryUiContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject InventoryUiGo;
        public global::UnityEngine.Transform Root;
        public global::UnityEngine.CanvasGroup RootCanvasGroup;
        public global::UnityEngine.CanvasGroup CanvasGroup;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Dialogs.Inventory.InventorySlotsController BackpackSlotsController;
        public global::Assets.Core.Game.Dialogs.Inventory.InventorySlotsController LootSlotsController;
        public global::Assets.Core.Game.Dialogs.Inventory.InventorySlotsController EquipSlotsController;
        public global::UnityEngine.UI.ScrollRect LootScroll;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Dialogs.Inventory.Containers.StatsContainer StatsContainer;
        public global::UnityEngine.UI.Button CloseButton;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController DeleteButton;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController SplitButton;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController UseButton;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController TakeAllButton;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController MergeButton;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController BackpackPanelSortButton;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController PutAllButton;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController VipButton;
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.ButtonContainer ChestPaintButton;
        public global::Assets.Core.Game.Dialogs.Craft.Controllers.LabelNotifyController LabelNotifyController;
        public global::Assets.Core.Game.Dialogs.Craft.Controllers.LabelNotifyController InventorySortFailLabelNotifyController;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Dialogs.Inventory.DragAndDropCellController DragAndDropCellController;
        public global::Assets.Core.Game.Battle.Gui.MainUI.Currency.CurrencyController CurrencyController;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image LootTitleIcon;
        public global::TMPro.CustomText LootTitleLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.ButtonContainer ChestGradeUpButton;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.PcInventoryContextMenuController PcInventoryContextMenuController;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.SingleShortcutTipController> ShortcutTipControllers;
        public global::Assets.Core.Game.UI.State.StateGroup BackpackPanelPlatformStateGroup;
        public global::Assets.Core.Game.UI.State.StateGroup LootPanelPlatformStateGroup;
        [global::UnityEngine.HeaderAttribute("Info")]
        public global::UnityEngine.UI.Button InfoButton;
        private global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryPanel> _panels;

        // PORTED_RVA: 0x4ca2cb4
        // PORTED_RVA: 0x4ca2cbc
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase BottomButtonsLayout { get; private set; }

        // PORTED_RVA: 0x6703434
        public T Get<T>(string id) where T : global::UnityEngine.MonoBehaviour
        {
            return _panels[id].GetContainer().GetComponent<T>();
        }

        // PORTED_RVA: 0x4ca2ccc
        public void CreatePanelModels(global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Dialogs.InventoryPanelDescription> inventoryPanels)
        {
            _panels = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryPanel>();
            global::UnityEngine.Transform parent = CanvasGroup.transform;
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Models.Dialogs.InventoryPanelDescription> pair in inventoryPanels)
            {
                global::Assets.Core.Models.Dialogs.InventoryPanelDescription description = pair.Value;
                _panels.Add(description.Id, new global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryPanel(description, parent));
            }
        }

        // PORTED_RVA: 0x4ca2ef4
        public void DestroyPanels()
        {
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryPanel> pair in _panels)
            {
                pair.Value.DestroyPanel();
            }
        }

        // PORTED_RVA: 0x4ca2ef0
        private void CreatePreloadedPanels()
        {
        }

        // PORTED_RVA: 0x4ca3030
        public InventoryUiContainer()
        {
        }
    }
}
