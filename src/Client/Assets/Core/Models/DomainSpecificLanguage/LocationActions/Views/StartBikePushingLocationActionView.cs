// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.StartBikePushingLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AnimationViews;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class StartBikePushingLocationActionView : LocationActionView<StartBikePushingLocationAction, BikeLocationActionViewDescription>
    {
        private readonly CharacterController _driverCharacterController;
        private readonly MotorcycleDynamicParameters _dynamicParameters;
        private readonly DynamicTransportContainer _dynamicMotorcycleContainer;
        private LocationActionTriggerSequence _triggers;
        private double _elapsedTime;
        private float _lerpWheelAngle;
        private bool _leftWheelToZero;
        private AnimationCurve _grabWheelCurve;
        private double _grabTime;
        private readonly GeneralTransportController _transportController;

        // PORTED_RVA: 0x464fbe4
        public StartBikePushingLocationActionView(GameManager manager, BattleController battleController, StartBikePushingLocationAction action) : base(manager, battleController, action)
        {
            _driverCharacterController = battleController.Characters[action.Character];
            _transportController = battleController.LocationController.ObjectsCollection.LocationTransports[action.TransportModel];
            _transportController.MakeDynamicTransport(_driverCharacterController.CharacterContainer.Transfrom.parent);
            _dynamicMotorcycleContainer = _transportController.DynamicTransportContainer;
            _dynamicParameters = (MotorcycleDynamicParameters)action.TransportModel.DynamicParameters;
            GetOnBike();
            SetCharacterStatic();
            _driverCharacterController.CharacterContainer.Transfrom.localPosition = Vector3.zero;
            action.OnDelayCompleted += OnDelayCompleted;
            _driverCharacterController.IsCinematic = true;
            action.OnUpdate += OnUpdate;
            _lerpWheelAngle = ViewDescription.StartWheelAngle;
            _dynamicParameters.SetParameters(_lerpWheelAngle, 0f, 3000f);
            _dynamicMotorcycleContainer.Rigidbody.linearDamping = 100f;
            _dynamicMotorcycleContainer.Rigidbody.angularDamping = 100f;
            _transportController.DynamicTransport.AnimationController.BackfireEnable(false);
            _grabWheelCurve = manager.References.CurveReferences.GetByKey("GrabBikeWheelCentring");
        }

        // PORTED_RVA: 0x46500a8
        private void SetCharacterStatic()
        {
            _driverCharacterController.CharacterContainer.SetCharacterMoveActive(false);
            if (_driverCharacterController.CharacterContainer.DecorPhysicsCollider != null)
            {
                _driverCharacterController.CharacterContainer.DecorPhysicsCollider.enabled = false;
            }
            _driverCharacterController.UseTargetChecker.SetActiveVisual(false);
            _driverCharacterController.UseTargetChecker.SetEnabled(false);
            _driverCharacterController.CharacterContainer.AnimatorController.ActivateWeapon(false);
            foreach (Rigidbody rb in _driverCharacterController.CharacterContainer.AnimatorController.Ragdoll)
            {
                rb.isKinematic = true;
            }
        }

        // PORTED_RVA: 0x4650068
        private void GetOnBike()
        {
            _driverCharacterController.CharacterContainer.AnimatorController.PushBike();
            AttachCharacter();
            StartTriggers();
        }

        // PORTED_RVA: 0x4650304
        private void AttachCharacter()
        {
            _driverCharacterController.CharacterContainer.Transfrom.SetParent(_dynamicMotorcycleContainer.LeftDriverPlace, false);
            _driverCharacterController.CharacterContainer.Transfrom.rotation = _dynamicMotorcycleContainer.Transform.rotation;
        }

        // PORTED_RVA: 0x4650380
        private void StartSequence()
        {
            StartTriggers();
        }

        // PORTED_RVA: 0x4650384
        private void StartTriggers()
        {
            SetHandsIk();
            _triggers = new LocationActionTriggerSequence();
            _triggers.Add(ViewDescription.WheelCentringTime, CentringWheel);
        }

        // PORTED_RVA: 0x4650474
        private void SetHandsIk()
        {
            _driverCharacterController.CharacterContainer.AnimatorController.SetLeftHandTransformIK(_dynamicMotorcycleContainer.LeftHandTarget, _dynamicMotorcycleContainer.LeftHandTargetF);
            _driverCharacterController.CharacterContainer.AnimatorController.SetRightHandTransformIK(_dynamicMotorcycleContainer.RightHandPushTarget, _dynamicMotorcycleContainer.RightHandPushTarget);
        }

        // PORTED_RVA: 0x46504e8
        private void CentringWheel()
        {
            _leftWheelToZero = true;
            _grabTime = _elapsedTime;
        }

        // PORTED_RVA: 0x46504fc
        private void OnUpdate(double delta)
        {
            _triggers.Update((float)delta);
            if (_leftWheelToZero)
            {
                WheelCentring();
            }
            _elapsedTime += delta;
        }

        // PORTED_RVA: 0x465054c
        private void WheelCentring()
        {
            double duration = Action.Description.Duration;
            double remaining = duration - _grabTime;
            float t = Mathf.Clamp01(_grabWheelCurve.Evaluate((float)((remaining - (duration - _elapsedTime)) / remaining)));
            _dynamicParameters.SetParameters(Mathf.Lerp(0f, _lerpWheelAngle, t), 0f, 3000f);
        }

        // PORTED_RVA: 0x4650614
        private void OnDelayCompleted()
        {
        }

        // PORTED_RVA: 0x4650618
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x465061c
        protected override void OnDispose()
        {
            base.OnDispose();
            _dynamicMotorcycleContainer.Rigidbody.linearDamping = 0f;
            _dynamicMotorcycleContainer.Rigidbody.angularDamping = 0f;
            Action.OnUpdate -= OnUpdate;
            Action.OnDelayCompleted -= OnDelayCompleted;
        }
    }
}
