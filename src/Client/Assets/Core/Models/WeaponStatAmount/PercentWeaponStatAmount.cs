// PORTED_CLASS: Assets.Core.Models.WeaponStatAmount.PercentWeaponStatAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Extensions;

namespace Assets.Core.Models.WeaponStatAmount
{
    public class PercentWeaponStatAmount : WeaponStatAmount
    {
        private readonly string _stat;

        // PORTED_RVA: 0x5b74aa0
        public PercentWeaponStatAmount(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _stat = descrNode.GetString("stat");
        }

        // PORTED_RVA: 0x5b74b3c
        public override float Generate(IEntity entity, WeaponDescription weaponDescription, IInventoryStack stack, IArguments arguments = null)
        {
            float stat = weaponDescription.GetStat(_stat, entity, arguments);
            if (stack is WeaponInventoryStack weaponStack)
            {
                stat *= weaponStack.GetBoost(_stat) + 1f;
            }

            return stat;
        }
    }
}
