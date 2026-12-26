// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.JumpWeaponAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class JumpWeaponAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private readonly JumpWeaponAttackLocationAction _attackAction;
        private readonly JumpWeaponAttackLocationActionViewDescription _viewDescription;
        private IAreaTelegraph _telegraph;
        private readonly IResource _healthResource;
        private bool _prepareToJumpTransitAnimationStarted;
        private bool _jumpAnimationStarted;
        private bool _finishAnimationStarted;

        // PORTED_RVA: 0x46141f4
        public JumpWeaponAttackLocationActionView(GameManager manager, BattleController battleController, JumpWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _attackAction = action;
            _viewDescription = (JumpWeaponAttackLocationActionViewDescription)base.ViewDescription;
            _healthResource = Character.Model.Stats["health"];
            Attach();
        }

        // PORTED_RVA: 0x4614560
        public void InitTelegraph()
        {
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, base.ViewDescription.AreaPrefabId);
            _telegraph.Init(
                BattleController.BattleContext,
                _attackAction.AttackFinishPosition,
                Vector3.zero,
                _attackAction.PrepareTime + _attackAction.JumpDuration,
                _attackAction.JumpDescription.Radius,
                360f,
                null,
                null);
        }

        // PORTED_RVA: 0x4614750
        protected override void OnStart()
        {
            if (!base.ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }

            CharacterAnimatorController animator = Character.CharacterContainer.AnimatorController;
            animator.StartAction(Animator.StringToHash(_viewDescription.PrepareAnimation), _viewDescription.PrepareAnimationIndex, 1f);

            if (_viewDescription.PrepareFxIndex >= 0 && _viewDescription.PrepareFxIndex < Character.CharacterContainer.FxPlaces.Count)
            {
                Character.CharacterContainer.FxPlaces[_viewDescription.PrepareFxIndex].Play();
            }

            if (!string.IsNullOrEmpty(_viewDescription.PrepareSound))
            {
                Character.PlaySound(_viewDescription.PrepareSound);
            }

            if (!string.IsNullOrEmpty(_viewDescription.OverrideTraceId))
            {
                TraceDescription trace = Manager.References.TraceDescriptions[_viewDescription.OverrideTraceIntId];
                Character.SetTemporaryTrace(trace);
            }
        }

        // PORTED_RVA: 0x4614968
        protected override void OnUpdate(double deltaTime)
        {
            if (!string.IsNullOrEmpty(_viewDescription.PrepareToJumpTransitAnimation)
                && !_prepareToJumpTransitAnimationStarted
                && _attackAction.ElapsedTime >= _viewDescription.PrepareToJumpTransitDelay)
            {
                _prepareToJumpTransitAnimationStarted = true;
                Character.CharacterContainer.AnimatorController.StartAction(
                    Animator.StringToHash(_viewDescription.PrepareToJumpTransitAnimation),
                    _viewDescription.PrepareToJumpTransitAnimationIndex,
                    1f);
            }

            if (!_attackAction.JumpStarted)
            {
                return;
            }

            if (!_jumpAnimationStarted && _attackAction.JumpProgress >= _viewDescription.JumpProgressForStartJumpAnimation)
            {
                _jumpAnimationStarted = true;
                Character.CharacterContainer.AnimatorController.StartAction(
                    Animator.StringToHash(_viewDescription.JumpAnimation),
                    _viewDescription.JumpAnimationIndex,
                    1f);
            }

            if (!_finishAnimationStarted && _attackAction.JumpProgress >= _viewDescription.JumpProgressForStartFinishAnimation)
            {
                _finishAnimationStarted = true;
                Character.CharacterContainer.AnimatorController.StartAction(
                    Animator.StringToHash(_viewDescription.FinishAnimation),
                    _viewDescription.FinishAnimationIndex,
                    1f);
            }
        }

        // PORTED_RVA: 0x4614b18
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                Detach();
            }
        }

        // PORTED_RVA: 0x4614d8c
        private void OnComplete(ILocationAction action)
        {
            if (_attackAction.JumpIsSuccessful)
            {
                if (_viewDescription.FinishFxIndex >= 0 && _viewDescription.FinishFxIndex < Character.CharacterContainer.FxPlaces.Count)
                {
                    Character.CharacterContainer.FxPlaces[_viewDescription.FinishFxIndex].Play();
                }

                if (_viewDescription.ShakeCamera)
                {
                    Manager.Player.Context.ModelView.CameraModelView.Shake(new CameraModelView.ShakeParams(_viewDescription.ShakePower));
                }

                if (!string.IsNullOrEmpty(_viewDescription.FinishSound))
                {
                    Character.PlaySound(_viewDescription.FinishSound);
                }
            }

            if (!string.IsNullOrEmpty(_viewDescription.OverrideTraceId))
            {
                Character.RestoreDefaultTrace();
            }

            Detach();
        }

        // PORTED_RVA: 0x46143b0
        private void Attach()
        {
            Action.OnComplete += OnComplete;
            _healthResource.AmountChanged += OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4614bd8
        private void Detach()
        {
            Action.OnComplete -= OnComplete;
            _healthResource.AmountChanged -= OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4614f0c
        protected override void OnDispose()
        {
            Detach();
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
            base.OnDispose();
        }
    }
}
