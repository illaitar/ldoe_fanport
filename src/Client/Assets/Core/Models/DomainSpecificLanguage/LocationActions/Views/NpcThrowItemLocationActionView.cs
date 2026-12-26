// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.NpcThrowItemLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class NpcThrowItemLocationActionView : LocationActionView<NpcThrowItemLocationAction, NpcThrowItemLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private ThrowableItemController _itemController;
        private Transform _throwableItemTransform;
        private IAreaTelegraph _telegraph;
        private LocationObjectController _locationObjectController;
        private float _rotationParam;
        private Quaternion _oldRotation;
        private readonly IResource _healthResource;
        private float? _originalAnimatorSpeed;
        private bool _isFlying;
        private Vector3 _flightStart;
        private Vector3 _flightVelocity;
        private float _flightTime;
        private float _flightElapsed;

        // PORTED_RVA: 0x4639064
        public NpcThrowItemLocationActionView(GameManager manager, BattleController battleController, NpcThrowItemLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.CharacterModel];
            _oldRotation = _characterController.CharacterContainer.Transfrom.rotation;
            _healthResource = _characterController.Model.Stats["health"];
            Attach();
            Start();
        }

        // PORTED_RVA: 0x463926c
        private void Attach()
        {
            Action.OnUpdate += OnUpdate;
            Action.OnReadyToThrow += OnReadyToThrow;
            Action.OnThrowItem += OnThrowItem;
            Action.OnThrowCompleted += RestoreAnimationSpeed;
            Action.OnCancelPreparingToThrow += OnCancelPreparingToThrow;
            Action.ItemGrounded += OnItemGrounded;
            _healthResource.AmountChanged += OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4639978
        private void Detach()
        {
            Action.OnUpdate -= OnUpdate;
            Action.OnReadyToThrow -= OnReadyToThrow;
            Action.OnThrowItem -= OnThrowItem;
            Action.OnThrowCompleted -= RestoreAnimationSpeed;
            Action.OnCancelPreparingToThrow -= OnCancelPreparingToThrow;
            Action.ItemGrounded -= OnItemGrounded;
            _healthResource.AmountChanged -= OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4639c58
        private void DetachAll()
        {
            Detach();
            RestoreAnimationSpeed();
            TryReleaseTelegraph();
            TryReleaseItemController();
        }

        // PORTED_RVA: 0x4639548
        private void Start()
        {
            if (ViewDescription.AnimationSpeed != 1f)
            {
                Animator animator = _characterController.CharacterContainer.AnimatorController.Animator;
                _originalAnimatorSpeed = animator.speed;
                animator.speed *= ViewDescription.AnimationSpeed;
            }

            _itemController = Manager.CacheManager.Take<ThrowableItemController>(CacheType.Object, ViewDescription.PoolItemId);
            _itemController.Init(Manager);
            _throwableItemTransform = _itemController.transform;
            _characterController.CharacterContainer.AnimatorController.SetThrowItem(_itemController);
            _characterController.CharacterContainer.AnimatorController.PrepareToThrowItem();

            if (!ViewDescription.HideTelegraphs)
            {
                _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, ViewDescription.AreaPrefabId);
                if (Action.Description.FollowTargetPoint)
                {
                    _telegraph.Init(BattleController.BattleContext, CalcThrowFullTime(), ViewDescription.Radius, 360f, Action.Description.TargetPoint, Action.CharacterModel);
                }
                else
                {
                    _telegraph.Init(BattleController.BattleContext, Action.CalcTargetPoint(), Vector3.zero, CalcThrowFullTime(), ViewDescription.Radius, 360f);
                }
            }
        }

        // PORTED_RVA: 0x463a004
        private void OnUpdate(double deltaTime)
        {
            if (Action.IsPreparing)
            {
                Quaternion currentRotation = _characterController.CharacterContainer.Transfrom.rotation;
                Vector3 eulerAngles = (currentRotation * Quaternion.Inverse(_oldRotation)).eulerAngles;
                _rotationParam = Mathf.Lerp(_rotationParam, Mathf.Clamp(ConvertAngle(eulerAngles.y), -1f, 1f), Mathf.Clamp01((float)deltaTime * 5f));
                _characterController.CharacterContainer.AnimatorController.SetRotationParameter(_rotationParam);
                _oldRotation = currentRotation;
                _telegraph.SetDuration(CalcThrowFullTime());
            }
            else if (_isFlying)
            {
                Fly((float)deltaTime);
            }
            else
            {
                if (_itemController.transform.position.y < 0f)
                {
                    _itemController.StayOnGround();
                }
                Action.Item.GetProperty<Vector3Property>("position").Value = _throwableItemTransform.position;
            }
        }

        // PORTED_RVA: 0x463a498
        private void OnReadyToThrow()
        {
            if (!Action.CheckSneakThrow())
            {
                _characterController.CharacterContainer.AnimatorController.ThrowItem();
            }
            else
            {
                _characterController.CharacterContainer.AnimatorController.SneakThrowItem();
            }
        }

        // PORTED_RVA: 0x463a4fc
        private void OnThrowItem()
        {
            _telegraph.StopFollow();
            _throwableItemTransform.SetParent(BattleController.LocationController.transform);
            Vector3 startPosition = _throwableItemTransform.position;
            float flightTime = AttackHelper.CalculateFlightTime(startPosition, Action.FinishPosition, 9.81f) / Action.Description.SpeedCoeff;
            Vector3 velocity = AttackHelper.CalculateVelocity(startPosition, Action.FinishPosition, flightTime, 9.81f);
            _itemController.InitializePhysicalController(Action.Item);
            if (!Action.Description.PhysicalFlight)
            {
                _itemController.SetCollidersEnabled(false);
                _itemController.PlayFlightEffects();
                _isFlying = true;
                _flightStart = startPosition;
                _flightVelocity = velocity;
                _flightTime = flightTime;
                _flightElapsed = 0f;
            }
            else
            {
                _itemController.SetVelocity(velocity, true);
            }
            _itemController.PlayStartSfx();
            _locationObjectController = new ComponentsObjectController(_itemController.Container, Action.Item, BattleController.BattleContext);
            _locationObjectController.Init();
            Action.Item.GetProperty<Vector3Property>("position").Value = startPosition;
        }

        // PORTED_RVA: 0x463a374
        private void Fly(float deltaTime)
        {
            _flightElapsed = Mathf.Min(_flightElapsed + deltaTime, _flightTime);
            _throwableItemTransform.position = AttackHelper.CalculateFlightPosition(_flightStart, _flightVelocity, _flightElapsed, 9.81f);
            Action.Item.GetProperty<Vector3Property>("position").Value = _throwableItemTransform.position;
            if (_flightElapsed >= _flightTime)
            {
                _isFlying = false;
                Action.Item.Land();
            }
        }

        // PORTED_RVA: 0x463a834
        private void OnCancelPreparingToThrow()
        {
            _characterController.CharacterContainer.AnimatorController.CancelThrowItem();
        }

        // PORTED_RVA: 0x463a860
        private void OnItemGrounded()
        {
            _itemController.PlayDestroySfx(BattleController.LocationController.DestroySfxPool);
        }

        // PORTED_RVA: 0x463a890
        private void OnHealthAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x463a950
        protected override void OnActionComplete(ILocationAction action)
        {
            DetachAll();
            _characterController.CharacterContainer.AnimatorController.StopActionStance();
        }

        // PORTED_RVA: 0x463a354
        private static float ConvertAngle(float angle)
        {
            return angle >= 180f ? angle - 360f : angle;
        }

        // PORTED_RVA: 0x4639f24
        private float CalcThrowFullTime()
        {
            Vector3 startPosition = _throwableItemTransform.position;
            Vector3 targetPosition = Action.CalcTargetPoint();
            float flightTime = AttackHelper.CalculateFlightTime(startPosition, targetPosition, 9.81f);
            return Action.Description.PrepareThrowTime + Action.CurrentTimeToThrowRelease + flightTime / Action.Description.SpeedCoeff;
        }

        // PORTED_RVA: 0x4639c80
        private void RestoreAnimationSpeed()
        {
            if (_originalAnimatorSpeed.HasValue)
            {
                Animator animator = _characterController.CharacterContainer.AnimatorController.Animator;
                if (animator != null)
                {
                    animator.speed = _originalAnimatorSpeed.Value;
                }
                _originalAnimatorSpeed = null;
            }
        }

        // PORTED_RVA: 0x4639d5c
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x4639e18
        private void TryReleaseItemController()
        {
            if (_itemController != null)
            {
                _itemController.gameObject.SetSafeActive(true);
                if (!Action.Description.PhysicalFlight)
                {
                    _itemController.SetCollidersEnabled(true);
                }
                _itemController.Dispose();
                Manager.CacheManager.Release(_itemController);
                _itemController = null;
            }
        }

        // PORTED_RVA: 0x463a988
        protected override void OnDispose()
        {
            DetachAll();
            _locationObjectController?.Dispose();
            base.OnDispose();
        }
    }
}
