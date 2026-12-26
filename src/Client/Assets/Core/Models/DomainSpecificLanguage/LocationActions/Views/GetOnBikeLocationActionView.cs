// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.GetOnBikeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class GetOnBikeLocationActionView : LocationActionView<GetOnBikeLocationAction, BikeLocationActionViewDescription>
    {
        private readonly CharacterController _driverCharacterController;
        private readonly DynamicTransportContainer _bikeContainer;
        private LocationActionTriggerSequence _triggers;
        private bool _leftSide;
        private double _elapsedTime;
        private float _lerpWheelAngle;
        private bool _leftWheelToZero;
        private AnimationCurve _grabWheelCurve;
        private double _grabTime;
        private CameraModelView _cameraViewModel;
        private readonly GeneralTransportController _transportController;
        private readonly MotorcycleDynamicParameters _dynamicParameters;

        // PORTED_RVA: 0x460de64
        public GetOnBikeLocationActionView(GameManager manager, BattleController battleController, GetOnBikeLocationAction action)
            : base(manager, battleController, action)
        {
            _driverCharacterController = battleController.Characters[Action.Character];
            _transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[Action.TransportModel];
            _transportController.MakeDynamicTransport(_driverCharacterController.CharacterContainer.Transfrom.parent);
            _bikeContainer = _transportController.DynamicTransportContainer;
            _driverCharacterController.CharacterContainer.SetCharacterMoveActive(false);
            if (_driverCharacterController.CharacterContainer.DecorPhysicsCollider != null)
            {
                _driverCharacterController.CharacterContainer.DecorPhysicsCollider.enabled = false;
            }

            _dynamicParameters = (MotorcycleDynamicParameters)Action.TransportModel.DynamicParameters;
            foreach (Rigidbody rb in _driverCharacterController.CharacterContainer.AnimatorController.Ragdoll)
            {
                rb.isKinematic = true;
            }

            _driverCharacterController.CharacterContainer.Transfrom.localPosition = Vector3.zero;
            Action.OnDelayCompleted += OnDelayCompleted;
            _driverCharacterController.IsCinematic = true;
            _driverCharacterController.UseTargetChecker.SetActiveVisual(false);
            _driverCharacterController.UseTargetChecker.SetEnabled(false);
            Action.OnUpdate += OnUpdate;
            _lerpWheelAngle = ViewDescription.StartWheelAngle;
            _dynamicParameters.SetParameters(_lerpWheelAngle, 0f, 3000f);
            _bikeContainer.Rigidbody.linearDamping = 100f;
            _bikeContainer.Rigidbody.angularDamping = 100f;
            _cameraViewModel = Action.Context.ManagerModelView.CameraModelView;
            _grabWheelCurve = Manager.References.CurveReferences.GetByKey("GrabBikeWheelCentring");
            GetOnBike();
        }

        // PORTED_RVA: 0x460e504
        private void GetOnBike()
        {
            _leftSide = Vector3.Dot(_bikeContainer.Transform.right, Action.Character.Position - _bikeContainer.Transform.position) < 0f;
            if (_leftSide)
            {
                _driverCharacterController.CharacterContainer.AnimatorController.GetOnLeftSide();
            }
            else
            {
                _driverCharacterController.CharacterContainer.AnimatorController.GetOnRightSide();
            }

            CharacterAnimatorController animatorController = _driverCharacterController.CharacterContainer.AnimatorController;
            animatorController.ActivateWeapon(_driverCharacterController.Model.Weapon.CanAttackFromBike);
            _driverCharacterController.CharacterContainer.Transfrom.SetParent(_bikeContainer.DriverPlace, false);
            _driverCharacterController.CharacterContainer.Transfrom.rotation = _bikeContainer.Transform.rotation;
            SetLeftHandIk();
            SetRightHandIk();
            _triggers = new LocationActionTriggerSequence();
            _triggers.Add(ViewDescription.WheelCentringTime, CentringWheel);
            _cameraViewModel.SetFollowing(BattleController.CameraSystemController.OriginSpeedModifier * 0.15f, _bikeContainer.DriverPlace, true, null, null, null, false);
        }

        // PORTED_RVA: 0x460e6dc
        private void StartSequence()
        {
            SetLeftHandIk();
            SetRightHandIk();
            _triggers = new LocationActionTriggerSequence();
            _triggers.Add(ViewDescription.WheelCentringTime, CentringWheel);
            _cameraViewModel.SetFollowing(BattleController.CameraSystemController.OriginSpeedModifier * 0.15f, _bikeContainer.DriverPlace, true, null, null, null, false);
        }

        // PORTED_RVA: 0x460e824
        private void SetLeftHandIk()
        {
            _driverCharacterController.CharacterContainer.AnimatorController.SetLeftHandTransformIK(_bikeContainer.LeftHandTarget, _bikeContainer.LeftHandTargetF);
        }

        // PORTED_RVA: 0x460e860
        private void SetRightHandIk()
        {
            _driverCharacterController.CharacterContainer.AnimatorController.SetRightHandTransformIK(_bikeContainer.RightHandTarget, _bikeContainer.RightHandTargetF, true);
        }

        // PORTED_RVA: 0x460e8a0
        private void CentringWheel()
        {
            _leftWheelToZero = true;
            _grabTime = _elapsedTime;
        }

        // PORTED_RVA: 0x460e8b4
        private void OnUpdate(double delta)
        {
            _triggers.Update((float)delta);
            if (_leftWheelToZero)
            {
                double centringDuration = Action.Description.Delay;
                double remaining = centringDuration - _grabTime;
                float t = (float)((remaining - (centringDuration - _elapsedTime)) / remaining);
                float eval = Mathf.Clamp01(_grabWheelCurve.Evaluate(t));
                _dynamicParameters.SetParameters(_lerpWheelAngle * eval, 0f, 3000f);
            }
            _elapsedTime += delta;
        }

        // PORTED_RVA: 0x460e9ac
        private void OnDelayCompleted()
        {
        }

        // PORTED_RVA: 0x460e9b0
        protected override void OnActionComplete(ILocationAction action)
        {
            _cameraViewModel.ResetFollowing(0f, null, false);
            _bikeContainer.Rigidbody.linearDamping = 0f;
            _bikeContainer.Rigidbody.angularDamping = 0f;
            Action.OnUpdate -= OnUpdate;
            Action.OnDelayCompleted -= OnDelayCompleted;
        }

        // PORTED_RVA: 0x460eb04
        protected override void OnDispose()
        {
        }
    }
}
