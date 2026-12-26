// PORTED_CLASS: Assets.Core.Models.WeaponStatAmount.BaseWeaponStatAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Extensions;

namespace Assets.Core.Models.WeaponStatAmount
{
    public class BaseWeaponStatAmount : WeaponStatAmount
    {
        private readonly string _stat;

        // PORTED_RVA: 0x5b7478c
        public BaseWeaponStatAmount(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _stat = descrNode.GetString("stat");
        }

        // PORTED_RVA: 0x5b748c8
        public override float Generate(IEntity entity, WeaponDescription weaponDescription, IInventoryStack stack, IArguments arguments = null)
        {
            return weaponDescription.GetStat(_stat, entity, arguments);
        }
    }
}
