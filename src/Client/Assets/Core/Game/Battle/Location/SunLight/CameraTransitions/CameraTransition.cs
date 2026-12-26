// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransition
namespace Assets.Core.Game.Battle.Location.SunLight.CameraTransitions
{
    [global::UnityEngine.CreateAssetMenuAttribute(fileName = "NewCameraTransition", menuName = "ScriptableObjects/CameraTransition", order = 0)]
    public sealed class CameraTransition : global::UnityEngine.ScriptableObject
    {
        private enum MotionType
        {
            ConstantSpeed = 0,
            ConstantTime = 1,
        }

        [global::UnityEngine.SerializeField]
        private bool _isPositionParameterEnabled = true;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector3 _defaultTargetPosition = global::UnityEngine.Vector3.zero;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector3 _offset = global::UnityEngine.Vector3.zero;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransition.MotionType _positionMotionType;
        [global::UnityEngine.SerializeField]
        private float _positionTransitionSpeed = 100f;
        [global::UnityEngine.SerializeField]
        private float _positionTransitionDuration = 1f;
        [global::UnityEngine.SerializeField]
        private bool _isZoomParameterEnabled = true;
        [global::UnityEngine.SerializeField]
        [global::UnityEngine.RangeAttribute(0f, 1f)]
        private float _defaultTargetZoom;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransition.MotionType _zoomMotionType;
        [global::UnityEngine.SerializeField]
        private float _zoomTransitionSpeed = 5f;
        [global::UnityEngine.SerializeField]
        private float _zoomTransitionDuration = 1f;
        private global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.TransitionParameter<global::UnityEngine.Vector3> _positionParameter =
            global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.EmptyTransitionParameter<global::UnityEngine.Vector3>.Instance;
        private global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.TransitionParameter<float> _zoomParameter =
            global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.EmptyTransitionParameter<float>.Instance;

        // PORTED_RVA: 0x4b913c0
        // PORTED_RVA: 0x4b913c8
        public bool Running { get; private set; }

        // PORTED_RVA: 0x4b913d0
        public void SetPositionParameter(global::UnityEngine.Vector3 sourcePosition, global::System.Nullable<global::UnityEngine.Vector3> targetPosition = default)
        {
            if (!_isPositionParameterEnabled)
            {
                return;
            }
            global::UnityEngine.Vector3 destination = (targetPosition ?? _defaultTargetPosition) + _offset;
            _positionParameter = new global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.Vector3TransitionParameter(sourcePosition, destination);
        }

        // PORTED_RVA: 0x4b91580
        public void SetZoomParameter(float sourcePosition, global::System.Nullable<float> targetPosition = default)
        {
            if (!_isZoomParameterEnabled)
            {
                return;
            }
            float destination = targetPosition ?? _defaultTargetZoom;
            _zoomParameter = new global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.FloatTransitionParameter(sourcePosition, destination);
        }

        // PORTED_RVA: 0x4b9169c
        public void Run()
        {
            Running = true;
        }

        // PORTED_RVA: 0x4b916a8
        public global::System.ValueTuple<global::UnityEngine.Vector3, float> Update()
        {
            if (!Running)
            {
                return new global::System.ValueTuple<global::UnityEngine.Vector3, float>(global::UnityEngine.Vector3.zero, 0f);
            }
            global::System.ValueTuple<bool, global::UnityEngine.Vector3> positionResult = UpdatePosition();
            global::System.ValueTuple<bool, float> zoomResult = UpdateZoom();
            if (positionResult.Item1 && zoomResult.Item1)
            {
                Running = false;
                ResetParameters();
            }
            return new global::System.ValueTuple<global::UnityEngine.Vector3, float>(positionResult.Item2, zoomResult.Item2);
        }

        // PORTED_RVA: 0x4b918ec
        public void Break()
        {
            Running = false;
            ResetParameters();
        }

        // PORTED_RVA: 0x4b917ac
        private global::System.ValueTuple<bool, global::UnityEngine.Vector3> UpdatePosition()
        {
            switch (_positionMotionType)
            {
                case global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransition.MotionType.ConstantSpeed:
                    return _positionParameter.ConstantSpeedUpdate(global::UnityEngine.Time.deltaTime, _positionTransitionSpeed);
                case global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransition.MotionType.ConstantTime:
                    return _positionParameter.ConstantTimeUpdate(global::UnityEngine.Time.deltaTime, _positionTransitionDuration);
                default:
                    throw new global::System.ArgumentOutOfRangeException();
            }
        }

        // PORTED_RVA: 0x4b9184c
        private global::System.ValueTuple<bool, float> UpdateZoom()
        {
            switch (_zoomMotionType)
            {
                case global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransition.MotionType.ConstantSpeed:
                    return _zoomParameter.ConstantSpeedUpdate(global::UnityEngine.Time.deltaTime, _zoomTransitionSpeed);
                case global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransition.MotionType.ConstantTime:
                    return _zoomParameter.ConstantTimeUpdate(global::UnityEngine.Time.deltaTime, _zoomTransitionDuration);
                default:
                    throw new global::System.ArgumentOutOfRangeException();
            }
        }

        // PORTED_RVA: 0x4b918f4
        private void ResetParameters()
        {
            _positionParameter = global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.EmptyTransitionParameter<global::UnityEngine.Vector3>.Instance;
            _zoomParameter = global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.EmptyTransitionParameter<float>.Instance;
        }

        // PORTED_RVA: 0x4b91a84
        public CameraTransition()
        {
        }
    }
}
