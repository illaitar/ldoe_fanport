// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.SwitchWeaponAttackPlayerBehaviour`1
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public abstract class SwitchWeaponAttackPlayerBehaviour<T> : AttackPlayerBehaviour<T> where T : SwitchWeaponAttackBehaviourDescription
    {
        // PORTED_RVA: 0x7b9a594
        protected SwitchWeaponAttackPlayerBehaviour(T description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x7b9a5a4
        protected override void PostAttackAction()
        {
            float totalWeightSum = Description.TotalWeightSum;
            float random = Random.Range(0f, 1f);
            float accum = 0f;

            foreach (KeyValuePair<string, float> pair in Description.Weapons)
            {
                accum += pair.Value;
                if (accum / totalWeightSum >= random)
                {
                    _character.SwitchDefaultWeapon(pair.Key, false);
                    break;
                }
            }
        }
    }
}
