// PORTED_CLASS: Assets.Core.Models.WeaponStatAmount.View.DurabilityWeaponStatAmountView
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;

namespace Assets.Core.Models.WeaponStatAmount.View
{
    public class DurabilityWeaponStatAmountView : WeaponStatAmountViewBase
    {
        // PORTED_RVA: 0x5b74d88
        public DurabilityWeaponStatAmountView(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5b74e6c
        public override double Generate(IEntity entity, WeaponDescription weaponDescription, IInventoryStack stack)
        {
            return ((WeaponInventoryStack)stack).GetMaximumDurability();
        }
    }
}
