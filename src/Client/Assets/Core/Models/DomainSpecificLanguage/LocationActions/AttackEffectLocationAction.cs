// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AttackEffectLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AttackEffectLocationAction : WeaponAttackLocationAction<WeaponAttackEffectLocationActionDescription>
    {
        // PORTED_RVA: 0x451df50
        public AttackEffectLocationAction(
            WeaponAttackEffectLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x451dfc8
        protected override void HitBehaviour(
            Vector3 sourcePosition,
            WeaponDescription weaponDescription,
            int hitState,
            bool critical)
        {
            base.HitBehaviour(sourcePosition, weaponDescription, hitState, critical);
            Target.Get<IEffects>("effects").Add(Description.EffectId);
        }
    }
}
