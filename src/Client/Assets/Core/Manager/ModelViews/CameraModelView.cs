// PORTED_CLASS: Assets.Core.Manager.ModelViews.CameraModelView
using System;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public sealed class CameraModelView
    {
        public struct ShakeParams
        {
            public float Power;
            public float Amplitude;
            public float Frequency;
            public float Duration;

            // PORTED_RVA: 0x58393cc
            public ShakeParams(float power = 1f, float amplitude = 0.15f, float frequency = 10f, float duration = 1f)
            {
                Power = power;
                Amplitude = amplitude;
                Frequency = frequency;
                Duration = duration;
            }
        }

        private Transform _targetTransform;
        private Camera _worldCamera;

        // PORTED_RVA: 0x58383d4
        public event Action<string> OnCameraModeChanged;

        // PORTED_RVA: 0x5838534
        public event Action<float> OnSetCameraDistance;

        // PORTED_RVA: 0x5838694
        public event Action<float> OnAddCameraDistance;

        // PORTED_RVA: 0x58387f4
        public event Func<Transform> OnGetCameraEffectTransform;

        // PORTED_RVA: 0x5838954
        public event Action<bool> OnNeedSmoothReductionStateChanged;

        // PORTED_RVA: 0x5838ac4
        public event Action<ShakeParams> OnCameraShakeRequested;

        // PORTED_RVA: 0x5838ab4
        public float TransportModelGetDriveSpeedNormalized { get; private set; }

        // PORTED_RVA: 0x5838c24
        public bool SmoothFollow { get; private set; }

        // PORTED_RVA: 0x5838c34
        public bool UseTargetPositionForCameraHeight { get; private set; }

        // PORTED_RVA: 0x5838c44
        public bool IsOnTargetPosition { get; private set; }

        // PORTED_RVA: 0x5838c54
        public Vector3 TargetTransformPosition => _targetTransform.position;

        // PORTED_RVA: 0x5838c6c
        public bool FollowCharacterTransform => _targetTransform == null;

        // PORTED_RVA: 0x5838ccc
        public float CurrentSpeedModifier { get; private set; }

        // PORTED_RVA: 0x5838cdc
        public bool FollowTransform { get; set; }

        // PORTED_RVA: 0x5838cec
        public float BlendCharacterAndFollowTransform { get; private set; }

        // PORTED_RVA: 0x5838cfc
        public bool NeedSmoothDistanceReductionToTarget { get; private set; }

        // PORTED_RVA: 0x5838d0c
        public float? FollowingCameraDistance { get; private set; }

        // PORTED_RVA: 0x5838d1c
        public string SmoothDistanceReductionTargetCameraModeId { get; private set; }

        // PORTED_RVA: 0x5838d2c
        public string CurrentCameraModeId { get; private set; }

        // PORTED_RVA: 0x5838d3c
        public Camera GlobalMapUiCamera { get; set; }

        // PORTED_RVA: 0x5838d4c
        public CameraModelView()
        {
            NeedSmoothDistanceReductionToTarget = false;
            FollowTransform = true;
        }

        // PORTED_RVA: 0x5838d70
        public Transform GetCameraEffectTransform()
        {
            return OnGetCameraEffectTransform?.Invoke();
        }

        // PORTED_RVA: 0x5838d90
        public void SetDrivingModeSpeed(float transportModelGetDriveSpeedNormalized)
        {
            TransportModelGetDriveSpeedNormalized = transportModelGetDriveSpeedNormalized;
        }

        // PORTED_RVA: 0x5838d98
        public void SetFollowing(float speedModifier, Transform target, bool setTarget = true, float? blendCharacterAndFollowTransform = null, bool? useTargetPositionForCameraHeight = null, float? cameraDistance = null, bool useSmoothDistanceReductionToTarget = false)
        {
            CurrentSpeedModifier = speedModifier;
            SmoothFollow = true;
            if (setTarget)
            {
                _targetTransform = target;
            }

            BlendCharacterAndFollowTransform = blendCharacterAndFollowTransform ?? BlendCharacterAndFollowTransform;
            UseTargetPositionForCameraHeight = useTargetPositionForCameraHeight ?? UseTargetPositionForCameraHeight;
            FollowingCameraDistance = cameraDistance;
            if (useSmoothDistanceReductionToTarget)
            {
                SetNeedSmoothReductionState(false);
            }
        }

        // PORTED_RVA: 0x5838f44
        public void ResetFollowing(float speedModifier = 0f, float? cameraDistance = null, bool useSmoothDistanceReductionToTarget = false)
        {
            _targetTransform = null;
            SmoothFollow = false;
            CurrentSpeedModifier = speedModifier;
            BlendCharacterAndFollowTransform = 0f;
            UseTargetPositionForCameraHeight = false;
            FollowingCameraDistance = null;
            if (cameraDistance.HasValue)
            {
                SetCameraDistance(cameraDistance.Value);
            }

            if (useSmoothDistanceReductionToTarget)
            {
                SetNeedSmoothReductionState(true);
            }
        }

        // PORTED_RVA: 0x5839058
        public void SetCameraModeSmoothly(string mode, float speedModifier = 0f)
        {
            SmoothDistanceReductionTargetCameraModeId = mode;
            CurrentSpeedModifier = speedModifier;
            if (NeedSmoothDistanceReductionToTarget)
            {
                OnNeedSmoothReductionStateChanged?.Invoke(true);
            }
            else
            {
                SetNeedSmoothReductionState(true);
            }
        }

        // PORTED_RVA: 0x58390c0
        public void CompleteSmoothDistanceReduction()
        {
            if (!string.IsNullOrEmpty(SmoothDistanceReductionTargetCameraModeId))
            {
                SetCameraMode(SmoothDistanceReductionTargetCameraModeId);
            }

            SetNeedSmoothReductionState(false);
        }

        // PORTED_RVA: 0x583903c
        public void SetCameraDistance(float distance)
        {
            OnSetCameraDistance?.Invoke(distance);
        }

        // PORTED_RVA: 0x583914c
        public void AddCameraDistance(float distance)
        {
            OnAddCameraDistance?.Invoke(distance);
        }

        // PORTED_RVA: 0x5838eb8
        public void SetNeedSmoothReductionState(bool state)
        {
            if (NeedSmoothDistanceReductionToTarget != state)
            {
                NeedSmoothDistanceReductionToTarget = state;
                if (!state)
                {
                    SmoothDistanceReductionTargetCameraModeId = null;
                }

                OnNeedSmoothReductionStateChanged?.Invoke(state);
            }
            else if (!state)
            {
                SmoothDistanceReductionTargetCameraModeId = null;
            }
        }

        // PORTED_RVA: 0x5839168
        public void SetSmoothFollow(bool smoothFollow)
        {
            SmoothFollow = smoothFollow;
        }

        // PORTED_RVA: 0x5839170
        public void SetDrivingMode()
        {
            SetCameraMode("driving_mode");
        }

        // PORTED_RVA: 0x58391b8
        public void SetDrivingAtvMode()
        {
            SetCameraMode("atv_driving_mode");
        }

        // PORTED_RVA: 0x5839200
        public void SetCutsceneMode()
        {
            SetCameraMode("cutscene_mode");
        }

        // PORTED_RVA: 0x5839248
        public void SetGlobalMode()
        {
            SetCameraMode("global_mode");
        }

        // PORTED_RVA: 0x5839290
        public void ResetCameraMode()
        {
            SetCameraMode("default_mode");
        }

        // PORTED_RVA: 0x5839100
        public void SetCameraMode(string mode)
        {
            CurrentCameraModeId = mode;
            OnCameraModeChanged?.Invoke(mode);
        }

        // PORTED_RVA: 0x58392d8
        public void SetIsOnTargetPosition(bool value)
        {
            IsOnTargetPosition = value;
        }

        // PORTED_RVA: 0x58392e0
        public void SetWorldCamera(Camera camera)
        {
            _worldCamera = camera;
        }

        // PORTED_RVA: 0x58392e8
        public Vector3 InverseTransformDirection(Vector3 direction)
        {
            if (_worldCamera != null)
            {
                return _worldCamera.transform.InverseTransformDirection(direction);
            }

            return direction;
        }

        // PORTED_RVA: 0x58393b0
        public void Shake(ShakeParams parameters)
        {
            OnCameraShakeRequested?.Invoke(parameters);
        }
    }
}
