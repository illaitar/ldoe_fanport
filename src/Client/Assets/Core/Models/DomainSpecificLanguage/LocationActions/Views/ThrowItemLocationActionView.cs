// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ThrowItemLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Assets.Core.Models.LocationActions.Views.ViewDescriptions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ThrowItemLocationActionView : LocationActionView<ThrowItemLocationAction, ThrowItemLocationActionViewDescription>
    {
        protected readonly Vector3 _dpadDirection;
        protected readonly float _dpadSpeed;
        private readonly DpadModelView _dpadModelView;
        private readonly CharacterController _characterController;
        private ThrowableItemController _itemController;
        private LocationObjectController _locationObjectController;
        private Transform _throwableItemTransform;
        private float _throwLayerWeight;

        // PORTED_RVA: 0x46561b8
        public ThrowItemLocationActionView(GameManager manager, BattleController battleController, ThrowItemLocationAction action)
            : base(manager, battleController, action)
        {
            _dpadModelView = battleController.BattleContext.ManagerModelView.GetQuickButtonDpadModelView(action.Description.Slot);
            _dpadDirection = _dpadModelView.Direction;
            _dpadSpeed = _dpadModelView.Speed;
            _characterController = battleController.Characters[Action.CharacterModel];
            OnStart();
        }

        // PORTED_RVA: 0x46564a4
        private void Attach()
        {
            Action.OnUpdate += OnUpdate;
            Action.OnThrowItem += OnThrowItem;
            Action.OnUpdatePosition += OnUpdatePosition;
            Action.OnTotalThrowTimeExpired += OnTotalThrowTimeExpired;
            Action.OnObjectDrawn += OnDrawn;
            Action.Item.OnItemGrounded += OnObjectGrounded;
            if (!Action.IsReadyToThrow)
            {
                Action.OnReadyToThrow += OnReadyToThrow;
            }
        }

        // PORTED_RVA: 0x4656348
        private void OnStart()
        {
            _itemController = _characterController.CharacterContainer.AnimatorController.ThrowableItem;
            _throwableItemTransform = _itemController.Container.transform;
            _locationObjectController = new ComponentsObjectController(_itemController.Container, Action.Item, BattleController.BattleContext);
            _locationObjectController.Init();
            if (Action.IsReadyToSneakThrow)
            {
                _characterController.CharacterContainer.AnimatorController.SneakThrowItem();
            }
            else if (Action.IsReadyToThrow)
            {
                PlayThrowItem();
            }
            OnUpdatePosition();
            Attach();
        }

        // PORTED_RVA: 0x4656740
        private void PlayThrowItem()
        {
            string throwSound = Action.InventoryStackDescription.ThrowData.ThrowSound;
            _throwLayerWeight = _characterController.CharacterContainer.AnimatorController.GetThrowingLayerWeight();
            _characterController.CharacterContainer.AnimatorController.ThrowItem();
            if (!string.IsNullOrEmpty(throwSound))
            {
                Manager.SoundManager.PlaySound(throwSound, _throwableItemTransform, true);
            }
        }

        // PORTED_RVA: 0x46568a8
        private void OnObjectGrounded(ThrowableItem _)
        {
            string groundedSound = Action.InventoryStackDescription.ThrowData.GroundedSound;
            if (!string.IsNullOrEmpty(groundedSound))
            {
                Manager.SoundManager.PlaySound(groundedSound, _throwableItemTransform, true);
            }
        }

        // PORTED_RVA: 0x4656924
        private void OnReadyToThrow()
        {
            Action.OnReadyToThrow -= OnReadyToThrow;
            PlayThrowItem();
        }

        // PORTED_RVA: 0x46569bc
        private void OnDrawn()
        {
            if (_itemController.gameObject.activeSelf)
            {
                _itemController.gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x46569e4
        private void OnThrowItem()
        {
            Vector3 velocity = GetVelocity();
            _itemController.gameObject.transform.SetParent(BattleController.LocationController.transform);
            _itemController.InitializePhysicalController(Action.Item);
            _itemController.SetVelocity(velocity, true);
            _dpadModelView.Reset();
        }

        // PORTED_RVA: 0x4656abc
        protected virtual Vector3 GetVelocity()
        {
            ThrowDataDescription throwData = Action.InventoryStackDescription.ThrowData;
            if (_dpadSpeed >= 0.1f)
            {
                float tan = Mathf.Tan(throwData.ThrowAngle * Mathf.Deg2Rad);
                float speed = Mathf.Lerp(throwData.ThrowMinDistance, throwData.ThrowMaxDistance, _dpadSpeed);
                Vector3 velocity = _dpadDirection * speed;
                velocity.y = velocity.magnitude * tan;
                return velocity;
            }

            CharacterModel targetModel = (CharacterModel)Action.Target;
            Vector3 targetPos = targetModel.GetProperty<Vector3Property>("position").Value;
            float targetSpeed = targetModel.GetSpeed();
            Vector3 ownerPos = Action.CharacterModel.Position;
            Vector3 spawnPos = _characterController.CharacterContainer.AnimatorController.RightPalmTransform.position;
            Vector3 delta = targetPos - spawnPos;
            float dist = delta.magnitude;

            if (targetSpeed > 0f && ViewDescription.PredictedAvatars.Contains(targetModel.AvatarDescription.Id) && dist > ViewDescription.MinPredictionDistance)
            {
                Vector3 targetViewPos = BattleController.Characters[targetModel].CharacterContainer.AnimatorController.SpineTransform.position;
                float angle = Vector3.Angle(targetPos - ownerPos, targetViewPos + Vector3.up * 2f - ownerPos);
                Vector3 toTarget = targetPos - ownerPos;
                float predictedDist = toTarget.magnitude - targetSpeed * ViewDescription.PredictionTime;
                Vector3 predictedTarget = ownerPos + toTarget.normalized * predictedDist;
                Vector3 predictedDelta = predictedTarget - spawnPos;
                Vector3 velocity = predictedDelta.normalized * (predictedDelta.magnitude + ViewDescription.AimOffset);
                velocity.y = velocity.magnitude * Mathf.Tan(angle * Mathf.Deg2Rad);
                return velocity;
            }

            if (dist > throwData.ThrowMaxDistance)
            {
                delta = delta.normalized * throwData.ThrowMaxDistance;
            }

            delta.y = delta.magnitude * Mathf.Tan(throwData.SneakThrowAngle * Mathf.Deg2Rad);
            return delta;
        }

        // PORTED_RVA: 0x46573bc
        private void OnUpdate(double deltaTime)
        {
            if (_itemController.transform.position.y < 0f)
            {
                _itemController.StayOnGround();
            }

            if (Action.IsReadyToThrow && !Action.IsTotalThrowTimeExpired)
            {
                _throwLayerWeight = Mathf.Lerp(_throwLayerWeight, 0f, (float)deltaTime * 5f);
                _characterController.CharacterContainer.AnimatorController.SetThrowingLayerWeight(_throwLayerWeight);
            }
        }

        // PORTED_RVA: 0x4656800
        private void OnUpdatePosition()
        {
            Action.Item.GetProperty<Vector3Property>("position").Value = _itemController.transform.position;
        }

        // PORTED_RVA: 0x4657488
        private void OnTotalThrowTimeExpired()
        {
            _characterController.CharacterContainer.AnimatorController.SetThrowingLayerWeight(0f);
            _characterController.CharacterContainer.AnimatorController.StopActionStance();
        }

        // PORTED_RVA: 0x46574e0
        private void Detach()
        {
            if (_locationObjectController != null)
            {
                _locationObjectController.Dispose();
            }
            Action.OnUpdate -= OnUpdate;
            Action.OnReadyToThrow -= OnReadyToThrow;
            Action.OnThrowItem -= OnThrowItem;
            Action.OnUpdatePosition -= OnUpdatePosition;
            Action.OnTotalThrowTimeExpired -= OnTotalThrowTimeExpired;
            Action.Item.OnItemGrounded -= OnObjectGrounded;
            Action.OnObjectDrawn -= OnDrawn;
        }

        // PORTED_RVA: 0x4657774
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
            _itemController.gameObject.SetSafeActive(true);
            _itemController.Dispose();
            Manager.CacheManager.Release(_itemController);
        }

        // PORTED_RVA: 0x46577d4
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }
    }
}
