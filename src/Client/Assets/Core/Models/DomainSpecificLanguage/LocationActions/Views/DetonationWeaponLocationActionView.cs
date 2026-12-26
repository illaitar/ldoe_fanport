// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DetonationWeaponLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DetonationWeaponLocationActionView : WeaponPerkLocationActionView
    {
        // PORTED_RVA: 0x4600360
        public DetonationWeaponLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4600368
        protected override void OnHit(bool critical, bool blankShot)
        {
            if (ViewDescription.Kamikaze && Character.CharacterContainer.DeathSplashSfx != null)
            {
                Character.CharacterContainer.DeathSplashSfx.Play();
            }

            SfxController weaponPerkSfx = Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponPerkSfx;
            if (weaponPerkSfx == null)
            {
                return;
            }

            SfxController sfx = Object.Instantiate(weaponPerkSfx);
            sfx.Activate(weaponPerkSfx.Transform.position, weaponPerkSfx.Transform.rotation);
            sfx.Destruct();
        }
    }
}
