// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.WeaponAttackEffectPerkLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class WeaponAttackEffectPerkLocationAction : WeaponPerkAttackLocationAction
    {
        // PORTED_RVA: 0x45ce2bc
        public WeaponAttackEffectPerkLocationAction(
            WeaponAttackEffectPerkLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45ce338
        protected override void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            base.HitBehaviour(sourcePosition, weaponDescription, hitState, critical);
            IEffects effects = Target.Get<IEffects>("effects");
            effects.Add(((WeaponAttackEffectPerkLocationActionDescription)Description).EffectId);
        }
    }
}
