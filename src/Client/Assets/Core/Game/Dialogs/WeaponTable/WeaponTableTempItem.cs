// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponTableTempItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponSlots;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponTableTempItem
    {
        // PORTED_RVA: 0x4dbfaf0
        // PORTED_RVA: 0x4dbfaf8
        public string Id { get; private set; }

        // PORTED_RVA: 0x4dbfb00
        // PORTED_RVA: 0x4dbfb08
        public Dictionary<string, string> Slots { get; private set; }

        // PORTED_RVA: 0x4dbfb10
        public WeaponTableTempItem(WeaponInventoryStack stack)
        {
            Id = stack.Id;
            Slots = new Dictionary<string, string>();
            foreach (KeyValuePair<string, WeaponSlot> pair in stack.Slots)
            {
                Slots.Add(pair.Key, pair.Value.CurrentModule.Id);
            }
        }
    }
}
