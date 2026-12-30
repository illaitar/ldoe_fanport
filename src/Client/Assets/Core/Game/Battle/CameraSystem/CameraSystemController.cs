// PORTED_CLASS: Assets.Core.Game.Battle.CameraSystem.CameraSystemController
namespace Assets.Core.Game.Battle.CameraSystem
{
    public sealed class CameraSystemController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem SunLightSystem;
        public global::UnityEngine.Camera LocationCamera;
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.Transform CameraTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.SfxInstanceController WeatherSnowSfx;
        public global::Assets.Core.Any.SfxWeatherInstanceController WeatherSfx;
        [global::UnityEngine.HideInInspector]
        public global::UnityEngine.Vector3 FollowPosition;
        public float NormCameraDistance = 25f;
        public float CameraDistance = 25f;
        public float SyncMaximumCameraDistance = 35f;
        public float MinCameraMoveLenght = 0.001f;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.SplineAnimation CustomMove;
        public global::Assets.Core.Any.Tween.RotateAnimation CustomRotation;
        private int _locationCameraSavedMask = -1;
        private readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Manager.ModelViews.CameraModeParamsDescription> _cameraViewModes =
            new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Manager.ModelViews.CameraModeParamsDescription>();
        private global::UnityEngine.Vector3 _pointLightPos = global::UnityEngine.Vector3.zero;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::UnityEngine.Vector3 _savedPosition;
        private global::UnityEngine.Quaternion _savedRotation;
        private global::UnityEngine.Vector3 _shakeShift;
        private global::UnityEngine.Vector3 _oldPos;
        private global::UnityEngine.Transform _characterTransform;
        private global::UnityEngine.Transform _targetTransform;
        private global::Assets.Core.Manager.ModelViews.CameraModelView _cameraModelView;
        private global::UnityEngine.Vector3 _distanceForSmoothReduction;
        private float _cameraDistance;
        private float _shakePower;
        private float _shakeAmplitude;
        private float _shakeFrequency;
        private float _shakeDuration;
        private bool _isSync;
        private bool _isCustomMove;
        private float _shadowDistance = 29f;
        private float _smoothReductionProgress;
        private float _startCameraZPosition;
        private global::Assets.Core.Game.Battle.CameraSystem.CameraParams _smoothReductionTargetCameraParams;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _audioListenerGo;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.CameraSystem.CameraParams _cameraParams = new global::Assets.Core.Game.Battle.CameraSystem.CameraParams();

        public float CameraHeight
        {
            // PORTED_RVA: 0x4bec830
            get => _cameraParams.CameraHeight;
        }

        public float PitchAngle
        {
            // PORTED_RVA: 0x4bec848
            set => _cameraParams.AngleX = value;
        }

        public float MaximumCameraDistance
        {
            // PORTED_RVA: 0x4bec860
            get => _cameraParams.MaximumCameraDistance;
        }

        public float MinimumCameraDistance
        {
            // PORTED_RVA: 0x4bec878
            get => _cameraParams.MinimumCameraDistance;
        }

        // PORTED_RVA: 0x4bec890
        // PORTED_RVA: 0x4bec898
        public float TargetCameraDistance { get; private set; }

        // PORTED_RVA: 0x4bec8a0
        // PORTED_RVA: 0x4bec8a8
        public float OriginSpeedModifier { get; private set; }

        // PORTED_RVA: 0x4bec8b0
        // PORTED_RVA: 0x4bec8b8
        private bool Inited { get; set; }

        private global::Assets.Core.Manager.LoadingCameraController _loadingCamera
        {
            // PORTED_RVA: 0x4bec8c0
            get => _manager.LoadingScreenController;
        }

