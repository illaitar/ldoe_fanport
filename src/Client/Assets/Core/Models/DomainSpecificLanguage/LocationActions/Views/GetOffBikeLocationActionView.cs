// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.GetOffBikeLocationActionView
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
    public class GetOffBikeLocationActionView : LocationActionView<GetOffBikeLocationAction, BikeLocationActionViewDescription>
    {
        private readonly DynamicTransportContainer _bikeContainer;
        private readonly GeneralTransportController _motorcycleController;
        private readonly CharacterController _character;
        private bool _toLeftSide;
        private double _elapsedTime;
        private readonly float _lerpWheelAngle;
        private readonly AnimationCurve _grabWheelCurve;
        private readonly double _releaseTime;
        private bool _drivePosition;
        private readonly CameraModelView _cameraModelView;
        private readonly float _startWheelAngle;
        private static readonly int _obstacleMask;
        private static readonly int _obstacleRagdollMask;
        private readonly TransportModel _characterModelTransport;
        private readonly MotorcycleDynamicParameters _dynamicParameters;

        // PORTED_RVA: 0x460d428
        static GetOffBikeLocationActionView()
        {
            _obstacleMask = LayerMask.GetMask("Obstacle");
            _obstacleRagdollMask = LayerMask.GetMask("ObstacleRagdoll");
        }

        // PORTED_RVA: 0x460bde0
        public GetOffBikeLocationActionView(GameManager manager, BattleController battleController, GetOffBikeLocationAction action)
            : base(manager, battleController, action)
        {
            _characterModelTransport = Action.CharacterModel.Transport;
            _dynamicParameters = (MotorcycleDynamicParameters)_characterModelTransport.DynamicParameters;
            _motorcycleController = BattleController.LocationController.ObjectsCollection.LocationTransports[_characterModelTransport];
            _bikeContainer = _motorcycleController.DynamicTransportContainer;
            _character = battleController.Characters[Action.Character];
            Action.OnUpdate += OnUpdate;
            Action.OnActionCompleting += OnActionCompleting;
            _releaseTime = ViewDescription.WheelCentringTime;
            _lerpWheelAngle = ViewDescription.StartWheelAngle;
            _grabWheelCurve = Manager.References.CurveReferences.GetByKey("GrabBikeWheelCentring");
            _cameraModelView = Action.Context.ManagerModelView.CameraModelView;
            _startWheelAngle = _dynamicParameters.SteerAngle;
            _character.UseTargetChecker.SetActiveVisual(true);
            _character.UseTargetChecker.SetEnabled(true);
            _motorcycleController.DynamicTransport.AnimationController.StopVisualEffects();
            ReadyToDismount();
            SelectSide();
            SetCameraFollowing();
            SetBikePhysics();
            _drivePosition = true;
        }

        // PORTED_RVA: 0x460c230
        private void ReadyToDismount()
        {
            _character.CharacterContainer.AnimatorController.UpdateBikeStance(0f, true);
        }

        // PORTED_RVA: 0x460c71c
        private void StartSequence()
        {
            SetCameraFollowing();
            SetBikePhysics();
            _drivePosition = true;
        }

        // PORTED_RVA: 0x460c7b4
        private void SetBikePhysics()
        {
            _bikeContainer.Rigidbody.linearDamping = 100f;
            _bikeContainer.Rigidbody.angularDamping = 100f;
        }

        // PORTED_RVA: 0x460c740
        private void SetCameraFollowing()
        {
            float speedModifier = BattleController.CameraSystemController.OriginSpeedModifier * 0.15f;
            Transform target = _toLeftSide ? _bikeContainer.LeftDriverPlace : _bikeContainer.RightDriverPlace;
            _cameraModelView.SetFollowing(speedModifier, target, true, null, null, null, false);
        }

        // PORTED_RVA: 0x460c804
        private void SetAnimationTriggers()
        {
            ResetRightHandIk();
            ResetLeftHandIk();
        }

        // PORTED_RVA: 0x460c81c
        private void ResetRightHandIk()
        {
            _character.CharacterContainer.AnimatorController.SetRightHandTransformIK(null, null, true);
        }

        // PORTED_RVA: 0x460c854
        private void ResetLeftHandIk()
        {
            _character.CharacterContainer.AnimatorController.SetLeftHandTransformIK(null, null);
        }

        // PORTED_RVA: 0x460c264
        private void SelectSide()
        {
            Vector3 bikePos = _bikeContainer.Transform.position;
            float angle = Vector3.Dot(Quaternion.Euler(0f, 45f, 0f) * Vector3.forward, Action.Context.ManagerModelView.CameraModelView.IsOnTargetPosition ? Vector3.zero : Vector3.zero);
            TransportView transportView = BattleController.BattleContext.References.TransportViews[_characterModelTransport.TransportDescription.Id];
            PaintPatternView paintPatternView = transportView.PaintPatternViews[_characterModelTransport.PaintPattern];
            _toLeftSide = true;
            Vector3 rightOffset = _character.Model.Transport.Rotation * Vector3.right;
            Vector3 leftOffset = _character.Model.Transport.Rotation * Vector3.left;
            Vector3 extents = new Vector3(0.3f, 0.5f, 0.5f);
            if (Vector3.Dot(Quaternion.Euler(0f, 45f, 0f) * _character.Model.Transport.Position, _character.Model.Position) >= 0f)
            {
                if (!CheckPoint(bikePos + leftOffset * paintPatternView.GetOnBikeDistance * ViewDescription.Distance, extents, _character.Model.Transport.Rotation)
                    && paintPatternView.GetOnBikeDirections.Contains(Vector3.right)
                    && CheckPoint(bikePos + rightOffset * paintPatternView.GetOnBikeDistance * ViewDescription.Distance, extents, _character.Model.Transport.Rotation))
                {
                    _toLeftSide = false;
                }
            }
            else if (paintPatternView.GetOnBikeDirections.Contains(Vector3.right)
                && CheckPoint(bikePos + rightOffset * paintPatternView.GetOnBikeDistance * ViewDescription.Distance, extents, _character.Model.Transport.Rotation))
            {
                _toLeftSide = false;
            }
            PlayGetOffAnimation();
        }

        // PORTED_RVA: 0x460c988
        private void PlayGetOffAnimation()
        {
            if (_toLeftSide)
            {
                _character.CharacterContainer.AnimatorController.GetOffLeftSide();
            }
            else
            {
                _character.CharacterContainer.AnimatorController.GetOffRightSide();
            }
        }

        // PORTED_RVA: 0x460c9dc
        private void OnUpdate(double deltaTime)
        {
            UpdateCharacterModel();
            if (_drivePosition)
            {
                UpdateBikePhysics();
            }
            _elapsedTime += deltaTime;
        }

        // PORTED_RVA: 0x460cacc
        private void UpdateBikePhysics()
        {
            float t = Mathf.Min((float)((_releaseTime - (_releaseTime - _elapsedTime)) / _releaseTime), 1f);
            float eval = Mathf.Clamp01(_grabWheelCurve.Evaluate(t));
            float steerAngle = _lerpWheelAngle + (_startWheelAngle - _lerpWheelAngle) * eval;
            _dynamicParameters.SetParameters(steerAngle, 0f, 3000f);
        }

        // PORTED_RVA: 0x460ca18
        private void UpdateCharacterModel()
        {
            if (_drivePosition)
            {
                _character.Model.SetPosition(_bikeContainer.Transform.position, false, true);
                _character.Model.SetRotation(_bikeContainer.Transform.eulerAngles, false);
            }
            _character.Model.ChangeSpeed(0f);
        }

        // PORTED_RVA: 0x460cb64
        protected void OnActionCompleting()
        {
            ResetRightHandIk();
            ResetLeftHandIk();
            SetPhysics();
            SetStationaryBikePosition();
            PlaceCharacterOnGround();
            SetDriverCharacterDynamic();
            SetCharacterRotation();
            ResetCameraFollowing();
            SetBikeMode();
            SetAnimation();
            _drivePosition = false;
        }

        // PORTED_RVA: 0x460d28c
        private void SetAnimation()
        {
            _character.CharacterContainer.AnimatorController.GetOffBikeComplete();
            _character.UpdateCurrentWeapon(false, true, true);
            _character.CharacterContainer.AnimatorController.ActivateWeapon(true);
        }

        // PORTED_RVA: 0x460d224
        private void SetBikeMode()
        {
            _character.CharacterContainer.Transfrom.SetParent(_bikeContainer.Transform.parent);
            _motorcycleController.MakeStaticTransport();
        }

        // PORTED_RVA: 0x460d17c
        private void SetCharacterRotation()
        {
            _character.Model.SetRotation(_bikeContainer.Transform.eulerAngles, true);
            _character.InstantSetRotation(_bikeContainer.Transform.rotation);
        }

        // PORTED_RVA: 0x460cbc4
        private void SetPhysics()
        {
            foreach (Rigidbody rb in _character.CharacterContainer.AnimatorController.Ragdoll)
            {
                rb.isKinematic = true;
            }
            _bikeContainer.Rigidbody.isKinematic = true;
            _bikeContainer.Rigidbody.linearDamping = 0f;
            _bikeContainer.Rigidbody.angularDamping = 0f;
        }

        // PORTED_RVA: 0x460d200
        private void ResetCameraFollowing()
        {
            _cameraModelView.ResetFollowing(0f, null, false);
        }

        // PORTED_RVA: 0x460d094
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

        // PORTED_RVA: 0x460cd6c
        private void SetStationaryBikePosition()
        {
            Vector3 position = _bikeContainer.Transform.position;
            position.y -= 0.5f;
            _characterModelTransport.SetPosition(position);
            Vector3 eulerAngles = _bikeContainer.Transform.eulerAngles;
            _characterModelTransport.SetRotation(eulerAngles);
        }

        // PORTED_RVA: 0x460cddc
        private void PlaceCharacterOnGround()
        {
            float xOffset = _toLeftSide ? -_bikeContainer.ExitPositionOffset.x : _bikeContainer.ExitPositionOffset.x;
            Vector3 exitPos = _bikeContainer.Transform.TransformPoint(new Vector3(xOffset, _bikeContainer.ExitPositionOffset.y, _bikeContainer.ExitPositionOffset.z));
            if (Physics.Raycast(exitPos + Vector3.up, Vector3.down * 5f, out RaycastHit hit, 5f, 1 << LayerMask.NameToLayer("Ground")))
            {
                exitPos = hit.point;
            }
            Action.Character.SetPosition(exitPos, false, true);
            _character.CharacterContainer.Transfrom.position = exitPos;
        }

        // PORTED_RVA: 0x460c888
        private bool CheckPoint(Vector3 center, Vector3 extents, Quaternion rotation)
        {
            return Physics.OverlapBox(center, extents, rotation, _obstacleMask | _obstacleRagdollMask).Length == 0;
        }

        // PORTED_RVA: 0x460d2fc
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x460d300
        protected override void OnDispose()
        {
            base.OnDispose();
            ResetCameraFollowing();
            Action.OnUpdate -= OnUpdate;
            Action.OnActionCompleting -= OnActionCompleting;
        }
    }
}
