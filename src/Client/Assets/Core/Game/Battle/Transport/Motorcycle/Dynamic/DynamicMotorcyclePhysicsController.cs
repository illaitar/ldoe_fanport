// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicMotorcyclePhysicsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic
{
    public sealed class DynamicMotorcyclePhysicsController : global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicTransportPhysicsController
    {
        private const float RollLimit = 45f;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicMotorcycleAnimationController _animationController;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Break Lerp Settings")]
        [global::UnityEngine.SerializeField]
        private float _brakeSpeed;
        [global::UnityEngine.SerializeField]
        private float _maxBrake;
        [global::UnityEngine.HeaderAttribute("Suspension Setup")]
        [global::UnityEngine.SerializeField]
        private float _maxRoll;
        [global::UnityEngine.RangeAttribute(0f, 20f)]
        [global::UnityEngine.SerializeField]
        private float _naturalFrequency;
        [global::UnityEngine.RangeAttribute(0f, 3f)]
        [global::UnityEngine.SerializeField]
        private float _dampingRatio;
        [global::UnityEngine.SerializeField]
        private bool _setSuspensionDistance;
        [global::UnityEngine.SerializeField]
        private bool _updateFrictionStiffness;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Wheels")]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> _wheels;
        private global::UnityEngine.Rigidbody _rigidbody;
        private float _targetBrakeTorque;
        private float _brakeTorque;
        private float _driveSpeedNormalized;
        private float _driftSpeedNormalized;
        private float _rollLerp;
        private float _inputTorqueOld;
        private global::Client.Game.Battle.Transport.DynamicParams.MotorcycleDynamicParameters _dynamicParameters;

        // PORTED_RVA: 0x4a63ea8
        public override global::UnityEngine.Rigidbody Rigidbody => _rigidbody;

        // PORTED_RVA: 0x4a63eb0
        protected override void OnInit()
        {
            base.OnInit();
            _rigidbody = _transportContainer.Rigidbody;
            _dynamicParameters = (global::Client.Game.Battle.Transport.DynamicParams.MotorcycleDynamicParameters)_model.DynamicParameters;
            SetupSuspension();
        }

        // PORTED_RVA: 0x4a6425c
        public override void UpdateController()
        {
            if (!InitedController)
            {
                return;
            }

            UpdateSurface();
            UpdateBikeRoll();
            UpdateBrake();
            OnPhysicsChanged(_rigidbody.linearVelocity, _rigidbody.rotation, global::UnityEngine.Time.fixedDeltaTime);
        }

        // PORTED_RVA: 0x4a6432c
        private void UpdateSurface()
        {
            _model.UpdateSurface(_battleController.LocationController.RoadsController);
        }

        // PORTED_RVA: 0x4a64120
        private void SetupSuspension()
        {
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _wheels)
            {
                wheel.TryToUpdateSuspension(_naturalFrequency, _dampingRatio, _setSuspensionDistance);
            }
        }

        // PORTED_RVA: 0x4a64534
        private void UpdateBrake()
        {
            if (_targetBrakeTorque > 0f)
            {
                _brakeTorque = global::UnityEngine.Mathf.Lerp(_brakeTorque, global::UnityEngine.Mathf.Min(_targetBrakeTorque, _maxBrake), _brakeSpeed * global::UnityEngine.Time.fixedDeltaTime);
            }
            else
            {
                _brakeTorque = _targetBrakeTorque;
            }

            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _wheels)
            {
                if (wheel.IsBreaking)
                {
                    wheel.WheelCollider.brakeTorque = _brakeTorque;
                }
            }
        }

        // PORTED_RVA: 0x4a6435c
        private void UpdateBikeRoll()
        {
            global::UnityEngine.Vector3 angularVelocity = _rigidbody.angularVelocity;
            float targetRoll = global::UnityEngine.Mathf.Clamp(-(angularVelocity.y * _maxRoll * (_driftSpeedNormalized + _driveSpeedNormalized)), -RollLimit, RollLimit);
            _rollLerp = global::UnityEngine.Mathf.Lerp(_rollLerp, targetRoll, global::UnityEngine.Time.deltaTime * 5f);
            float eulerX = _rigidbody.rotation.eulerAngles.x;
            float clampedX = global::UnityEngine.Mathf.Clamp(eulerX, eulerX < 180f ? 0f : 290f, eulerX < 180f ? 50f : 360f);
            CachedTransform.rotation = global::UnityEngine.Quaternion.Euler(clampedX, _rigidbody.rotation.eulerAngles.y, _rollLerp);
        }

        // PORTED_RVA: 0x4a64980
        protected override void UpdatePhysics()
        {
            float steerAngle = _dynamicParameters.SteerAngle;
            float torque = _dynamicParameters.Torque;
            float breakTorque = _dynamicParameters.BreakTorque;
            global::UnityEngine.Vector3 velocity = _rigidbody.linearVelocity;
            global::UnityEngine.Vector3 forward = _rigidbody.rotation * global::UnityEngine.Vector3.forward;
            _driveSpeedNormalized = global::UnityEngine.Mathf.Abs(velocity.magnitude * global::UnityEngine.Vector3.Dot(velocity, forward)) / (float)_model.Resources["forward_speed"].GetAmount();
            global::UnityEngine.Vector3 right = _rigidbody.rotation * global::UnityEngine.Vector3.right;
            _driftSpeedNormalized = global::UnityEngine.Mathf.Abs(velocity.magnitude * global::UnityEngine.Vector3.Dot(velocity, right)) / (float)_model.Resources["forward_speed"].GetAmount();
            _targetBrakeTorque = breakTorque;
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _wheels)
            {
                wheel.UpdateWheelPhysics(_model.InputTorque, steerAngle, torque, _updateFrictionStiffness);
            }

            _animationController.UpdatePhysicsBasedParams(steerAngle);
        }

        // PORTED_RVA: 0x4a64ebc
        public DynamicMotorcyclePhysicsController()
        {
            _brakeSpeed = 500f;
            _maxBrake = 500f;
            _maxRoll = 12.5f;
            _naturalFrequency = 10f;
            _dampingRatio = 0.8f;
            _setSuspensionDistance = true;
            _updateFrictionStiffness = true;
        }
    }
}
