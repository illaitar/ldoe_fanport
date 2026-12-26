// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BowLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.MovingObjects;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Weapon.Views;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BowLocationActionView : WeaponAttackLocationActionView
    {
        private readonly BowAttackLocationAction _attackAction;
        private ArrowController _arrowController;
        private bool _arrowTaken;
        private readonly WeaponView _weaponViewDescription;
        private StaticResource _gender;

        // PORTED_RVA: 0x45eeff4
        public BowLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _attackAction = (BowAttackLocationAction)Action;
            Action.OnUpdate += OnUpdate;
            _attackAction.OnComplete += OnComplete;
            _attackAction.OnArrowLaunched += OnArrowLaunched;
            _attackAction.OnOverchargeStarted += OnOverchargeStarted;
            _weaponViewDescription = Manager.References.WeaponViews[_attackAction.Weapon.Id];
            _gender = Character.Model.Stats.Get<StaticResource>("gender");
            OnChargeStart();
        }

        // PORTED_RVA: 0x45efc70
        protected override void PlayStartSound()
        {
        }

        // PORTED_RVA: 0x45efc74
        private void OnArrowLaunched(ArrowLocationAction arrow)
        {
            _arrowController.Container.FollowObject.ResetFollow(true);
            _arrowController.ClearPosition();
            _arrowController.Dispose();
            Manager.CacheManager.Release(_arrowController);
            Character.CharacterContainer.AnimatorController.FireRangeAttackAnimation(Action.HitState);
            Character.CharacterContainer.AnimatorController.StopOverchargedRangeAttackAnimation();
            string sound = _weaponViewDescription.GetHitEmptySounds(Action.WeaponStack, 1);
            Manager.SoundManager.PlaySound(sound, Character.CharacterContainer.HitTransfrom);
        }

        // PORTED_RVA: 0x45efe6c
        private void OnOverchargeStarted()
        {
            Character.CharacterContainer.AnimatorController.StartOverchargeAnimation(_attackAction.HitState);
        }

        // PORTED_RVA: 0x45efed0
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

        // PORTED_RVA: 0x45ef3f8
        private void OnChargeStart()
        {
            Character.CharacterContainer.AnimatorController.FullStopRangeAttackAnimation(_attackAction.HitState);
            _arrowTaken = false;
            double modifier = Character.Model.Stats["attack_speed_modifier"].GetAmount();
            float attackSpeed = Action.GetAttackSpeedModifier();
            Character.UpdateCurrentWeapon(false, true);
            Character.CharacterContainer.AnimatorController.SetAttackSpeed(attackSpeed * (float)modifier);
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
            if (Action.Target != null && BattleController.Characters.ContainsKey(Action.Target))
            {
                Character.SetTarget(BattleController.Characters[Action.Target]);
            }
            Transform rightPalm = Character.CharacterContainer.AnimatorController.RightPalmTransform;
            _arrowController = Manager.CacheManager.Take<ArrowController>(CacheType.Object, "arrow");
            int gender = _gender != null ? (int)_gender.GetAmount() : 0;
            _arrowController.SetGenderView(gender);
            ArrowContainer container = _arrowController.Container;
            container.Transform.rotation = Quaternion.Euler(container.TakeRotation);
            container.Transform.SetParent(null);
            container.Object.SetSafeActive(false);
            container.FollowObject.Offset = container.TakeOffset;
            container.FollowObject.SetRotationOffset(container.BasePalmRotation);
            container.FollowObject.Target = rightPalm;
            container.Transform.position = rightPalm.position + container.TakeOffset;
            string sound = _weaponViewDescription.GetHitEmptySounds(Action.WeaponStack, 0);
            Character.PlaySound(sound);
        }

        // PORTED_RVA: 0x45effbc
        protected override void OnUpdate(double delta)
        {
            if (_attackAction.ElapsedTime >= 0.3f && !_arrowTaken)
            {
                _arrowController.Container.Object.SetSafeActive(true);
                _arrowTaken = true;
            }
        }

        // PORTED_RVA: 0x45f0028
        private void OnComplete(ILocationAction action)
        {
            Character.CharacterContainer.AnimatorController.FireRangeAttackAnimation(_attackAction.HitState);
        }

        // PORTED_RVA: 0x45f008c
        protected override void OnDispose()
        {
            base.OnDispose();
            ResetShot();
            Character.CharacterContainer.AnimatorController.StopBowAttackAnimation(0);
            Character.CharacterContainer.AnimatorController.UpdateMovementMode();
            Character.CharacterContainer.AnimatorController.StopOverchargedRangeAttackAnimation();
            Action.OnUpdate -= OnUpdate;
            _attackAction.OnComplete -= OnComplete;
            _attackAction.OnArrowLaunched -= OnArrowLaunched;
            _attackAction.OnOverchargeStarted -= OnOverchargeStarted;
        }
    }
}
