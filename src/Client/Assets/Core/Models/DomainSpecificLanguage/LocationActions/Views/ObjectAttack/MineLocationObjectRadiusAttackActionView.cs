// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ObjectAttack.MineLocationObjectRadiusAttackActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Weapon.Views;
using Core.Models.LocationActions.ObjectAttack;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ObjectAttack
{
    public class MineLocationObjectRadiusAttackActionView : LocationActionView<MineLocationObjectRadiusAttackAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x466faa4
        public MineLocationObjectRadiusAttackActionView(GameManager manager, BattleController battleController, MineLocationObjectRadiusAttackAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x466fb14
        protected override void OnActionComplete(ILocationAction action)
        {
            int hitState = Action.HitState;
            if (Manager.References.WeaponViews.TryGetValue(Action.Description.Weapon, out WeaponView weaponView) && hitState < weaponView.HitSoundsCount)
            {
                string sound = weaponView.GetHitSounds(null, hitState);
                if (!string.IsNullOrEmpty(sound))
                {
                    Manager.SoundManager.PlaySound(sound, Action.Position, true, 0f);
                }
            }
        }
    }
}
