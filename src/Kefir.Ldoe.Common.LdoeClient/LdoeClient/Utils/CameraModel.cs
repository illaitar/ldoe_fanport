// PORTED_CLASS: LdoeClient.Utils.CameraModel
using System;
using Models.Maths;

namespace LdoeClient.Utils
{
    public class CameraModel : ICameraModel
    {
        private readonly float _pitchAngleDefault;
        private readonly float _defaultDistance;
        private readonly float _minDistance;
        private readonly float _maxDistance;
        private float _pitchAngle;
        private float _distance;
        private Vector2D _swipeVector;
        private float _pinchStartDistanceValue;
        private Vector2D _gridScale;

        // PORTED_RVA: 0x8921f74
        // PORTED_RVA: 0x8922024
        public event Action<float> PitchAngleChanged;

        // PORTED_RVA: 0x89220d4
        // PORTED_RVA: 0x8922184
        public event Action<float> DistanceChanged;

        public float PitchAngle
        {
            // PORTED_RVA: 0x8922338
            set
            {
                _pitchAngle = value;
                PitchAngleChanged?.Invoke(_pitchAngle);
            }
        }

        public float Distance
        {
            // PORTED_RVA: 0x89223f0
            get => _distance;
            // PORTED_RVA: 0x8922358
            set
            {
                _distance = Clamp(value, _minDistance, _maxDistance);
                DistanceChanged?.Invoke(value);
            }
        }

        public Vector2D SwipeVector
        {
            // PORTED_RVA: 0x8922418
            get => _swipeVector;
            // PORTED_RVA: 0x8922420
            set => _swipeVector = value;
        }

        public Vector2D GridScale
        {
            // PORTED_RVA: 0x8922428
            set => _gridScale = value;
        }

        // PORTED_RVA: 0x8922234
        public CameraModel(float pitchAngleDefault, float defaultDistance, float minDistance, float maxDistance)
        {
            _pitchAngleDefault = pitchAngleDefault;
            _defaultDistance = defaultDistance;
            _minDistance = minDistance;
            _maxDistance = maxDistance;
            _pitchAngle = pitchAngleDefault;
            _distance = defaultDistance;
        }

        // PORTED_RVA: 0x8922278
        public void Reset()
        {
            PitchAngle = _pitchAngleDefault;
            Distance = _defaultDistance;
            _swipeVector = Vector2D.Zero;
            _pinchStartDistanceValue = 0f;
        }

        // PORTED_RVA: 0x8922398
        public void OnPinchStart(float targetCameraDistance)
        {
            _pinchStartDistanceValue = targetCameraDistance;
        }

        // PORTED_RVA: 0x89223a0
        public void OnPinchProceed(float totalMagnitudePinch)
        {
            Distance = _pinchStartDistanceValue + totalMagnitudePinch * -0.125f;
        }

        // PORTED_RVA: 0x89223f8
        private float Clamp(float value, float min, float max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }
    }
}
