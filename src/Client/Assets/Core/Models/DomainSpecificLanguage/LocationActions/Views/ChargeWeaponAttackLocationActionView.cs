// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ChargeWeaponAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ChargeWeaponAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private readonly ChargeWeaponAttackLocationAction _chargeAttackAction;
        private readonly ChargeWeaponAttackLocationActionViewDescription _viewDescription;
        private IAreaTelegraph _telegraph;
        private IResource _healthResource;

        // PORTED_RVA: 0x45f8a70
        public ChargeWeaponAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _chargeAttackAction = (ChargeWeaponAttackLocationAction)action;
            _viewDescription = (ChargeWeaponAttackLocationActionViewDescription)ViewDescription;
            _chargeAttackAction.OnStartAttack += OnStartAttack;
            Action.OnComplete += OnComplete;
        }

        // PORTED_RVA: 0x45f8d18
        private void OnStartAttack()
        {
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
            if (!string.IsNullOrEmpty(_viewDescription.OverrideTraceId))
            {
                Character.SetTemporaryTrace(Manager.References.TraceDescriptions[_viewDescription.OverrideTraceIntId]);
            }
        }

        // PORTED_RVA: 0x45f8eb8
        protected override void OnStart()
        {
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }

            _healthResource = Character.Model.Stats["health"];
            _healthResource.AmountChanged += OnHealthAmountChanged;
            Character.CharacterContainer.AnimatorController.StartAction(Animator.StringToHash("ActionRage"), 1, 1f);
            Manager.SoundManager.PlaySound(_viewDescription.AttackSound, Character.CharacterContainer.Transfrom);
        }

        // PORTED_RVA: 0x45f9358
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x45f9644
        private void OnComplete(ILocationAction action)
        {
            if (_chargeAttackAction.IsMovementInterruptedByObstacle)
            {
                Manager.SoundManager.PlaySound(_viewDescription.CastSound, Character.CharacterContainer.Transfrom);
                Character.CharacterContainer.AnimatorController.StartAction(Animator.StringToHash(_viewDescription.StopAnimation), _viewDescription.StopAnimationIndex, 1f);
                if (Character.CharacterContainer.DeathSplashSfx != null)
                {
                    Character.CharacterContainer.DeathSplashSfx.Play();
                }

                if (_viewDescription.ShakeCamera)
                {
                    Manager.ModelView.CameraModelView.Shake(new CameraModelView.ShakeParams(_viewDescription.ShakePower));
                }
            }

            if (!string.IsNullOrEmpty(_viewDescription.OverrideTraceId))
            {
                Character.RestoreDefaultTrace();
            }

            DetachAll();
        }

        // PORTED_RVA: 0x45f9418
        private void DetachAll()
        {
            TryReleaseTelegraph();
            _chargeAttackAction.OnStartAttack -= OnStartAttack;
            Action.OnComplete -= OnComplete;
            _healthResource.AmountChanged -= OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x45f9828
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x45f98e4
        protected override void OnDispose()
        {
            base.OnDispose();
            DetachAll();
        }

        // PORTED_RVA: 0x45f90f0
        public void InitTelegraph()
        {
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, ViewDescription.AreaPrefabId);
            _telegraph.Init(
                BattleController.BattleContext,
                Character.Model.Position,
                Character.Model.Rotation,
                _chargeAttackAction.Description.FxTime,
                new Vector2(_chargeAttackAction.Description.Radius * 2f, _viewDescription.TelegraphLenght));
            _telegraph.SetFollowRotation(Character.Model);
        }
    }
}
