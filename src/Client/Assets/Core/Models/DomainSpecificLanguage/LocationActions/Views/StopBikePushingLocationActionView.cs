// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.StopBikePushingLocationActionView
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
    public class StopBikePushingLocationActionView : LocationActionView<StopBikePushingLocationAction, BikeLocationActionViewDescription>
    {
        private DynamicTransportContainer _bikeContainer;
        private GeneralTransportController _motorcycleController;
        private CharacterController _character;
        private readonly MotorcycleDynamicParameters _dynamicParameters;
        private double _elapsedTime;
        private float _lerpWheelAngle;
        private AnimationCurve _grabWheelCurve;
        private double _releaseTime;
        private bool _isDynamicTransport;

        // PORTED_RVA: 0x46528e0
        public StopBikePushingLocationActionView(GameManager manager, BattleController battleController, StopBikePushingLocationAction action) : base(manager, battleController, action)
        {
            _motorcycleController = battleController.LocationController.ObjectsCollection.LocationTransports[action.TransportModel];
            _bikeContainer = _motorcycleController.DynamicTransportContainer;
            _character = battleController.Characters[action.CharacterModel];
            _dynamicParameters = (MotorcycleDynamicParameters)action.TransportModel.DynamicParameters;
            action.OnUpdate += OnUpdate;
            action.OnActionCompliting += OnActionCompliting;
            _lerpWheelAngle = ViewDescription.StartWheelAngle;
            _releaseTime = ViewDescription.WheelCentringTime;
            _grabWheelCurve = manager.References.CurveReferences.GetByKey("GrabBikeWheelCentring");
            _motorcycleController.DynamicTransport.AnimationController.BackfireEnable(true);
            _character.UseTargetChecker.SetActiveVisual(true);
            _character.UseTargetChecker.SetEnabled(true);
            StartSequence();
        }

        // PORTED_RVA: 0x4652cc4
        private void StartSequence()
        {
            _character.CharacterContainer.AnimatorController.BikePushEnd();
            SetBikePhysics();
        }

        // PORTED_RVA: 0x4652cfc
        private void SetBikePhysics()
        {
            _bikeContainer.Rigidbody.linearDamping = 100f;
            _bikeContainer.Rigidbody.angularDamping = 100f;
            _isDynamicTransport = true;
        }

        // PORTED_RVA: 0x4652d58
        private void InitAnimationTriggers()
        {
            ResetRightHandIk();
            ResetLeftHandIk();
        }

        // PORTED_RVA: 0x4652d70
        private void ResetRightHandIk()
        {
            _character.CharacterContainer.AnimatorController.SetRightHandTransformIK(null, null);
        }

        // PORTED_RVA: 0x4652da8
        private void ResetLeftHandIk()
        {
            _character.CharacterContainer.AnimatorController.SetLeftHandTransformIK(null, null);
        }

        // PORTED_RVA: 0x4652ddc
        private void OnUpdate(double deltaTime)
        {
            UpdateTransportPhysics();
            UpdateCharacterModel();
            _elapsedTime += deltaTime;
        }

        // PORTED_RVA: 0x4652e10
        private void UpdateTransportPhysics()
        {
            if (!_isDynamicTransport)
            {
                return;
            }
            float t = Mathf.Clamp01(_grabWheelCurve.Evaluate(Mathf.Clamp01((float)((_releaseTime - (_releaseTime - _elapsedTime)) / _releaseTime))));
            _dynamicParameters.SetParameters(Mathf.Lerp(_lerpWheelAngle, 0f, t), 0f, 3000f);
        }

        // PORTED_RVA: 0x4652eb0
        private void UpdateCharacterModel()
        {
            _character.Model.SetPosition(_bikeContainer.Transform.position, false, true);
            _character.Model.SetRotation(_bikeContainer.Transform.eulerAngles, false);
            _character.Model.ChangeSpeed(0f);
        }

        // PORTED_RVA: 0x4652f5c
        private void OnActionCompliting()
        {
            ResetRightHandIk();
            ResetLeftHandIk();
            SetCharacterDynamic();
            SetStationaryBikePosition();
            PlaceCharacterOnGround();
            SetDriverCharacterDynamic();
            SetDriverRotation();
            SetUseTargetVisibility();
            SetAnimation();
        }

        // PORTED_RVA: 0x4653454
        private void SetAnimation()
        {
            _character.CharacterContainer.AnimatorController.GetOffBikeComplete();
            _character.UpdateCurrentWeapon();
        }

        // PORTED_RVA: 0x46533cc
        private void SetUseTargetVisibility()
        {
            _character.UseTargetChecker.Update();
            _character.UseTargetChecker.SetEnabled(true);
        }

        // PORTED_RVA: 0x4653348
        private void SetDriverRotation()
        {
            _character.Model.SetRotation(new Vector3(0f, _bikeContainer.Transform.eulerAngles.y, 0f), true);
            _character.InstantSetRotation(_bikeContainer.Transform.rotation);
        }

        // PORTED_RVA: 0x46534a0
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.OnActionCompliting -= OnActionCompliting;
            Action.OnUpdate -= OnUpdate;
            _character.CharacterContainer.AnimatorController.ActivateWeapon(true);
            _character.Model.SetPosition(_character.CharacterContainer.transform.position, false, true);
            _character.Model.SetRotation(_character.CharacterContainer.transform.eulerAngles);
        }

        // PORTED_RVA: 0x4652fac
        private void SetCharacterDynamic()
        {
            CharacterAnimatorController animator = _character.CharacterContainer.AnimatorController;
            foreach (Rigidbody rb in animator.Ragdoll)
            {
                rb.isKinematic = true;
            }
            _character.CharacterContainer.Transfrom.SetParent(_bikeContainer.Transform.parent);
            animator.AnimatorPlay("MovementFree");
        }

        // PORTED_RVA: 0x465325c
        private void SetDriverCharacterDynamic()
        {
            _character.CharacterContainer.SetCharacterMoveActive(true);
            if (_character.CharacterContainer.DecorPhysicsCollider != null)
            {
                _character.CharacterContainer.DecorPhysicsCollider.enabled = true;
            }
            _character.CharacterContainer.UseCollider.enabled = true;
            _character.IsCinematic = false;
        }

        // PORTED_RVA: 0x4653188
        private void SetStationaryBikePosition()
        {
            Vector3 position = _bikeContainer.Transform.position;
            position.y -= 0.5f;
            Action.TransportModel.SetPosition(position);
            Action.TransportModel.SetRotation(new Vector3(0f, _bikeContainer.Transform.eulerAngles.y, 0f));
            _bikeContainer.Rigidbody.linearDamping = 0f;
            _bikeContainer.Rigidbody.angularDamping = 0f;
            _motorcycleController.MakeStaticTransport();
            _isDynamicTransport = false;
        }

        // PORTED_RVA: 0x4653258
        private void PlaceCharacterOnGround()
        {
            PlaceOnLeftSide();
        }

        // PORTED_RVA: 0x4653644
        private void PlaceOnLeftSide()
        {
            Vector3 position = _bikeContainer.LeftDriverPlace.position;
            int mask = LayerMask.GetMask("Ground");
            Debug.DrawRay(position + Vector3.up, Vector3.down * 5f);
            if (Physics.Raycast(position + Vector3.up, Vector3.down, out RaycastHit hitInfo, 5f, mask))
            {
                position = hitInfo.point;
            }
            Action.CharacterModel.SetPosition(position, true, false, true);
            _character.CharacterContainer.Transfrom.position = position;
        }
    }
}
