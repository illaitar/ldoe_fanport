// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Features.WeaponWardrobe
{
    public class WeaponWardrobeContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject Root;
        public global::TMPro.CustomText Title;
        public global::UnityEngine.Transform CellsInitRoot;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> Cells;
        public global::System.Collections.Generic.List<global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupContainer> TabGroupContainers;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController TakeAllButton;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController PutAllButton;
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController MergeButton;
        public global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeNotifiesContainer NotifyContainer;
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.ButtonContainer UpgradeFurnitureButton;
        public global::UnityEngine.UI.Button InfoButton;

        // PORTED_RVA: 0x5117904
        public WeaponWardrobeContainer()
        {
        }
    }
}
