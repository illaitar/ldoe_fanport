// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.GetOnAtvLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class GetOnAtvLocationActionView : LocationActionView<GetOnAtvLocationAction, GetOnAtvLocationActionViewDescription>
    {
        protected readonly CharacterController _driverCharacterController;
        private readonly GeneralTransportController _transportController;
        private readonly DynamicTransportContainer _atvContainer;
        private readonly AtvDynamicParameters _dynamicParameters;

        // PORTED_RVA: 0x460d534
        public GetOnAtvLocationActionView(GameManager manager, BattleController battleController, GetOnAtvLocationAction action)
            : base(manager, battleController, action)
        {
            _driverCharacterController = battleController.Characters[Action.Character];
            _transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[Action.TransportModel];
            _transportController.MakeDynamicTransport(_driverCharacterController.CharacterContainer.Transfrom.parent);
            _atvContainer = _transportController.DynamicTransportContainer;
            _driverCharacterController.CharacterContainer.Transfrom.localPosition = Vector3.zero;
            _driverCharacterController.IsCinematic = true;
            _driverCharacterController.CharacterContainer.SetCharacterMoveActive(false);
            if (_driverCharacterController.CharacterContainer.DecorPhysicsCollider != null)
            {
                _driverCharacterController.CharacterContainer.DecorPhysicsCollider.enabled = false;
            }

            _dynamicParameters = (AtvDynamicParameters)Action.TransportModel.DynamicParameters;
            foreach (Rigidbody rb in _driverCharacterController.CharacterContainer.AnimatorController.Ragdoll)
            {
                rb.isKinematic = true;
            }

            _driverCharacterController.UseTargetChecker.SetActiveVisual(false);
            _driverCharacterController.UseTargetChecker.SetEnabled(false);
            _dynamicParameters.SetParameters(0f, 0f, 3000f, 3000f, 0f, false);
            _dynamicParameters.SetColliders(_atvContainer.Colliders);
            _atvContainer.Rigidbody.linearDamping = 100f;
            _atvContainer.Rigidbody.angularDamping = 100f;
            _driverCharacterController.UpdateSpeed();

            CharacterAnimatorController animatorController = _driverCharacterController.CharacterContainer.AnimatorController;
            animatorController.ActivateWeapon(_driverCharacterController.Model.Weapon.CanAttackFromBike);
            _driverCharacterController.CharacterContainer.Transfrom.SetParent(_atvContainer.DriverPlace, false);
            _driverCharacterController.CharacterContainer.Transfrom.rotation = _atvContainer.Transform.rotation;
            _driverCharacterController.Model.SetPosition(_atvContainer.DriverPlace.position, false, true);
            _driverCharacterController.Model.SetRotation(_atvContainer.DriverPlace.eulerAngles, false);
            animatorController.StopActionStance(false);
            animatorController.ActivateWeapon(false);
            animatorController.StartAction(Animator.StringToHash(ViewDescription.CharacterInAnimatorKey), ViewDescription.CharacterInAnimatorIndex, 1f);

            if (_atvContainer.Animator != null && !string.IsNullOrEmpty(ViewDescription.TransportDriveAnimatorKey))
            {
                int triggerHash = Animator.StringToHash(ViewDescription.TransportDriveAnimatorKey);
                _atvContainer.Animator.SetInteger("ActionIndex", ViewDescription.TransportInAnimatorIndex);
                _atvContainer.Animator.SetTrigger(triggerHash);
            }

            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x460dd54
        private void OnUpdate(double _)
        {
            _dynamicParameters.SetParameters(0f, 0f, 3000f, 3000f, 0f, false);
        }

        // PORTED_RVA: 0x460dd88
        protected override void OnActionComplete(ILocationAction action)
        {
            _atvContainer.Rigidbody.linearDamping = 0f;
            _atvContainer.Rigidbody.angularDamping = 0f;
            Action.OnUpdate -= OnUpdate;
        }
    }
}
