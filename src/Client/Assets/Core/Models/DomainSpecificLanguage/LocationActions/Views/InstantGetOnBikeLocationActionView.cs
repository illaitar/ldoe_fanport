// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.InstantGetOnBikeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.CameraSystem;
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
    public class InstantGetOnBikeLocationActionView : LocationActionView<InstantGetOnTransportLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _driverCharacterController;
        private readonly DynamicTransportContainer _bikeVehicleContainer;
        private bool _leftSide;
        private CameraModelView _cameraViewModel;
        private CameraSystemController _cameraController;
        private readonly GeneralTransportController _transportController;
        private readonly MotorcycleDynamicParameters _dynamicParameters;

        // PORTED_RVA: 0x461332c
        public InstantGetOnBikeLocationActionView(GameManager manager, BattleController battleController, InstantGetOnTransportLocationAction action)
            : base(manager, battleController, action)
        {
            _driverCharacterController = battleController.Characters[Action.Character];
            _transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[Action.TransportModel];
            _transportController.MakeDynamicTransport(_driverCharacterController.CharacterContainer.Transfrom.parent);
            _bikeVehicleContainer = _transportController.DynamicTransportContainer;
            _driverCharacterController.CharacterContainer.SetCharacterMoveActive(false);
            if (_driverCharacterController.CharacterContainer.DecorPhysicsCollider)
            {
                _driverCharacterController.CharacterContainer.DecorPhysicsCollider.enabled = false;
            }
            _driverCharacterController.CharacterContainer.UseCollider.enabled = false;

            _dynamicParameters = (MotorcycleDynamicParameters)Action.TransportModel.DynamicParameters;
            foreach (Rigidbody rb in _driverCharacterController.CharacterContainer.AnimatorController.Ragdoll)
            {
                rb.isKinematic = true;
            }

            _driverCharacterController.CharacterContainer.Transfrom.localPosition = Vector3.zero;
            _driverCharacterController.IsCinematic = true;
            _driverCharacterController.CharacterContainer.AnimatorController.ActivateWeapon(_driverCharacterController.Model.Weapon.CanAttackFromBike);
            _driverCharacterController.UseTargetChecker.SetActiveVisual(false);
            _driverCharacterController.UseTargetChecker.SetEnabled(false);
            _cameraViewModel = Action.Context.ManagerModelView.CameraModelView;
            _cameraController = BattleController.CameraSystemController;
            GetOnBike();
        }

        // PORTED_RVA: 0x4613894
        private void GetOnBike()
        {
            _driverCharacterController.CharacterContainer.AnimatorController.InstantGetOnBike();
            _driverCharacterController.CharacterContainer.Transfrom.SetParent(_bikeVehicleContainer.DriverPlace, false);
            _driverCharacterController.CharacterContainer.Transfrom.rotation = _bikeVehicleContainer.Transform.rotation;
            StartSequence();
            _dynamicParameters.SetParameters(0f, 100f, 3000f);
        }

        // PORTED_RVA: 0x4613964
        private void StartSequence()
        {
            SetLeftHandIk();
            SetRightHandIk();
            _cameraViewModel.SetFollowing(_cameraController.OriginSpeedModifier / 15f, _bikeVehicleContainer.DriverPlace, true, null, null, null, false);
        }

        // PORTED_RVA: 0x46139c4
        private void SetLeftHandIk()
        {
            _driverCharacterController.CharacterContainer.AnimatorController.SetLeftHandTransformIK(_bikeVehicleContainer.LeftHandTarget, _bikeVehicleContainer.LeftHandTargetF);
        }

        // PORTED_RVA: 0x4613a00
        private void SetRightHandIk()
        {
            _driverCharacterController.CharacterContainer.AnimatorController.SetRightHandTransformIK(_bikeVehicleContainer.RightHandTarget, _bikeVehicleContainer.RightHandTargetF, true);
        }

        // PORTED_RVA: 0x4613a40
        protected override void OnActionComplete(ILocationAction action)
        {
            _cameraViewModel.ResetFollowing(0f, null, false);
            _dynamicParameters.SetParameters(0f, 0f, 3000f);
        }
    }
}
