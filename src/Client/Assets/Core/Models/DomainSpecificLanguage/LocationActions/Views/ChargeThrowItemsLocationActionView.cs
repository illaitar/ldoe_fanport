// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ChargeThrowItemsLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ChargeThrowItemsLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private readonly ChargeThrowItemsLocationAction _chargeAction;
        private readonly ChargeThrowItemsLocationActionViewDescription _viewDescription;
        private readonly IResource _healthResource;
        private readonly Dictionary<ChargeThrowItem, ThrowableItemController> _throwableItemControllers = new Dictionary<ChargeThrowItem, ThrowableItemController>();
        private readonly Dictionary<ChargeThrowItem, IAreaTelegraph> _projectileTelegraphs = new Dictionary<ChargeThrowItem, IAreaTelegraph>();
        private readonly List<LocationObjectController> _locationObjectControllers = new List<LocationObjectController>();
        private IAreaTelegraph _chargeTelegraph;

        // PORTED_RVA: 0x45f5f10
        public ChargeThrowItemsLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _chargeAction = (ChargeThrowItemsLocationAction)action;
            _viewDescription = (ChargeThrowItemsLocationActionViewDescription)ViewDescription;
            _healthResource = Character.Model.Stats["health"];
            Attach();
        }

        // PORTED_RVA: 0x45f623c
        private void Attach()
        {
            _chargeAction.OnChargeStarted += OnChargeStarted;
            _chargeAction.OnStaggerStarted += OnStaggerStarted;
            _chargeAction.ThrowItemReleased += OnThrowItemReleased;
            _chargeAction.ThrowItemCancelled += OnThrowItemCancelled;
            _chargeAction.ItemGrounded += OnItemGrounded;
            _healthResource.AmountChanged += OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x45f64bc
        private void Detach()
        {
            _chargeAction.OnChargeStarted -= OnChargeStarted;
            _chargeAction.OnStaggerStarted -= OnStaggerStarted;
            _chargeAction.ThrowItemReleased -= OnThrowItemReleased;
            _chargeAction.ThrowItemCancelled -= OnThrowItemCancelled;
            _chargeAction.ItemGrounded -= OnItemGrounded;
            _healthResource.AmountChanged -= OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x45f6740
        protected override void OnStart()
        {
            CreateThrowableItemControllers();
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }

            if (!_viewDescription.HideProjectileTelegraphs)
            {
                InitProjectileTelegraphs();
            }

            if (!string.IsNullOrEmpty(_viewDescription.ChargeAnimation))
            {
                Character.CharacterContainer.AnimatorController.StartAction(Animator.StringToHash(_viewDescription.ChargeAnimation), _viewDescription.ChargeAnimationIndex, 1f);
            }

            Manager.SoundManager.PlaySound(_viewDescription.AttackSound, Character.CharacterContainer.Transfrom);
        }

        // PORTED_RVA: 0x45f6834
        private void CreateThrowableItemControllers()
        {
            List<List<Collider>> colliderGroups = new List<List<Collider>>(_throwableItemControllers.Count);
            foreach (ChargeThrowItem item in _chargeAction.ThrowItems)
            {
                ThrowableItemController controller = Manager.CacheManager.Take<ThrowableItemController>(CacheType.Object, item.PoolItemId);
                controller.Init(Manager);
                controller.gameObject.SetSafeActive(false);
                _throwableItemControllers.Add(item, controller);
                List<Collider> colliders = AttackHelper.CollectNonTriggerColliders(controller);
                foreach (List<Collider> otherColliders in colliderGroups)
                {
                    for (int i = 0; i < colliders.Count; i++)
                    {
                        for (int j = 0; j < otherColliders.Count; j++)
                        {
                            Physics.IgnoreCollision(colliders[i], otherColliders[j], true);
                        }
                    }
                }

                colliderGroups.Add(colliders);
            }
        }

        // PORTED_RVA: 0x45f6f20
        public void InitTelegraph()
        {
            _chargeTelegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, ViewDescription.AreaPrefabId);
            _chargeTelegraph.Init(
                BattleController.BattleContext,
                Character.Model.Position,
                Character.Model.Rotation,
                _chargeAction.Description.FxTime,
                new Vector2(_chargeAction.Description.Radius * 2f, _viewDescription.TelegraphLenght));
            _chargeTelegraph.SetFollowRotation(Character.Model);
        }

        // PORTED_RVA: 0x45f7188
        private void InitProjectileTelegraphs()
        {
            foreach (ChargeThrowItem item in _chargeAction.ThrowItems)
            {
                IAreaTelegraph telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, _viewDescription.ProjectileAreaPrefabId);
                telegraph.Init(
                    BattleController.BattleContext,
                    item.TargetPosition,
                    Vector3.zero,
                    item.TelegraphDuration,
                    _viewDescription.ProjectileRadius,
                    360f);
                _projectileTelegraphs.Add(item, telegraph);
            }
        }

        // PORTED_RVA: 0x45f762c
        private void OnChargeStarted()
        {
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
            if (!string.IsNullOrEmpty(_viewDescription.OverrideTraceId))
            {
                Character.SetTemporaryTrace(Manager.References.TraceDescriptions[_viewDescription.OverrideTraceIntId]);
            }
        }

        // PORTED_RVA: 0x45f77cc
        private void OnStaggerStarted()
        {
            TryReleaseChargeTelegraph();
            Manager.SoundManager.PlaySound(_viewDescription.CastSound, Character.CharacterContainer.Transfrom);
            Character.CharacterContainer.AnimatorController.StartAction(Animator.StringToHash(_viewDescription.StopAnimation), _viewDescription.StopAnimationIndex, 1f);
            if (_viewDescription.ShakeCamera)
            {
                Manager.ModelView.CameraModelView.Shake(new CameraModelView.ShakeParams(_viewDescription.ShakePower));
            }
        }

        // PORTED_RVA: 0x45f799c
        private void OnThrowItemReleased(ChargeThrowItem throwItem)
        {
            if (!_throwableItemControllers.TryGetValue(throwItem, out ThrowableItemController controller))
            {
                return;
            }

            Vector3 startPos = _chargeAction.GetThrowStartPosition(throwItem);
            Vector3 velocity = AttackHelper.CalculateVelocity(startPos, throwItem.TargetPosition, throwItem.FlightTime);
            controller.gameObject.SetSafeActive(true);
            controller.SetParentPositionRotation(BattleController.LocationController.CachedTransform, startPos, Quaternion.LookRotation(velocity.normalized, Vector3.up));
            controller.InitializePhysicalController(throwItem.Item);
            controller.SetVelocity(velocity, true);
            controller.PlayStartSfx();
            if (!string.IsNullOrEmpty(_viewDescription.ThrowSound))
            {
                Manager.SoundManager.PlaySound(_viewDescription.ThrowSound, controller.Container.transform, true);
            }

            ComponentsObjectController objectController = new ComponentsObjectController(controller.Container, throwItem.Item, BattleController.BattleContext);
            objectController.Init();
            _locationObjectControllers.Add(objectController);
            throwItem.Item.GetProperty<Vector3Property>("position").Value = startPos;
        }

        // PORTED_RVA: 0x45f7dec
        private void OnThrowItemCancelled(ChargeThrowItem throwItem)
        {
            TryReleaseProjectileTelegraph(throwItem);
            TryReleaseThrowableItemController(throwItem);
        }

        // PORTED_RVA: 0x45f8008
        protected override void OnUpdate(double deltaTime)
        {
            base.OnUpdate(deltaTime);
            UpdateItemsPositions();
        }

        // PORTED_RVA: 0x45f8024
        private void UpdateItemsPositions()
        {
            foreach (KeyValuePair<ChargeThrowItem, ThrowableItemController> pair in _throwableItemControllers)
            {
                if (pair.Key.IsReleased)
                {
                    pair.Key.Item.GetProperty<Vector3Property>("position").Value = pair.Value.transform.position;
                }
            }
        }

        // PORTED_RVA: 0x45f822c
        private void OnItemGrounded(ChargeThrowItem throwItem)
        {
            TryReleaseProjectileTelegraph(throwItem);
            if (!_throwableItemControllers.TryGetValue(throwItem, out ThrowableItemController controller))
            {
                return;
            }

            controller.FreezePosition();
            throwItem.Item.GetProperty<Vector3Property>("position").Value = controller.transform.position;
            if (!string.IsNullOrEmpty(_viewDescription.CollisionSound))
            {
                Manager.SoundManager.PlaySound(_viewDescription.CollisionSound, controller.Container.transform.position, true, 0f);
            }

            controller.PlayDestroySfx(BattleController.LocationController.DestroySfxPool);
            TryReleaseThrowableItemController(throwItem);
        }

        // PORTED_RVA: 0x45f83d4
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x45f84bc
        protected override void OnActionComplete(ILocationAction action)
        {
            base.OnActionComplete(action);
            RestoreTrace();
            DetachAll();
        }

        // PORTED_RVA: 0x45f8494
        private void DetachAll()
        {
            Detach();
            TryReleaseChargeTelegraph();
            TryReleaseProjectileTelegraphs();
            TryReleaseThrowableItemControllers();
        }

        // PORTED_RVA: 0x45f78e0
        private void TryReleaseChargeTelegraph()
        {
            if (_chargeTelegraph != null)
            {
                _chargeTelegraph.Dispose();
                _chargeTelegraph = null;
            }
        }

        // PORTED_RVA: 0x45f7e14
        private void TryReleaseProjectileTelegraph(ChargeThrowItem throwItem)
        {
            if (_projectileTelegraphs.TryGetValue(throwItem, out IAreaTelegraph telegraph))
            {
                _projectileTelegraphs.Remove(throwItem);
                telegraph.Dispose();
            }
        }

        // PORTED_RVA: 0x45f8520
        private void TryReleaseProjectileTelegraphs()
        {
            foreach (IAreaTelegraph telegraph in _projectileTelegraphs.Values)
            {
                telegraph.Dispose();
            }

            _projectileTelegraphs.Clear();
        }

        // PORTED_RVA: 0x45f7f24
        private void TryReleaseThrowableItemController(ChargeThrowItem throwItem)
        {
            if (_throwableItemControllers.TryGetValue(throwItem, out ThrowableItemController controller))
            {
                _throwableItemControllers.Remove(throwItem);
                controller.gameObject.SetSafeActive(true);
                controller.Dispose();
                Manager.CacheManager.Release(controller);
            }
        }

        // PORTED_RVA: 0x45f870c
        private void TryReleaseThrowableItemControllers()
        {
            foreach (ThrowableItemController controller in _throwableItemControllers.Values)
            {
                controller.gameObject.SetSafeActive(true);
                controller.Dispose();
                Manager.CacheManager.Release(controller);
            }

            _throwableItemControllers.Clear();
        }

        // PORTED_RVA: 0x45f84e0
        private void RestoreTrace()
        {
            if (!string.IsNullOrEmpty(_viewDescription.OverrideTraceId))
            {
                Character.RestoreDefaultTrace();
            }
        }

        // PORTED_RVA: 0x45f88e4
        protected override void OnDispose()
        {
            RestoreTrace();
            DetachAll();
            foreach (LocationObjectController controller in _locationObjectControllers)
            {
                controller.Dispose();
            }

            _locationObjectControllers.Clear();
            base.OnDispose();
        }
    }
}
