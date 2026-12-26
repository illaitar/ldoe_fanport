// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Cost.DurabilityWeaponInventoryStackCost
using System;
using System.Collections.Generic;
using Assets.Core.Models.WeaponSlots;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Cost
{
    public class DurabilityWeaponInventoryStackCost : DurabilityInventoryStackCost
    {
        // PORTED_RVA: 0x5daa30c
        public DurabilityWeaponInventoryStackCost(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5daa310
        public override double GetAmount(IInventoryStack stack)
        {
            double amount = base.GetAmount(stack);
            WeaponInventoryStack weaponStack = (WeaponInventoryStack)stack;
            int durability = weaponStack.Durability;
            int maxDurability = weaponStack.GetMaximumDurability();
            foreach (KeyValuePair<string, WeaponSlot> slot in weaponStack.Slots)
            {
                amount += slot.Value.CurrentModule.Cost * (double)((float)durability / (float)maxDurability);
            }
            return Math.Max((double)_minAmount, amount);
        }
    }
}
