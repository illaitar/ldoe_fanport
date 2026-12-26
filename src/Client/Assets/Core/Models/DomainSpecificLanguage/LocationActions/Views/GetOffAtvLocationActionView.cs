// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.GetOffAtvLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class GetOffAtvLocationActionView : LocationActionView<GetOffAtvLocationAction, GetOffAtvLocationActionViewDescription>
    {
        private readonly DynamicTransportContainer _dynamicTransportContainer;
        private readonly GeneralTransportController _transportController;
        private readonly CharacterController _character;
        private bool _toLeftSide;
        private bool _drivePosition;
        private bool _characterGrounded;
        private readonly CameraModelView _cameraModelView;
        private static readonly int _obstacleMask;
        private readonly TransportModel _characterModelTransport;
        private readonly AtvDynamicParameters _dynamicParameters;

        // PORTED_RVA: 0x460bcd8
        static GetOffAtvLocationActionView()
        {
            _obstacleMask = LayerMask.GetMask("ObstacleRagdoll") | LayerMask.GetMask("Obstacle");
        }

        // PORTED_RVA: 0x460a7a8
        public GetOffAtvLocationActionView(GameManager manager, BattleController battleController, GetOffAtvLocationAction action)
            : base(manager, battleController, action)
        {
            _characterModelTransport = Action.CharacterModel.Transport;
            _transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[_characterModelTransport];
            _dynamicTransportContainer = _transportController.DynamicTransportContainer;
            _dynamicParameters = (AtvDynamicParameters)_characterModelTransport.DynamicParameters;
            _character = battleController.Characters[Action.Character];
            Action.OnUpdate += OnUpdate;
            Action.OnActionCompleting += OnActionCompleting;
            _cameraModelView = Action.Context.ManagerModelView.CameraModelView;
            _character.UseTargetChecker.SetActiveVisual(true);
            _character.UseTargetChecker.SetEnabled(true);
            _transportController.DynamicTransport.AnimationController.StopVisualEffects();
            ReadyToDismount();
            SelectSide();
            RunAtvAnimation();
            SetCameraFollowing();
            SetBikePhysics();
            _drivePosition = true;
        }

        // PORTED_RVA: 0x460af84
        private void RunAtvAnimation()
        {
            if (_dynamicTransportContainer.Animator != null && !string.IsNullOrEmpty(ViewDescription.TransportOutAnimatorKey))
            {
                int triggerHash = Animator.StringToHash(ViewDescription.TransportOutAnimatorKey);
                _dynamicTransportContainer.Animator.SetInteger("ActionIndex", !_toLeftSide ? 1 : 0);
                _dynamicTransportContainer.Animator.SetTrigger(triggerHash);
            }
        }

        // PORTED_RVA: 0x460ab80
        private void ReadyToDismount()
        {
            _character.CharacterContainer.AnimatorController.UpdateBikeStance(0f, true);
        }

        // PORTED_RVA: 0x460b090
        private void StartSequence()
        {
            SetCameraFollowing();
            SetBikePhysics();
            _drivePosition = true;
        }

        // PORTED_RVA: 0x460b128
        private void SetBikePhysics()
        {
            _dynamicTransportContainer.Rigidbody.linearDamping = 100f;
            _dynamicTransportContainer.Rigidbody.angularDamping = 100f;
        }

        // PORTED_RVA: 0x460b0b4
        private void SetCameraFollowing()
        {
            float speedModifier = BattleController.CameraSystemController.OriginSpeedModifier * 0.15f;
            Transform target = _toLeftSide ? _dynamicTransportContainer.LeftDriverPlace : _dynamicTransportContainer.RightDriverPlace;
            _cameraModelView.SetFollowing(speedModifier, target, true, null, null, null, false);
        }

        // PORTED_RVA: 0x460abb4
        private void SelectSide()
        {
            Vector3 position = _character.Model.Position;
            TransportView transportView = BattleController.BattleContext.References.TransportViews[_characterModelTransport.TransportDescription.Id];
            PaintPatternView paintPatternView = transportView.PaintPatternViews[_characterModelTransport.PaintPattern];
            _toLeftSide = true;
            Vector3 rightOffset = _character.Model.Transport.Rotation * Vector3.right;
            Vector3 leftOffset = _character.Model.Transport.Rotation * Vector3.left;
            if (!CheckPoint(position + leftOffset * paintPatternView.GetOnBikeDistance * ViewDescription.Distance, ViewDescription.Extends, _character.Model.Transport.Rotation)
                && paintPatternView.GetOnBikeDirections.Contains(Vector3.right)
                && CheckPoint(position + rightOffset * paintPatternView.GetOnBikeDistance * ViewDescription.Distance, ViewDescription.Extends, _character.Model.Transport.Rotation))
            {
                _toLeftSide = false;
            }
            PlaceCharacterOnGround();
            PlayGetOffAnimation();
        }

        // PORTED_RVA: 0x460b538
        private void PlayGetOffAnimation()
        {
            _character.CharacterContainer.AnimatorController.StartAction(Animator.StringToHash(ViewDescription.CharacterOutAnimatorKey), !_toLeftSide ? 1 : 0, 1f);
        }

        // PORTED_RVA: 0x460b5b8
        private void OnUpdate(double deltaTime)
        {
            UpdateCharacterModel();
            if (_drivePosition)
            {
                UpdateBikePhysics();
            }
        }

        // PORTED_RVA: 0x460b694
        private void UpdateBikePhysics()
        {
            _dynamicParameters.SetParameters(0f, 0f, 3000f, 3000f, 0f, false);
        }

        // PORTED_RVA: 0x460b5e0
        private void UpdateCharacterModel()
        {
            if (!_characterGrounded)
            {
                _character.Model.SetPosition(_dynamicTransportContainer.Transform.position, false, true);
                _character.Model.SetRotation(_dynamicTransportContainer.Transform.eulerAngles, false);
            }
            _character.Model.ChangeSpeed(0f);
        }

        // PORTED_RVA: 0x460b6c8
        protected void OnActionCompleting()
        {
            SetPhysics();
            SetStationaryTransportPosition();
            SetDriverCharacterDynamic();
            SetCharacterRotation();
            ResetCameraFollowing();
            SetBikeMode();
            SetAnimation();
            _drivePosition = false;
        }

        // PORTED_RVA: 0x460bb3c
        private void SetAnimation()
        {
            _character.CharacterContainer.AnimatorController.InstantGetOffBike();
            _character.UpdateCurrentWeapon(false, true, false);
            _character.CharacterContainer.AnimatorController.ActivateWeapon(true);
        }

        // PORTED_RVA: 0x460bad4
        private void SetBikeMode()
        {
            _character.CharacterContainer.Transfrom.SetParent(_dynamicTransportContainer.Transform.parent);
            _transportController.MakeStaticTransport();
        }

        // PORTED_RVA: 0x460ba2c
        private void SetCharacterRotation()
        {
            _character.Model.SetRotation(_dynamicTransportContainer.Transform.eulerAngles, true);
            _character.InstantSetRotation(_dynamicTransportContainer.Transform.rotation);
        }

        // PORTED_RVA: 0x460b710
        private void SetPhysics()
        {
            foreach (Rigidbody rb in _character.CharacterContainer.AnimatorController.Ragdoll)
            {
                rb.isKinematic = true;
            }
            _dynamicTransportContainer.Rigidbody.isKinematic = true;
            _dynamicTransportContainer.Rigidbody.linearDamping = 0f;
            _dynamicTransportContainer.Rigidbody.angularDamping = 0f;
            _dynamicParameters.SetColliders(null);
        }

        // PORTED_RVA: 0x460bab0
        private void ResetCameraFollowing()
        {
            _cameraModelView.ResetFollowing(0f, null, false);
        }

        // PORTED_RVA: 0x460b944
        private void SetDriverCharacterDynamic()
        {
            _character.CharacterContainer.SetCharacterMoveActive(true);
            if (_character.CharacterContainer.DecorPhysicsCollider)
            {
                _character.CharacterContainer.DecorPhysicsCollider.enabled = true;
            }
            _character.CharacterContainer.UseCollider.enabled = true;
            _character.IsCinematic = false;
        }

        // PORTED_RVA: 0x460b8d4
        private void SetStationaryTransportPosition()
        {
            Vector3 position = _dynamicTransportContainer.Transform.position;
            position.y -= 0.5f;
            _characterModelTransport.SetPosition(position);
            Vector3 eulerAngles = _dynamicTransportContainer.Transform.eulerAngles;
            _characterModelTransport.SetRotation(eulerAngles);
        }

        // PORTED_RVA: 0x460b278
        private void PlaceCharacterOnGround()
        {
            float xOffset = _toLeftSide ? -_dynamicTransportContainer.ExitPositionOffset.x : _dynamicTransportContainer.ExitPositionOffset.x;
            Vector3 exitPos = _dynamicTransportContainer.Transform.TransformPoint(new Vector3(xOffset, _dynamicTransportContainer.ExitPositionOffset.y, _dynamicTransportContainer.ExitPositionOffset.z));
            if (Physics.Raycast(exitPos + Vector3.up, Vector3.down * 5f, out RaycastHit hit, 5f, 1 << LayerMask.NameToLayer("Ground")))
            {
                exitPos = hit.point;
            }
            Action.Character.SetPosition(exitPos, false, true);
            _character.CharacterContainer.Transfrom.position = exitPos;
            _characterGrounded = true;
        }

        // PORTED_RVA: 0x460b178
        private bool CheckPoint(Vector3 center, Vector3 extents, Quaternion rotation)
        {
            return Physics.OverlapBox(center, extents, rotation, _obstacleMask).Length == 0;
        }

        // PORTED_RVA: 0x460bbac
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x460bbb0
        protected override void OnDispose()
        {
            base.OnDispose();
            ResetCameraFollowing();
            Action.OnUpdate -= OnUpdate;
            Action.OnActionCompleting -= OnActionCompleting;
        }
    }
}
