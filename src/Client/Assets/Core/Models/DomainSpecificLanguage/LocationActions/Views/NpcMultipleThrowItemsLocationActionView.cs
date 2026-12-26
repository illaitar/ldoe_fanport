// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.NpcMultipleThrowItemsLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;
using Object = UnityEngine.Object;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class NpcMultipleThrowItemsLocationActionView : LocationActionView<NpcMultipleThrowItemsLocationAction, NpcMultipleThrowItemsLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private readonly IResource _healthResource;
        private Dictionary<ThrowableItem, ThrowableItemController> _throwableItemControllers;
        private List<IAreaTelegraph> _telegraphs;
        private List<LocationObjectController> _locationObjectControllers;
        private GameObject _effect;

        // PORTED_RVA: 0x4636f20
        public NpcMultipleThrowItemsLocationActionView(GameManager manager, BattleController battleController, NpcMultipleThrowItemsLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.CharacterModel];
            _healthResource = _characterController.Model.Stats["health"];
        }

        // PORTED_RVA: 0x46370f0
        protected override void OnInit()
        {
            _throwableItemControllers = new Dictionary<ThrowableItem, ThrowableItemController>(Action.ThrowableItems.Count);
            foreach (KeyValuePair<ThrowableItem, ValueTuple<Vector3, string>> pair in Action.ThrowableItems)
            {
                ThrowableItemController controller = Manager.CacheManager.Take<ThrowableItemController>(CacheType.Object, pair.Value.Item2);
                controller.Init(Manager);
                _throwableItemControllers.Add(pair.Key, controller);
            }

            if (!ViewDescription.HideTelegraphs)
            {
                _telegraphs = new List<IAreaTelegraph>(Action.ThrowableItems.Count);
                foreach (KeyValuePair<ThrowableItem, ValueTuple<Vector3, string>> pair in Action.ThrowableItems)
                {
                    IAreaTelegraph telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, ViewDescription.AreaPrefabId);
                    telegraph.Init(BattleController.BattleContext, pair.Value.Item1, Vector3.zero, CalcThrowFullTime(pair.Key), Action.Description.Radius, 360f);
                }
            }

            if (!string.IsNullOrEmpty(ViewDescription.Animation))
            {
                _characterController.CharacterContainer.AnimatorController.StartAction(Animator.StringToHash(ViewDescription.Animation), ViewDescription.AnimationIndex, 1f);
            }

            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.EffectPath);
            _effect = Object.Instantiate(prefab, _characterController.transform);
            Attach();
        }

        // PORTED_RVA: 0x46378d8
        private void Attach()
        {
            Action.OnUpdate += OnUpdate;
            Action.OnReadyToThrow += OnReadyToThrow;
            Action.ItemGrounded += OnItemGrounded;
            _healthResource.AmountChanged += OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4637af0
        private void Detach()
        {
            Action.OnUpdate -= OnUpdate;
            Action.OnReadyToThrow -= OnReadyToThrow;
            Action.ItemGrounded -= OnItemGrounded;
            _healthResource.AmountChanged -= OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4637d0c
        private void DetachAll()
        {
            Detach();
            TryReleaseTelegraphs();
            TryReleaseItemControllers();
            TryReleaseEffect();
        }

        // PORTED_RVA: 0x46381ac
        private void OnUpdate(double deltaTime)
        {
            if (!Action.IsPreparing)
            {
                UpdateItemsPositions();
            }
        }

        // PORTED_RVA: 0x46381e0
        private void UpdateItemsPositions()
        {
            foreach (KeyValuePair<ThrowableItem, ThrowableItemController> pair in _throwableItemControllers)
            {
                ThrowableItem item = pair.Key;
                ThrowableItemController controller = pair.Value;
                if (controller.transform.position.y < 0f)
                {
                    controller.StayOnGround();
                }
                item.GetProperty<Vector3Property>("position").Value = controller.transform.position;
            }
        }

        // PORTED_RVA: 0x46377fc
        private float CalcThrowFullTime(ThrowableItem item)
        {
            Vector3 startPosition = Action.GetStartPosition();
            Vector3 finishPosition = Action.ThrowableItems[item].Item1;
            return Action.Description.PrepareThrowTime + Action.CalcFlightTime(startPosition, finishPosition);
        }

        // PORTED_RVA: 0x4638414
        private void OnReadyToThrow()
        {
            _locationObjectControllers = new List<LocationObjectController>(_throwableItemControllers.Count);
            List<List<Collider>> allColliders = new List<List<Collider>>(_throwableItemControllers.Count);
            foreach (KeyValuePair<ThrowableItem, ThrowableItemController> pair in _throwableItemControllers)
            {
                ThrowableItem item = pair.Key;
                ThrowableItemController controller = pair.Value;
                Vector3 startPosition = Action.GetStartPosition();
                Vector3 finishPosition = Action.ThrowableItems[item].Item1;
                float flightTime = Action.CalcFlightTime(startPosition, finishPosition);
                Vector3 velocity = AttackHelper.CalculateVelocity(startPosition, finishPosition, flightTime, 9.81f);
                controller.SetParentPositionRotation(BattleController.LocationController.CachedTransform, startPosition, Quaternion.LookRotation(velocity.normalized));
                controller.InitializePhysicalController(item);
                List<Collider> itemColliders = AttackHelper.CollectNonTriggerColliders(controller);
                foreach (List<Collider> existingColliders in allColliders)
                {
                    for (int i = 0; i < itemColliders.Count; i++)
                    {
                        for (int j = 0; j < existingColliders.Count; j++)
                        {
                            Physics.IgnoreCollision(itemColliders[i], existingColliders[j], true);
                        }
                    }
                }
                allColliders.Add(itemColliders);
                controller.SetVelocity(velocity, true);
                controller.PlayStartSfx();
                LocationObjectController locationObjectController = new ComponentsObjectController(controller.Container, item, BattleController.BattleContext);
                locationObjectController.Init();
                _locationObjectControllers.Add(locationObjectController);
                item.GetProperty<Vector3Property>("position").Value = startPosition;
            }
        }

        // PORTED_RVA: 0x4638d80
        private void OnItemGrounded(ThrowableItem item)
        {
            ThrowableItemController controller = _throwableItemControllers[item];
            _throwableItemControllers.Remove(item);
            controller.PlayDestroySfx(BattleController.LocationController.DestroySfxPool);
            controller.DestroyProjectileAfterDelay(Manager.CacheManager);
        }

        // PORTED_RVA: 0x4638e44
        private void OnHealthAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x4638f04
        protected override void OnActionComplete(ILocationAction action)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x4637d34
        private void TryReleaseTelegraphs()
        {
            if (_telegraphs != null)
            {
                foreach (IAreaTelegraph telegraph in _telegraphs)
                {
                    telegraph.Dispose();
                }
                _telegraphs.Clear();
                _telegraphs = null;
            }
        }

        // PORTED_RVA: 0x4637f1c
        private void TryReleaseItemControllers()
        {
            if (_throwableItemControllers != null)
            {
                foreach (ThrowableItemController controller in _throwableItemControllers.Values)
                {
                    controller.gameObject.SetSafeActive(true);
                    controller.Dispose();
                    Manager.CacheManager.Release(controller);
                }
                _throwableItemControllers.Clear();
                _throwableItemControllers = null;
            }
        }

        // PORTED_RVA: 0x463810c
        private void TryReleaseEffect()
        {
            if (_effect != null)
            {
                Object.Destroy(_effect);
                _effect = null;
            }
        }

        // PORTED_RVA: 0x4638f08
        protected override void OnDispose()
        {
            DetachAll();
            if (_locationObjectControllers != null)
            {
                foreach (LocationObjectController controller in _locationObjectControllers)
                {
                    controller.Dispose();
                }
            }
            base.OnDispose();
        }
    }
}
