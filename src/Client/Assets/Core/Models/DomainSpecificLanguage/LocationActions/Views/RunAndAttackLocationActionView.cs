// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.RunAndAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Resources;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class RunAndAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private readonly RunAndAttackLocationAction _runAndAttackAction;
        private readonly RunAndAttackLocationActionViewDescription _viewDescription;
        private readonly IResource _healthResource;
        private IAreaTelegraph _telegraph;

        // PORTED_RVA: 0x46462cc
        public RunAndAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _runAndAttackAction = (RunAndAttackLocationAction)action;
            _viewDescription = ViewDescription as RunAndAttackLocationActionViewDescription;
            _healthResource = Character.Model.Stats["health"];
            CharacterController characterController = BattleController.Characters[Action.Character];
            characterController.CharacterContainer.AnimatorController.SetTool(null);
            characterController.UpdateCurrentWeapon(false, true, false);
            Attach();
        }

        // PORTED_RVA: 0x4646650
        private void Attach()
        {
            Action.OnComplete += OnComplete;
            _runAndAttackAction.StartPrepareToAttack += OnStartPrepareToAttack;
            _healthResource.AmountChanged += OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x464685c
        private void Detach()
        {
            Action.OnComplete -= OnComplete;
            _runAndAttackAction.StartPrepareToAttack -= OnStartPrepareToAttack;
            _healthResource.AmountChanged -= OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4646a6c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4646a70
        private void OnStartPrepareToAttack()
        {
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }

            Character.CharacterContainer.AnimatorController.SetAttackSpeed(_viewDescription.AttackAnimationSpeed);
            Character.CharacterContainer.AnimatorController.Attack(_runAndAttackAction.CurrentAttackDescription.HitState);
        }

        // PORTED_RVA: 0x4646cd8
        protected override void OnHit(bool critical, bool blankShot)
        {
            if (_viewDescription.ShakeCameraOnAttack)
            {
                Manager.ModelView.CameraModelView.Shake(new CameraModelView.ShakeParams(_viewDescription.ShakePowerOnAttack));
            }

            PlayEffectSfx(ViewDescription.EffectSfx, ViewDescription.EffectSfxOffset, ViewDescription.EffectSfxRotation, ViewDescription.UseEffectRotation);
            TryReleaseTelegraph();
        }

        // PORTED_RVA: 0x4646e70
        protected override Vector3 GetHitEffectSfxPosition(Vector3 offset)
        {
            return _runAndAttackAction.CurrentAttackStartPosition;
        }

        // PORTED_RVA: 0x4646e90
        private void OnComplete(ILocationAction action)
        {
            if (_runAndAttackAction.IsMovementInterruptedByObstacle && _viewDescription.ShakeCameraOnInterruption)
            {
                Manager.ModelView.CameraModelView.Shake(new CameraModelView.ShakeParams(_viewDescription.ShakePowerOnInterruption));
            }

            DetachAll();
        }

        // PORTED_RVA: 0x4646f58
        private void DetachAll()
        {
            TryReleaseTelegraph();
            Detach();
        }

        // PORTED_RVA: 0x4646db4
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x4646f70
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x4646b04
        public void InitTelegraph()
        {
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(BattleController.BattleContext, _runAndAttackAction.CurrentAttackStartPosition, Vector3.zero, _runAndAttackAction.CurrentAttackDescription.PrepareAttackTime, _runAndAttackAction.CurrentAttackDescription.Radius, 360f);
        }
    }
}
