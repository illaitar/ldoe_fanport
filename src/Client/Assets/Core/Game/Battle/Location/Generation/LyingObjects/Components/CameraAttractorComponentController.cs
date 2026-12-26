// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.CameraAttractorComponentController
using Assets.Core.Any;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public sealed class CameraAttractorComponentController : LocationObjectModelComponentController<CameraAttractorComponentDescription>
    {
        private const string CutsceneCameraModeId = "cutscene_mode";
        private readonly Arguments _arguments = new Arguments();
        private readonly MonoBehaviour _locationObjectContainerPrepared;
        private bool _isAlreadySet;
        private CameraModelView _cameraModelView;
        private FocusPositionController _focus;
        private bool _cameraAttractorIsOn;
        private ITimer _timerOfRequirementChecks = EmptyTimer.Instance;
        private string _previousCameraModeId;

        // PORTED_RVA: 0x4b0751c
        public CameraAttractorComponentController(
            BattleContext context,
            ILocationObjectContainer container,
            LocationObjectModel locationObject,
            CameraAttractorComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _locationObjectContainerPrepared = _locationObjectContainer as MonoBehaviour;
        }

        // PORTED_RVA: 0x4b076d4
        protected override void OnInit()
        {
            _arguments.Set("player", _context.Player);
            _arguments.Set("location", _context.LocationsManager.Current);
            _arguments.Set("location_object", _locationObject);
            _cameraModelView = _context.ManagerModelView.CameraModelView;
            _isAlreadySet = false;
            _cameraAttractorIsOn = false;

            GameObject focusGo = new GameObject("focus");
            focusGo.transform.SetParent(_locationObjectContainerPrepared.transform);
            _focus = focusGo.AddComponent<FocusPositionController>();
            _focus.Init(_context.Player.Character, _locationObjectContainerPrepared.transform, ComponentDescription.FocusOnObject);

            Attach();
            OnLocationTriggerChanged(ComponentDescription.ActivationTrigger, _context.LocationModel.CheckTrigger(ComponentDescription.ActivationTrigger));
        }

        // PORTED_RVA: 0x4b07a24
        private void Attach()
        {
            _context.LocationModel.TriggerChanged += OnLocationTriggerChanged;
            if (ComponentDescription.UseCustomTimerForRequirementChecks)
            {
                _timerOfRequirementChecks = _context.ManagerModelView.Timers.BuildTimer(ComponentDescription.TimeIntervalBetweenRequirementChecks, _ => OnTick(), true);
            }
            else
            {
                _context.ManagerModelView.SecondsRate.OnTick += OnTick;
            }
        }

        // PORTED_RVA: 0x4b07c2c
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (triggerId != ComponentDescription.ActivationTrigger)
            {
                return;
            }

            _cameraAttractorIsOn = value;
            if (!value)
            {
                ResetCameraFollowing();
            }
        }

        // PORTED_RVA: 0x4b07d6c
        private void OnTick()
        {
            if (!_cameraAttractorIsOn)
            {
                return;
            }

            if (ComponentDescription.Requirement.Check(_context.Player.Character, _arguments))
            {
                if (!_isAlreadySet)
                {
                    SetCameraFollowing();
                }
            }
            else if (_isAlreadySet)
            {
                ResetCameraFollowing();
            }
        }

        // PORTED_RVA: 0x4b07e80
        private void SetCameraFollowing()
        {
            _isAlreadySet = true;
            _focus.SetActivated(true);
            if (string.IsNullOrEmpty(_previousCameraModeId))
            {
                _previousCameraModeId = _cameraModelView.CurrentCameraModeId;
            }

            _cameraModelView.SetCutsceneMode();
            _cameraModelView.SetFollowing(
                ComponentDescription.CameraFollowSpeedModifier,
                _focus.transform,
                ComponentDescription.UseTargetTransformFollow,
                ComponentDescription.CameraBlend,
                ComponentDescription.UseTargetPositionForCameraHeight,
                ComponentDescription.CameraDistanceMin + ComponentDescription.CameraHeightAdditional,
                ComponentDescription.UseSmoothDistanceReductionToTarget);
        }

        // PORTED_RVA: 0x4b07c88
        private void ResetCameraFollowing()
        {
            if (!_isAlreadySet)
            {
                return;
            }

            _isAlreadySet = false;
            _focus.SetActivated(false);
            UpdateCameraModeToRestore();
            _cameraModelView.ResetFollowing(ComponentDescription.CameraUnfollowSpeedModifier, null, ComponentDescription.UseSmoothDistanceReductionToTarget);
            if (ComponentDescription.UseSmoothDistanceReductionToTarget && !string.IsNullOrEmpty(_previousCameraModeId))
            {
                _cameraModelView.SetCameraModeSmoothly(_previousCameraModeId, ComponentDescription.CameraUnfollowSpeedModifier);
                _previousCameraModeId = null;
            }
            else
            {
                RestoreCameraMode();
            }
        }

        // PORTED_RVA: 0x4b0800c
        private void UpdateCameraModeToRestore()
        {
            if (!string.IsNullOrEmpty(_cameraModelView.CurrentCameraModeId) && _cameraModelView.CurrentCameraModeId != CutsceneCameraModeId)
            {
                _previousCameraModeId = _cameraModelView.CurrentCameraModeId;
            }
        }

        // PORTED_RVA: 0x4b080a4
        private void RestoreCameraMode()
        {
            if (string.IsNullOrEmpty(_previousCameraModeId))
            {
                return;
            }

            string mode = _previousCameraModeId;
            _previousCameraModeId = null;
            _cameraModelView.SetCameraMode(mode);
        }

        // PORTED_RVA: 0x4b08104
        private void Detach()
        {
            _context.LocationModel.TriggerChanged -= OnLocationTriggerChanged;
            _timerOfRequirementChecks.Stop();
            _context.ManagerModelView.SecondsRate.OnTick -= OnTick;
        }

        // PORTED_RVA: 0x4b08278
        protected override void OnDispose()
        {
            Detach();
            _focus.Dispose();
            Object.Destroy(_focus.gameObject);
            ResetCameraFollowing();
            RestoreCameraMode();
        }
    }
}
