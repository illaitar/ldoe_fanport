// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.WeaponStandSlotsContainer
using Assets.Core.Game.Dialogs.Inventory;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class WeaponStandSlotsContainer : InventorySlotsContainer
    {
        [SpaceAttribute]
        public InventoryCellController BatteryCell;

        // PORTED_RVA: 0x514568c
        public WeaponStandSlotsContainer()
        {
        }
    }
}
