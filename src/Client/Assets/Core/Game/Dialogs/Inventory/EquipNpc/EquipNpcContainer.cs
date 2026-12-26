// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipNpc.EquipNpcContainer
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EquipNpc
{
    public class EquipNpcContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        public GameObject Panel;
        [SpaceAttribute]
        public Image TitleImage;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public InventorySlotsController NpcEquip;
        public List<InventoryCellController> InventoryCells;

        // PORTED_RVA: 0x50eaa90
        public EquipNpcContainer()
        {
        }
    }
}
