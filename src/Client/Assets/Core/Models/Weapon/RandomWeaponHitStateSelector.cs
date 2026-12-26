// PORTED_CLASS: Assets.Core.Models.Weapon.RandomWeaponHitStateSelector
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.Weapon
{
    public class RandomWeaponHitStateSelector : WeaponHitStateSelector
    {
        // PORTED_RVA: 0x5b78db0
        public RandomWeaponHitStateSelector(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5b78e30
        public override int GetCurrentHitState()
        {
            return Random.Range(0, HitStates.Count);
        }
    }
}