        // PORTED_RVA: 0x4bec8d8
        public void Init(global::Assets.Core.Manager.GameManager manager, global::UnityEngine.Transform characterTransform, bool isSync = false)
        {
            _isSync = isSync;
            _characterTransform = characterTransform;
            _targetTransform = characterTransform;
            _manager = manager;
            _cameraModelView = manager.ModelView.CameraModelView;
            global::System.Collections.Generic.IDictionary<string, object> cameraModes =
                global::Extensions.RawNodeExtension.GetNode(manager.References.ContentViews["camera_parameters"].ParamsNode, "camera_modes");
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in cameraModes)
            {
                _cameraViewModes.Add(pair.Key, new global::Assets.Core.Manager.ModelViews.CameraModeParamsDescription((global::System.Collections.Generic.IDictionary<string, object>)pair.Value));
            }
            _manager.ModelView.UiFrameModelView.OnDrawAll += OnEnableUiFrame;
            _manager.ModelView.UiFrameModelView.OnDrawOnlyUpperUi += OnDisableUiFrame;
            LocationCamera.enabled = true;
            _locationCameraSavedMask = LocationCamera.cullingMask;
            _cameraModelView.OnSetCameraDistance += SetCameraDistance;
            _cameraModelView.OnAddCameraDistance += AddCameraDistance;
            _cameraModelView.OnCameraModeChanged += CameraModeChanged;
            _cameraModelView.OnGetCameraEffectTransform += GetCameraEffectTransform;
            _cameraModelView.OnNeedSmoothReductionStateChanged += OnNeedSmoothReductionStateChanged;
            _cameraModelView.OnCameraShakeRequested += ShakeRequest;
            _manager.ModelView.BuilderModeModelView.OnOpenBuilderMode += EnableCameraModelViewSmoothFollow;
            _manager.ModelView.BuilderModeModelView.OnCloseBuilderMode += DisableCameraModelViewSmoothFollow;
            _cameraParams.SetParams(_cameraViewModes[_manager.ModelView.CameraModelView.CurrentCameraModeId]);
            UpdateCameraView();
            UpdateAudioListenerPosition();
            _loadingCamera.AttachToStack(LocationCamera);
            global::Assets.Core.Any.RuntimeStaticBatcher.OptimizeOverlayCameras(LocationCamera);
            OriginSpeedModifier = 10f;
            Inited = true;
            TargetCameraDistance = _cameraParams.DefaultDistance > 0f ? _cameraParams.DefaultDistance : 25f;
        }

        // PORTED_RVA: 0x4bed2ac
        private global::UnityEngine.Transform GetCameraEffectTransform()
        {
            return WeatherSfx.GetAttachTransform();
        }

        // PORTED_RVA: 0x4bed2c4
        private void OnNeedSmoothReductionStateChanged(bool state)
        {
            if (!state)
            {
                _smoothReductionTargetCameraParams = null;
                return;
            }
            _smoothReductionTargetCameraParams = GetSmoothReductionTargetCameraParams();
            _distanceForSmoothReduction = Transform.position - GetTargetPosition(GetActiveCameraParams());
            _smoothReductionProgress = 0f;
            _startCameraZPosition = CameraTransform.localPosition.z;
        }

        // PORTED_RVA: 0x4bed5e8
        public void SetShadowDistance(float distance)
        {
            _shadowDistance = distance;
            UpdateShadowDistance(_cameraDistance);
        }

        // PORTED_RVA: 0x4bed624
        private void OnDisableUiFrame()
        {
            LocationCamera.cullingMask = 0;
        }

        // PORTED_RVA: 0x4bed640
        private void OnEnableUiFrame()
        {
            LocationCamera.cullingMask = _locationCameraSavedMask;
        }

        // PORTED_RVA: 0x4bed660
        public void SetCustomMove(bool state)
        {
            _isCustomMove = state;
            if (state)
            {
                Transform.position = GetTargetPosition();
                _savedPosition = Transform.localPosition;
                _savedRotation = Transform.localRotation;
            }
            else
            {
                CustomMove.Stop();
                CustomRotation.Stop();
                Transform.localPosition = _savedPosition;
                Transform.localRotation = _savedRotation;
            }
        }

        // PORTED_RVA: 0x4bed72c
        public void Update()
        {
            if (!Inited)
            {
                return;
            }
            if (_isCustomMove)
            {
                UpdateFog();
                return;
            }
            float currentSpeedModifier = global::System.Math.Abs(_cameraModelView.CurrentSpeedModifier) > 0.001f
                ? _cameraModelView.CurrentSpeedModifier
                : OriginSpeedModifier;
            global::Assets.Core.Game.Battle.CameraSystem.CameraParams activeCameraParams = GetActiveCameraParams();
            CameraDistance = GetCameraDistance(activeCameraParams);
            global::UnityEngine.Vector3 targetPosition = GetTargetPosition(activeCameraParams) + GetShiftOfSmoothDistanceReductionToTarget(currentSpeedModifier, activeCameraParams);
            global::UnityEngine.Vector3 currentPosition = Transform.position;
            float sqrDistance = (currentPosition - targetPosition).sqrMagnitude;
            _cameraModelView.SetIsOnTargetPosition(sqrDistance < 0.001f);
            global::UnityEngine.Vector3 nextPos = _cameraModelView.SmoothFollow
                ? global::UnityEngine.Vector3.Lerp(currentPosition, targetPosition, CalculateLerpValue(sqrDistance, currentSpeedModifier))
                : targetPosition;
            if ((nextPos - currentPosition).sqrMagnitude > 1e-8f)
            {
                Transform.position = nextPos;
            }
            UpdateShake();
            global::UnityEngine.Quaternion targetRot = global::UnityEngine.Quaternion.Euler(activeCameraParams.AngleX, activeCameraParams.AngleY, 0f);
            if (global::UnityEngine.Quaternion.Angle(Transform.rotation, targetRot) > 0.001f)
            {
                Transform.rotation = global::UnityEngine.Quaternion.Slerp(
                    Transform.rotation,
                    targetRot,
                    activeCameraParams.ZoomSpeedModifier * global::UnityEngine.Time.deltaTime);
            }
            float zPosition = CalcCameraZPosition(currentSpeedModifier, activeCameraParams);
            global::UnityEngine.Vector3 nextCamLocalPos = new global::UnityEngine.Vector3(0f, 0f, zPosition) + _shakeShift;
            if ((nextCamLocalPos - CameraTransform.localPosition).sqrMagnitude > 1e-8f)
            {
                CameraTransform.localPosition = nextCamLocalPos;
            }
            UpdateFog();
            global::UnityEngine.Vector3 flatTargetPos = new global::UnityEngine.Vector3(targetPosition.x, 0f, targetPosition.z);
            if (_oldPos != flatTargetPos)
            {
                _oldPos = flatTargetPos;
                UpdateLightPosition(_oldPos);
            }

            // PORTED_RVA: 0x4bedcfc
            static float CalculateLerpValue(float cameraAndTargetSqrDistance, float speedModifier)
            {
                float value = speedModifier * global::UnityEngine.Time.deltaTime;
                if (cameraAndTargetSqrDistance <= 0.6f)
                {
                    value *= 1.7f;
                }
                return value;
            }

            // PORTED_RVA: 0x4bedba0
            global::UnityEngine.Vector3 GetShiftOfSmoothDistanceReductionToTarget(float speedModifier, global::Assets.Core.Game.Battle.CameraSystem.CameraParams cameraParams)
            {
                if (!_cameraModelView.NeedSmoothDistanceReductionToTarget)
                {
                    return global::UnityEngine.Vector3.zero;
                }
                float targetCameraZPosition = GetTargetCameraZPosition(cameraParams);
                if (global::UnityEngine.Mathf.Abs(targetCameraZPosition - _startCameraZPosition) < 0.0001f)
                {
                    _cameraModelView.CompleteSmoothDistanceReduction();
                    return global::UnityEngine.Vector3.zero;
                }
                float currentZ = CalcCameraZPosition(speedModifier, cameraParams);
                _smoothReductionProgress = (currentZ - _startCameraZPosition) / (targetCameraZPosition - _startCameraZPosition);
                if (global::UnityEngine.Mathf.Abs(_smoothReductionProgress - 1f) < 0.0001f)
                {
                    _cameraModelView.CompleteSmoothDistanceReduction();
                    return global::UnityEngine.Vector3.zero;
                }
                return global::UnityEngine.Vector3.Lerp(_distanceForSmoothReduction, global::UnityEngine.Vector3.zero, _smoothReductionProgress);
            }
        }

        // PORTED_RVA: 0x4bed474
        private global::Assets.Core.Game.Battle.CameraSystem.CameraParams GetActiveCameraParams()
        {
            if (IsCameraModeSmoothReduction())
            {
                return _smoothReductionTargetCameraParams;
            }
            return _cameraParams;
        }

        // PORTED_RVA: 0x4bee05c
        private bool IsCameraModeSmoothReduction()
        {
            return _cameraModelView.NeedSmoothDistanceReductionToTarget && _smoothReductionTargetCameraParams != null;
        }

        // PORTED_RVA: 0x4bed3b0
        private global::Assets.Core.Game.Battle.CameraSystem.CameraParams GetSmoothReductionTargetCameraParams()
        {
            string modeId = _cameraModelView.SmoothDistanceReductionTargetCameraModeId;
            if (string.IsNullOrEmpty(modeId))
            {
                return null;
            }
            if (_cameraViewModes.TryGetValue(modeId, out global::Assets.Core.Manager.ModelViews.CameraModeParamsDescription description))
            {
                return new global::Assets.Core.Game.Battle.CameraSystem.CameraParams(description);
            }
            return null;
        }

        // PORTED_RVA: 0x4bede38
        private float CalcCameraZPosition(float currentSpeedModifier, global::Assets.Core.Game.Battle.CameraSystem.CameraParams cameraParams)
        {
            float currentZ = CameraTransform.localPosition.z;
            float targetZ = GetTargetCameraZPosition(cameraParams);
            float speed = cameraParams.RegularInterpolate || IsCameraModeSmoothReduction() ? currentSpeedModifier : 1f;
            if (global::System.Math.Abs(targetZ - currentZ) > MinCameraMoveLenght)
            {
                return global::UnityEngine.Mathf.Lerp(currentZ, targetZ, speed * global::UnityEngine.Time.deltaTime);
            }
            return targetZ;
        }

        // PORTED_RVA: 0x4bee08c
        private float GetTargetCameraZPosition(global::Assets.Core.Game.Battle.CameraSystem.CameraParams cameraParams)
        {
            float distance = cameraParams.RegularInterpolate
                ? GetCameraDistance(cameraParams)
                : global::UnityEngine.Mathf.Lerp(cameraParams.MinimumCameraDistance, cameraParams.MaximumCameraDistance, _cameraModelView.TransportModelGetDriveSpeedNormalized * cameraParams.ZoomSpeedModifier);
            return -distance;
        }

        // PORTED_RVA: 0x4bedad0
        private float GetCameraDistance(global::Assets.Core.Game.Battle.CameraSystem.CameraParams cameraParams)
        {
            float distance = _cameraModelView.FollowingCameraDistance.HasValue
                ? _cameraModelView.FollowingCameraDistance.Value
                : TargetCameraDistance;
            return ClampCameraDistance(distance, cameraParams);
        }

        // PORTED_RVA: 0x4bee12c
        public void ResetCameraDistance()
        {
            TargetCameraDistance = NormCameraDistance;
        }

        // PORTED_RVA: 0x4bed4b0
        private global::UnityEngine.Vector3 GetTargetPosition(global::Assets.Core.Game.Battle.CameraSystem.CameraParams cameraParams = default)
        {
            if (cameraParams == null)
            {
                cameraParams = _cameraParams;
            }
            global::UnityEngine.Vector3 targetPosition = _cameraModelView.FollowCharacterTransform
                ? GetCharacterPosition()
                : _cameraModelView.TargetTransformPosition;
            if (!_cameraModelView.FollowTransform)
            {
                targetPosition = FollowPosition;
            }
            if (!_cameraModelView.FollowCharacterTransform && _cameraModelView.BlendCharacterAndFollowTransform != 0f)
            {
                targetPosition = global::UnityEngine.Vector3.Lerp(GetCharacterPosition(), targetPosition, _cameraModelView.BlendCharacterAndFollowTransform);
            }
            targetPosition.y = cameraParams.CameraHeight + (_cameraModelView.UseTargetPositionForCameraHeight ? targetPosition.y : 0f);
            return targetPosition + GetOffset(cameraParams);

            // PORTED_RVA: 0x4bee138
            global::UnityEngine.Vector3 GetCharacterPosition()
            {
                return _characterTransform != null ? _characterTransform.position : Transform.position;
            }

            // PORTED_RVA: 0x4bee1b8
            global::UnityEngine.Vector3 GetOffset(global::Assets.Core.Game.Battle.CameraSystem.CameraParams targetCameraParams)
            {
                if (_characterTransform != null && targetCameraParams.IsOffsetRelativeToCharacter)
                {
                    return _characterTransform.TransformDirection(targetCameraParams.CameraOffsetPosition);
                }
                return targetCameraParams.CameraOffsetPosition;
            }
        }

        // PORTED_RVA: 0x4bee268
        private void CameraModeChanged(string mode)
        {
            _cameraParams.SetParams(_cameraViewModes[mode]);
            UpdateCameraView();
            UpdateAudioListenerPosition();
        }

        // PORTED_RVA: 0x4bed19c
        private void UpdateCameraView()
        {
            LocationCamera.fieldOfView = _cameraParams.FieldOfView;
        }

        // PORTED_RVA: 0x4bee2e4
        public void SetCameraDistance(float distance)
        {
            TargetCameraDistance = ClampCameraDistance(distance, _cameraParams);
        }

        // PORTED_RVA: 0x4bee328
        public void AddCameraDistance(float distance)
        {
            TargetCameraDistance = ClampCameraDistance(TargetCameraDistance + distance, _cameraParams);
        }

        // PORTED_RVA: 0x4bee0f0
        private float ClampCameraDistance(float distance, global::Assets.Core.Game.Battle.CameraSystem.CameraParams cameraParams)
        {
            return global::UnityEngine.Mathf.Clamp(distance, cameraParams.MinimumCameraDistance, GetMaximumCameraDistance(cameraParams));
        }

        // PORTED_RVA: 0x4bee39c
        private float GetMaximumCameraDistance()
        {
            return _isSync ? SyncMaximumCameraDistance : _cameraParams.MaximumCameraDistance;
        }

        // PORTED_RVA: 0x4bee374
        private float GetMaximumCameraDistance(global::Assets.Core.Game.Battle.CameraSystem.CameraParams cameraParams)
        {
            return _isSync ? SyncMaximumCameraDistance : cameraParams.MaximumCameraDistance;
        }

        // PORTED_RVA: 0x4bedfcc
        public void UpdateLightPosition(global::UnityEngine.Vector3 pos)
        {
            global::UnityEngine.Vector3 targetPos = _targetTransform.position;
            global::UnityEngine.Vector3 targetForward = _targetTransform.forward;
            _pointLightPos.x = targetPos.x + targetForward.x * 0.5f;
            _pointLightPos.y = 2f;
            _pointLightPos.z = targetPos.z + targetForward.z * 0.5f;
            SunLightSystem.PointLight.transform.position = _pointLightPos;
        }

        // PORTED_RVA: 0x4bee3c8
        public void Shake(float power = 1f, float amplitude = 0.15f, float frequency = 10f, float duration = 1f)
        {
            _cameraModelView.Shake(new global::Assets.Core.Manager.ModelViews.CameraModelView.ShakeParams(power, amplitude, frequency, duration));
        }

        // PORTED_RVA: 0x4bee40c
        private void ShakeRequest(global::Assets.Core.Manager.ModelViews.CameraModelView.ShakeParams shakeParams)
        {
            _shakePower = shakeParams.Power;
            _shakeAmplitude = shakeParams.Amplitude;
            _shakeFrequency = shakeParams.Frequency;
            _shakeDuration = shakeParams.Duration;
        }

        // PORTED_RVA: 0x4bedd40
        private void UpdateShake()
        {
            if (_shakeDuration > 0f)
            {
                _shakeDuration = global::UnityEngine.Mathf.MoveTowards(_shakeDuration, 0f, global::UnityEngine.Time.deltaTime);
                float power = _shakePower;
                if (_shakeDuration <= 1f)
                {
                    power = global::UnityEngine.Mathf.Lerp(_shakePower, _shakeDuration, 1f - _shakeDuration);
                }
                float t = global::UnityEngine.Time.time * _shakeFrequency * _shakePower;
                float x = global::UnityEngine.Mathf.PerlinNoise(t, 0.5f) - 0.5f;
                float y = global::UnityEngine.Mathf.PerlinNoise(0.5f, t) - 0.5f;
                _shakeShift = new global::UnityEngine.Vector3(x, y, 0f) * (power * _shakeAmplitude);
            }
        }

        // PORTED_RVA: 0x4bedf40
        private void UpdateFog()
        {
            float scale = global::UnityEngine.Mathf.Abs(CameraTransform.localPosition.z) / _cameraParams.DefaultDistance;
            SunLightSystem.SetFogDistanceScale(scale);
            if (!SunLightSystem.IsCustomShadowDistance && global::UnityEngine.Mathf.Abs(_cameraDistance - scale) > 0.001f)
            {
                UpdateShadowDistance(scale);
            }
            _cameraDistance = scale;
        }

        // PORTED_RVA: 0x4bed5fc
        private void UpdateShadowDistance(float cameraDistance)
        {
            SunLightSystem.ShadowDistance = _shadowDistance * cameraDistance;
            SunLightSystem.UpdateSunLightRendering();
        }

        // PORTED_RVA: 0x4bed1c4
        private void UpdateAudioListenerPosition()
        {
            if (_audioListenerGo == null)
            {
                return;
            }
            _audioListenerGo.localPosition = _cameraParams.AudioListenerLocalPositionOffset;
            _audioListenerGo.localRotation = global::UnityEngine.Quaternion.Euler(_cameraParams.AudioListenerLocalRotationOffset);
        }

        // PORTED_RVA: 0x4bee420
        private void EnableCameraModelViewSmoothFollow()
        {
            _cameraModelView.SetSmoothFollow(true);
        }

        // PORTED_RVA: 0x4bee43c
        private void DisableCameraModelViewSmoothFollow()
        {
            _cameraModelView.SetSmoothFollow(false);
        }

        // PORTED_RVA: 0x4bee458
        public override void Dispose()
        {
            Inited = false;
            _loadingCamera.DetachFromStack(LocationCamera);
            _manager.ModelView.UiFrameModelView.OnDrawAll -= OnEnableUiFrame;
            _manager.ModelView.UiFrameModelView.OnDrawOnlyUpperUi -= OnDisableUiFrame;
            _manager.ModelView.BuilderModeModelView.OnOpenBuilderMode -= EnableCameraModelViewSmoothFollow;
            _manager.ModelView.BuilderModeModelView.OnCloseBuilderMode -= DisableCameraModelViewSmoothFollow;
            if (CustomMove != null)
            {
                CustomMove.Stop();
            }
            if (CustomRotation != null)
            {
                CustomRotation.Stop();
            }
            if (_cameraModelView == null)
            {
                return;
            }
            _cameraModelView.OnSetCameraDistance -= SetCameraDistance;
            _cameraModelView.OnAddCameraDistance -= AddCameraDistance;
            _cameraModelView.OnCameraModeChanged -= CameraModeChanged;
            _cameraModelView.OnGetCameraEffectTransform -= GetCameraEffectTransform;
            _cameraModelView.OnNeedSmoothReductionStateChanged -= OnNeedSmoothReductionStateChanged;
            _cameraModelView.OnCameraShakeRequested -= ShakeRequest;
            DisableCameraModelViewSmoothFollow();
            _cameraModelView = null;
        }

        // PORTED_RVA: 0x4bee8e0
        public CameraSystemController()
        {
        }
    }
}
