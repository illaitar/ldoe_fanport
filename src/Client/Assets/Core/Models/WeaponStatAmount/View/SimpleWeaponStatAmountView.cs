// PORTED_CLASS: Assets.Core.Models.WeaponStatAmount.View.SimpleWeaponStatAmountView
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Client.Models.References;

namespace Assets.Core.Models.WeaponStatAmount.View
{
    public class SimpleWeaponStatAmountView : WeaponStatAmountViewBase
    {
        // PORTED_RVA: 0x5b74f18
        public SimpleWeaponStatAmountView(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5b74f1c
        public override double Generate(IEntity entity, WeaponDescription weaponDescription, IInventoryStack stack)
        {
            return References.Instance.WeaponStatAmounts[Id].Generate(entity, weaponDescription, stack);
        }
    }
}
