// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.WeaponPerkLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class WeaponPerkLocationActionView : WeaponAttackLocationActionView
    {
        private double _elapsedTime;
        protected bool _soundPlay;
        private double _delay;
        protected WeaponPerkLocationActionViewDescription _perkViewDescription;

        // PORTED_RVA: 0x4666614
        public WeaponPerkLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _perkViewDescription = (WeaponPerkLocationActionViewDescription)ViewDescription;
        }

        // PORTED_RVA: 0x46666fc
        protected override void OnInit()
        {
            OnStart();
            _delay = ((IWeaponPerkAction)Action).Delay;
        }

        // PORTED_RVA: 0x46667e0
        protected override void AttackAnimation()
        {
            Character.CharacterContainer.AnimatorController.SpecialAttack(0, _perkViewDescription.SpecialIndex, _perkViewDescription.UseIK);
            if (_perkViewDescription.RunWeaponAnimation)
            {
                Character.CharacterContainer.AnimatorController.RunWeaponAnimation(_perkViewDescription.WeaponAnimationTrigger);
            }
        }

        // PORTED_RVA: 0x4666860
        protected override void OnHit(bool critical, bool blankShot)
        {
            if (ViewDescription.Kamikaze && Character.CharacterContainer.DeathSplashSfx != null)
            {
                Character.CharacterContainer.DeathSplashSfx.Play();
            }

            if (!_perkViewDescription.PlayPerkSfx)
            {
                Character.TargetHit(Action.HitState, blankShot, GetRicochetType());
                return;
            }

            if (Character.CharacterContainer.AnimatorController.IsWeaponControllerActivated &&
                Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponPerkSfx != null)
            {
                Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponPerkSfx.Activate(false, Vector3.zero, Vector3.zero);
            }
        }

        // PORTED_RVA: 0x4666ac8
        protected virtual void EndDelay()
        {
        }

        // PORTED_RVA: 0x4666acc
        protected override void OnUpdate(double deltaTime)
        {
            base.OnUpdate(deltaTime);
            _elapsedTime += deltaTime;
            if (!_soundPlay && _elapsedTime > _delay)
            {
                EndDelay();
                _soundPlay = true;
                if (_perkViewDescription.PlaySound)
                {
                    PlayPerkSound();
                }
                else
                {
                    PlayStartSound();
                }
            }
        }

        // PORTED_RVA: 0x4666b74
        protected virtual void PlayPerkSound()
        {
            if (!string.IsNullOrEmpty(_perkViewDescription.Sound))
            {
                PlaySound(_perkViewDescription.Sound);
            }
        }
    }
}
