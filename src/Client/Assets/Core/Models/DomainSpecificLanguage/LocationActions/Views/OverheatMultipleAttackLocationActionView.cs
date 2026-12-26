// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OverheatMultipleAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Weapon.Views;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OverheatMultipleAttackLocationActionView : WeaponAttackLocationActionView
    {
        private OverheatMultipleShotAttackLocationAction _attackAction;

        // PORTED_RVA: 0x463d0e0
        public OverheatMultipleAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x463d0e8
        protected override void OnStart()
        {
            _attackAction = (OverheatMultipleShotAttackLocationAction)Action;
            _attackAction.Overheated += OnOverheat;
            _attackAction.OnHit += OnCustomHit;
            base.OnStart();
        }

        // PORTED_RVA: 0x463d294
        private void OnCustomHit(bool critical, bool blankshot)
        {
            PlayHitSound();
        }

        // PORTED_RVA: 0x463d69c
        private void OnOverheat()
        {
            WeaponView weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            string sound = weaponView.GetHitEmptySounds(_attackAction.OverheatStack, 0);
            Character.PlaySound(sound);
        }

        // PORTED_RVA: 0x463d7c8
        protected override void PlayStartSound()
        {
        }

        // PORTED_RVA: 0x463d298
        private void PlayHitSound()
        {
            WeaponView weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            if (Action.Target != null && BattleController.Characters.ContainsKey(Action.Target))
            {
                Character.SetTarget(BattleController.Characters[Action.Target]);
            }

            string sound = weaponView.GetHitSounds(_attackAction.OverheatStack, Action.HitState);
            Character.PlaySound(sound);
        }

        // PORTED_RVA: 0x463d7cc
        protected override void OnHit(bool critical, bool blankShot)
        {
            Character.UpdateCurrentWeapon(false, true, false);
            Character.CharacterContainer.AnimatorController.StopActionStance(false);
            PlayStartSound();
            if (ViewDescription.Kamikaze && Character.CharacterContainer.DeathSplashSfx != null)
            {
                Character.CharacterContainer.DeathSplashSfx.Play();
            }

            PlayEffectSfx(ViewDescription.EffectSfx, ViewDescription.EffectSfxOffset, ViewDescription.EffectSfxRotation, ViewDescription.UseEffectRotation);
            Character.TargetHit(Action.HitState, blankShot, GetRicochetType());
        }

        // PORTED_RVA: 0x463d9b8
        protected override void OnDispose()
        {
            base.OnDispose();
            _attackAction.Overheated -= OnOverheat;
            _attackAction.OnHit -= OnCustomHit;
        }
    }
}
