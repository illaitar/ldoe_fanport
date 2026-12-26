// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipDummy.EquipDummyContainer
using Assets.Core.Game.Battle.Gui.InventoryUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EquipDummy
{
    public class EquipDummyContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        [SpaceAttribute]
        public Image TitleImage;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public InventorySlotsController DummyEquip;
        [SpaceAttribute]
        public CustomText PoseNameText;
        public ButtonContainer MaleButton;
        public ButtonContainer FemaleButton;
        public ButtonContainer NextPoseButton;
        public ButtonContainer PrevPoseButton;
        [global::UnityEngine.SpaceAttribute]
        public GameObject BackpackSlotGo;
        public GameObject QuickSlotGo;
        public GameObject ToolsPanelGo;
        public GameObject IntroduceLabelGo;
        public GameObject WeaponSlotGo;
        [SpaceAttribute]
        public InventoryCellController HatCellController;
        public InventoryCellController PantsCellController;
        public InventoryCellController TorsoCellController;
        public GameObject ButtonsPanel;

        // PORTED_RVA: 0x50eaa98
        public EquipDummyContainer()
        {
        }
    }
}
