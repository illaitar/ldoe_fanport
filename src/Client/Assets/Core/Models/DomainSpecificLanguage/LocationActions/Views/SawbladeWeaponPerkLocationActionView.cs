// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SawbladeWeaponPerkLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SawbladeWeaponPerkLocationActionView : WeaponPerkLocationActionView
    {
        private readonly SawbladeWeaponPerkLocationActionViewDescription _sawbladeActionViewDescription;
        private readonly SfxController _sfxController;
        private readonly bool _hasTarget;

        // PORTED_RVA: 0x4647ce0
        public SawbladeWeaponPerkLocationActionView(GameManager manager, BattleController battleController, MultipleShotLocationAction action)
            : base(manager, battleController, action)
        {
            _sawbladeActionViewDescription = ViewDescription as SawbladeWeaponPerkLocationActionViewDescription;
            _sfxController = Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponPerkSfx;
            _hasTarget = Action.HasAnyTarget;
        }

        // PORTED_RVA: 0x4647e8c
        protected override void OnInit()
        {
            base.OnInit();
            if (!_hasTarget)
            {
                PlayPerkSound();
                _soundPlay = true;
            }
        }

        // PORTED_RVA: 0x4647ec4
        protected override void AttackAnimation()
        {
            int index = _hasTarget ? _sawbladeActionViewDescription.SpecialIndex : _sawbladeActionViewDescription.EmptySpecialIndex;
            Character.CharacterContainer.AnimatorController.SpecialAttack(0, index, _perkViewDescription.UseIK);
            if (_hasTarget && _perkViewDescription.RunWeaponAnimation)
            {
                Animator weaponAnimator = Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponAnimator;
                if (weaponAnimator != null)
                {
                    weaponAnimator.SetTrigger(_perkViewDescription.WeaponAnimationTrigger);
                }
            }
        }

        // PORTED_RVA: 0x4647f6c
        protected override void EndDelay()
        {
            if (_hasTarget)
            {
                Character.CharacterContainer.AnimatorController.RunWeaponAnimation(_sawbladeActionViewDescription.WeaponAnimationTrigger);
                if (_sfxController != null)
                {
                    _sfxController.Activate(false, Vector3.zero, Vector3.zero);
                }
            }
        }

        // PORTED_RVA: 0x4648074
        protected override void OnActionComplete(ILocationAction action)
        {
            base.OnActionComplete(action);
            if (_hasTarget && Action.WeaponSwitchedState != WeaponState.Broken && Action.WeaponSwitchedState != WeaponState.Switched)
            {
                Character.CharacterContainer.AnimatorController.RunWeaponAnimation(_sawbladeActionViewDescription.WeaponEndAnimationTrigger);
                if (_sfxController != null)
                {
                    _sfxController.Destruct();
                }
            }
        }
    }
}
