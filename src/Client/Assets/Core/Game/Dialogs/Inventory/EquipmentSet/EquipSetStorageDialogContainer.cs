// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipSetStorageDialogContainer
using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public class EquipSetStorageDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public CustomText Header;
        public List<InventoryCellController> Cells;
        public List<EquipmentSetCategoryContainer> GroupContainers;
        public Transform CellsInitRoot;
        public Localize BestSetTerm;
        public InventoryActionButtonController TakeAllButton;
        public InventoryActionButtonController PutAllButton;
        public InventoryActionButtonController MergeButton;
        public Button DressButton;
        public Button UndressButton;
        public Button InfoButton;
        public EquipmentSetNotifyContainer NotifyContainer;

        // PORTED_RVA: 0x50e1e48
        public EquipSetStorageDialogContainer()
        {
        }
    }
}
