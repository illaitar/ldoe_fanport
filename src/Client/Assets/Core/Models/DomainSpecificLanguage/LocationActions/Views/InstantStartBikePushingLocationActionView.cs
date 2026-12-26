// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.InstantStartBikePushingLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class InstantStartBikePushingLocationActionView : LocationActionView<InstantStartBikePushingBikeLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _driverCharacterController;
        private readonly MotorcycleDynamicParameters _dynamicParameters;
        private readonly DynamicTransportContainer _dynamicMotorcycleContainer;

        // PORTED_RVA: 0x4613a8c
        public InstantStartBikePushingLocationActionView(GameManager manager, BattleController battleController, InstantStartBikePushingBikeLocationAction action)
            : base(manager, battleController, action)
        {
            _driverCharacterController = battleController.Characters[Action.Character];
            _dynamicParameters = (MotorcycleDynamicParameters)Action.TransportModel.DynamicParameters;
            GeneralTransportController transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[Action.TransportModel];
            transportController.MakeDynamicTransport(_driverCharacterController.CharacterContainer.Transfrom.parent);
            _dynamicMotorcycleContainer = transportController.DynamicTransportContainer;
            SetCharacterStatic();
            _driverCharacterController.CharacterContainer.Transfrom.localPosition = Vector3.zero;
            _driverCharacterController.IsCinematic = true;
            _driverCharacterController.CharacterContainer.AnimatorController.ActivateWeapon(_driverCharacterController.Model.Weapon.CanAttackFromBike);
            _driverCharacterController.UseTargetChecker.SetActiveVisual(false);
            _driverCharacterController.UseTargetChecker.SetEnabled(false);
            _dynamicParameters.SetParameters(0f, 0f, 3000f);
            transportController.DynamicTransport.AnimationController.BackfireEnable(false);
            GetOnBike();
        }

        // PORTED_RVA: 0x4613e0c
        private void SetCharacterStatic()
        {
            _driverCharacterController.CharacterContainer.SetCharacterMoveActive(false);
            if (_driverCharacterController.CharacterContainer.DecorPhysicsCollider != null)
            {
                _driverCharacterController.CharacterContainer.DecorPhysicsCollider.enabled = false;
            }
            _driverCharacterController.CharacterContainer.UseCollider.enabled = false;
            foreach (Rigidbody rb in _driverCharacterController.CharacterContainer.AnimatorController.Ragdoll)
            {
                rb.isKinematic = true;
            }
        }

        // PORTED_RVA: 0x4614008
        private void GetOnBike()
        {
            _driverCharacterController.CharacterContainer.AnimatorController.SetOnBikeState();
            _driverCharacterController.CharacterContainer.AnimatorController.InstantStartPushBike();
            AttachCharacter();
            StartSequence();
        }

        // PORTED_RVA: 0x4614070
        private void AttachCharacter()
        {
            _driverCharacterController.CharacterContainer.Transfrom.SetParent(_dynamicMotorcycleContainer.LeftDriverPlace, false);
            _driverCharacterController.CharacterContainer.Transfrom.localRotation = Quaternion.Euler(_dynamicMotorcycleContainer.Transform.rotation.eulerAngles);
        }

        // PORTED_RVA: 0x46140ec
        private void StartSequence()
        {
            SetLeftHandIk();
            SetCamera();
        }

        // PORTED_RVA: 0x4614108
        private void SetCamera()
        {
            Action.Context.ManagerModelView.CameraModelView.SetFollowing(
                BattleController.CameraSystemController.OriginSpeedModifier / 15f,
                _dynamicMotorcycleContainer.DriverPlace,
                true,
                null,
                null,
                null,
                false);
        }

        // PORTED_RVA: 0x4614104
        private void StartTriggers()
        {
            SetLeftHandIk();
        }

        // PORTED_RVA: 0x4614178
        private void SetLeftHandIk()
        {
            _driverCharacterController.CharacterContainer.AnimatorController.SetLeftHandTransformIK(_dynamicMotorcycleContainer.LeftHandTarget, _dynamicMotorcycleContainer.LeftHandTargetF);
        }

        // PORTED_RVA: 0x46141b4
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.Context.ManagerModelView.CameraModelView.ResetFollowing(0f, null, false);
        }
    }
}
