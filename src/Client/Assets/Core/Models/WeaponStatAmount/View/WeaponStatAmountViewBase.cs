// PORTED_CLASS: Assets.Core.Models.WeaponStatAmount.View.WeaponStatAmountViewBase
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Extensions;

namespace Assets.Core.Models.WeaponStatAmount.View
{
    public abstract class WeaponStatAmountViewBase : IWeaponStatAmountView, IDescription, IIdentified
    {
        public string Id { get; private set; }
        public string Name { get; private set; }

        // PORTED_RVA: 0x5b75068
        public virtual bool Inverse => false;

        public string Icon { get; private set; }

        // PORTED_RVA: 0x5b74d8c
        public WeaponStatAmountViewBase(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Name = descrNode.GetString("name");
            Icon = descrNode.GetString("icon");
        }

        public abstract double Generate(IEntity entity, WeaponDescription weaponDescription, IInventoryStack stack);
    }
}
