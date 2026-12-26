// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.InventorySlotsContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class InventorySlotsContainer : MonoBehaviour
    {
        public GameObject Root;
        [SpaceAttribute]
        public List<InventoryCellController> Cells;

        // PORTED_RVA: 0x5144528
        public InventorySlotsContainer()
        {
        }
    }
}
