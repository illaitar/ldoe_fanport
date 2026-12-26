// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CrossbowAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Location.MovingObjects;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Weapon.Views;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CrossbowAttackLocationActionView : WeaponAttackLocationActionView
    {
        private readonly CrossbowAttackLocationAction _attackAction;
        private readonly WeaponView _weaponViewDescription;
        private readonly StaticResource _gender;
        private ArrowController _arrowController;
        private bool _arrowCharged;
        private bool _arrowTaken;

        // PORTED_RVA: 0x45faab4
        public CrossbowAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _attackAction = (CrossbowAttackLocationAction)Action;
            _weaponViewDescription = Manager.References.WeaponViews[_attackAction.Weapon.Id];
            _gender = Character.Model.Stats.Get<StaticResource>("gender");
            Action.OnUpdate += OnUpdate;
            _attackAction.OnArrowLaunched += OnArrowLaunched;
            OnChargeStart();
        }

        // PORTED_RVA: 0x45fb354
        protected override void PlayStartSound()
        {
        }

        // PORTED_RVA: 0x45fb358
        private void OnArrowLaunched(ArrowLocationAction arrow)
        {
            _arrowController.Container.FollowObject.ResetFollow(true);
            _arrowController.ClearPosition();
            _arrowController.Dispose();
            Manager.CacheManager.Release(_arrowController);
            Manager.SoundManager.PlaySound(_weaponViewDescription.GetHitEmptySounds(Action.WeaponStack, 1));
        }

        // PORTED_RVA: 0x45fade4
        private void OnChargeStart()
        {
            _arrowCharged = false;
            _arrowTaken = false;
            double speedMod = Character.Model.Stats["attack_speed_modifier"].GetAmount();
            float actionSpeedMod = Action.GetAttackSpeedModifier();
            Transform rightPalm = Character.CharacterContainer.AnimatorController.RightPalmTransform;
            Character.UpdateCurrentWeapon();
            Character.CharacterContainer.AnimatorController.SetAttackSpeed(actionSpeedMod * (float)speedMod);
            int genderIndex = _gender != null ? (int)_gender.GetAmount() : 0;
            _arrowController = Manager.CacheManager.Take<ArrowController>(CacheType.Object, _attackAction.Description.ChargeArrowPrefab);
            _arrowController.SetGenderView(genderIndex);
            _arrowController.Container.Transform.rotation = Quaternion.Euler(_arrowController.Container.TakeRotation);
            _arrowController.Container.Transform.parent = null;
            _arrowController.Container.Object.SetSafeActive(false);
            _arrowController.Container.FollowObject.Offset = _arrowController.Container.TakeOffset;
            _arrowController.Container.FollowObject.SetRotationOffset(Quaternion.Euler(_arrowController.Container.TakeRotation));
            _arrowController.Container.FollowObject.Target = rightPalm;
            _arrowController.Container.Transform.position = rightPalm.position + _arrowController.Container.TakeOffset;
            Character.PlaySound(_weaponViewDescription.GetHitEmptySounds(Action.WeaponStack, 0));
        }

        // PORTED_RVA: 0x45fb49c
        protected override void OnUpdate(double delta)
        {
            if (_attackAction.LocalElapsedTime >= _attackAction.Description.ArrowShow && !_arrowTaken)
            {
                _arrowController.Container.Object.SetSafeActive(true);
                _arrowTaken = true;
            }

            if (_attackAction.LocalElapsedTime >= _attackAction.Description.ArrowCharged && _arrowController != null && !_arrowCharged)
            {
                CrossbowContainer crossbowContainer = (CrossbowContainer)Character.CharacterContainer.AnimatorController.WeaponContainer;
                _arrowController.Container.Transform.rotation = crossbowContainer.BowStringTransform.rotation;
                _arrowController.Container.FollowObject.SetRotationOffset(crossbowContainer.BowStringTransform.rotation);
                _arrowController.Container.FollowObject.Target = crossbowContainer.BowStringTransform;
                _arrowCharged = true;
            }
        }

        // PORTED_RVA: 0x45fb6b4
        private void ResetShot()
        {
            if (_arrowController != null && !_attackAction.ShotComplete)
            {
                _arrowController.ClearPosition();
                _arrowController.Container.FollowObject.ResetFollow(true);
                Manager.CacheManager.Release(_arrowController);
                _arrowController = null;
            }
        }

        // PORTED_RVA: 0x45fb7a0
        protected override void OnDispose()
        {
            base.OnDispose();
            ResetShot();
            Action.OnUpdate -= OnUpdate;
            _attackAction.OnArrowLaunched -= OnArrowLaunched;
        }
    }
}
