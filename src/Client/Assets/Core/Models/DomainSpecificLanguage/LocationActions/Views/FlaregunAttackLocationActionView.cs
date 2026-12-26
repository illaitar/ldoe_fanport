// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.FlaregunAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class FlaregunAttackLocationActionView : WeaponAttackLocationActionView
    {
        // PORTED_RVA: 0x4608508
        public FlaregunAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4608510
        protected override void OnHit(bool critical, bool blankShot)
        {
            Character.CharacterContainer.AnimatorController.PlayWeaponSfx(Action.HitState, Character.Target.Item, blankShot, GetRicochetType());
        }
    }
}
