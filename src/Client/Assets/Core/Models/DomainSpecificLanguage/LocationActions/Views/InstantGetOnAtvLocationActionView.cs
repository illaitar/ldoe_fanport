// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.InstantGetOnAtvLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.CameraSystem;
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
    public class InstantGetOnAtvLocationActionView : LocationActionView<InstantGetOnTransportLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _driverCharacterController;
        private readonly DynamicTransportContainer _atvVehicleContainer;
        private CameraModelView _cameraViewModel;
        private CameraSystemController _cameraController;
        private readonly GeneralTransportController _transportController;
        private readonly AtvDynamicParameters _dynamicParameters;

        // PORTED_RVA: 0x4612b08
        public InstantGetOnAtvLocationActionView(GameManager manager, BattleController battleController, InstantGetOnTransportLocationAction action)
            : base(manager, battleController, action)
        {
            _driverCharacterController = battleController.Characters[Action.Character];
            _transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[Action.TransportModel];
            _transportController.MakeDynamicTransport(_driverCharacterController.CharacterContainer.Transfrom.parent);
            _atvVehicleContainer = _transportController.DynamicTransportContainer;
            _driverCharacterController.CharacterContainer.Transfrom.localPosition = Vector3.zero;
            _driverCharacterController.CharacterContainer.Transfrom.localRotation = Quaternion.identity;
            _driverCharacterController.IsCinematic = true;
            _driverCharacterController.CharacterContainer.SetCharacterMoveActive(false);
            if (_driverCharacterController.CharacterContainer.DecorPhysicsCollider)
            {
                _driverCharacterController.CharacterContainer.DecorPhysicsCollider.enabled = false;
            }
            _driverCharacterController.CharacterContainer.UseCollider.enabled = false;

            _dynamicParameters = (AtvDynamicParameters)Action.TransportModel.DynamicParameters;
            foreach (Rigidbody rb in _driverCharacterController.CharacterContainer.AnimatorController.Ragdoll)
            {
                rb.isKinematic = true;
            }

            _driverCharacterController.UseTargetChecker.SetActiveVisual(false);
            _driverCharacterController.UseTargetChecker.SetEnabled(false);
            _dynamicParameters.SetParameters(0f, 0f, 3000f, 3000f, 0f, false);
            _dynamicParameters.SetColliders(_atvVehicleContainer.Colliders);
            _atvVehicleContainer.Rigidbody.linearDamping = 100f;
            _atvVehicleContainer.Rigidbody.angularDamping = 100f;
            _driverCharacterController.UpdateSpeed();

            CharacterAnimatorController animatorController = _driverCharacterController.CharacterContainer.AnimatorController;
            animatorController.ActivateWeapon(_driverCharacterController.Model.Weapon.CanAttackFromBike);
            _driverCharacterController.CharacterContainer.Transfrom.SetParent(_atvVehicleContainer.DriverPlace, false);
            _driverCharacterController.CharacterContainer.Transfrom.rotation = _atvVehicleContainer.Transform.rotation;
            _driverCharacterController.Model.SetPosition(_atvVehicleContainer.DriverPlace.position, false, true);
            _driverCharacterController.Model.SetRotation(_atvVehicleContainer.DriverPlace.eulerAngles, false);
            animatorController.StopActionStance(false);
            animatorController.ActivateWeapon(false);
            animatorController.InstantGetOnBike();
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x461321c
        private void OnUpdate(double obj)
        {
            _dynamicParameters.SetParameters(0f, 0f, 3000f, 3000f, 0f, false);
        }

        // PORTED_RVA: 0x4613250
        protected override void OnActionComplete(ILocationAction action)
        {
            _atvVehicleContainer.Rigidbody.linearDamping = 0f;
            _atvVehicleContainer.Rigidbody.angularDamping = 0f;
            Action.OnUpdate -= OnUpdate;
        }
    }
}
