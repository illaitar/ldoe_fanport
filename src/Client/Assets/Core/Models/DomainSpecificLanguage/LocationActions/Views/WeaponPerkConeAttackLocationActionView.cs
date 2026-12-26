// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.WeaponPerkConeAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class WeaponPerkConeAttackLocationActionView : ConeAttackLocationActionView
    {
        // PORTED_RVA: 0x4665a88
        public WeaponPerkConeAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4665a90
        protected override void AttackAnimation()
        {
            WeaponPerkLocationActionViewDescription perkDescription = (WeaponPerkLocationActionViewDescription)ViewDescription;
            Character.CharacterContainer.AnimatorController.SpecialAttack(0, perkDescription.SpecialIndex, false);
            if (perkDescription.RunWeaponAnimation)
            {
                Character.CharacterContainer.AnimatorController.RunWeaponAnimation(perkDescription.WeaponAnimationTrigger);
            }
        }
    }
}
