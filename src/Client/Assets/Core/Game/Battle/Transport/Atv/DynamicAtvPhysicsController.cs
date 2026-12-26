// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Atv.DynamicAtvPhysicsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Atv
{
    public sealed class DynamicAtvPhysicsController : global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicTransportPhysicsController
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Test")]
        [global::UnityEngine.SerializeField]
        private bool _checkAllWheelsForCalcSurface;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Settings")]
        [global::UnityEngine.SerializeField]
        private float _angularDamping;
        [global::UnityEngine.SerializeField]
        private float _torqueLerpPower;
        [global::UnityEngine.SerializeField]
        private float _helpRotateLerpPower;
        [global::UnityEngine.SerializeField]
        private float _pivotMoveFixLightCoef;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Break Lerp Settings")]
        [global::UnityEngine.SerializeField]
        private float _brakeSpeed;
        [global::UnityEngine.SerializeField]
        private float _maxBrake;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Wheels")]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> _leftWheels;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> _rightWheels;
        private global::Client.Game.Battle.Transport.DynamicParams.AtvDynamicParameters _dynamicParameters;
        private float _currentLeftTorque;
        private float _currentRightTorque;
        private float _currentHelpRotate;
        private float _leftBrakeTorque;
        private float _rightBrakeTorque;
        private global::UnityEngine.Vector3[] _positionsForCalcSurface;

        // PORTED_RVA: 0x4a69034
        public override global::UnityEngine.Rigidbody Rigidbody => _transportContainer.Rigidbody;

        // PORTED_RVA: 0x4a6904c
        protected override void OnInit()
        {
            base.OnInit();
            _dynamicParameters = (global::Client.Game.Battle.Transport.DynamicParams.AtvDynamicParameters)_model.DynamicParameters;
            _positionsForCalcSurface = new global::UnityEngine.Vector3[_leftWheels.Count + _rightWheels.Count + 1];
        }

        // PORTED_RVA: 0x4a6913c
        public override void UpdateController()
        {
            if (!InitedController)
            {
                return;
            }

            UpdateSurface();
            UpdateBrake();
            UpdateTurningPhysics();
            OnPhysicsChanged(Rigidbody.linearVelocity, Rigidbody.rotation, global::UnityEngine.Time.fixedDeltaTime);
            CompensateMoveForwardInPivotRotate();
            CompensateAtvRoll();
        }

        // PORTED_RVA: 0x4a69238
        private void UpdateSurface()
        {
            if (_checkAllWheelsForCalcSurface)
            {
                UpdateSurfaceByWheels();
            }
            else
            {
                _model.UpdateSurface(_battleController.LocationController.RoadsController);
            }
        }

        // PORTED_RVA: 0x4a699f8
        private void UpdateSurfaceByWheels()
        {
            int idx = 0;
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _leftWheels)
            {
                _positionsForCalcSurface[idx++] = wheel.WheelCollider.transform.position;
            }

            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _rightWheels)
            {
                _positionsForCalcSurface[idx++] = wheel.WheelCollider.transform.position;
            }

            _positionsForCalcSurface[idx] = Rigidbody.worldCenterOfMass;
            _model.UpdateSurfaceByPositions(_battleController.LocationController.RoadsController, _positionsForCalcSurface);
        }

        // PORTED_RVA: 0x4a69278
        private void UpdateBrake()
        {
            _leftBrakeTorque = _dynamicParameters.LeftBreakTorque > 0f
                ? global::UnityEngine.Mathf.Lerp(_leftBrakeTorque, global::UnityEngine.Mathf.Min(_dynamicParameters.LeftBreakTorque, _maxBrake), _brakeSpeed * global::UnityEngine.Time.fixedDeltaTime)
                : _dynamicParameters.LeftBreakTorque;

            _rightBrakeTorque = _dynamicParameters.RightBreakTorque > 0f
                ? global::UnityEngine.Mathf.Lerp(_rightBrakeTorque, global::UnityEngine.Mathf.Min(_dynamicParameters.RightBreakTorque, _maxBrake), _brakeSpeed * global::UnityEngine.Time.fixedDeltaTime)
                : _dynamicParameters.RightBreakTorque;

            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _leftWheels)
            {
                wheel.WheelCollider.brakeTorque = _leftBrakeTorque;
            }

            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _rightWheels)
            {
                wheel.WheelCollider.brakeTorque = _rightBrakeTorque;
            }
        }

        // PORTED_RVA: 0x4a69d0c
        protected override void UpdatePhysics()
        {
            _currentLeftTorque = global::UnityEngine.Mathf.Lerp(_currentLeftTorque, _dynamicParameters.LeftTorque, _torqueLerpPower * global::UnityEngine.Time.fixedDeltaTime);
            _currentRightTorque = global::UnityEngine.Mathf.Lerp(_currentRightTorque, _dynamicParameters.RightTorque, _torqueLerpPower * global::UnityEngine.Time.fixedDeltaTime);
            UpdateTrackPhysics(_leftWheels, _currentLeftTorque);
            UpdateTrackPhysics(_rightWheels, _currentRightTorque);
        }

        // PORTED_RVA: 0x4a69568
        private void UpdateTurningPhysics()
        {
            _currentHelpRotate = global::UnityEngine.Mathf.Lerp(_currentHelpRotate, _dynamicParameters.HelpRotation, _helpRotateLerpPower * global::UnityEngine.Time.fixedDeltaTime);
            if (global::UnityEngine.Mathf.Abs(_currentHelpRotate) > 0.01f)
            {
                Rigidbody.AddRelativeTorque(0f, _currentHelpRotate, 0f, global::UnityEngine.ForceMode.Force);
            }
            else
            {
                global::UnityEngine.Vector3 angularVelocity = Rigidbody.angularVelocity;
                angularVelocity.y = global::UnityEngine.Mathf.Lerp(angularVelocity.y, 0f, _angularDamping * global::UnityEngine.Time.fixedDeltaTime);
                Rigidbody.angularVelocity = angularVelocity;
            }
        }

        // PORTED_RVA: 0x4a69ddc
        private void UpdateTrackPhysics(global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> wheels, float torque)
        {
            int groundedCount = 0;
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in wheels)
            {
                if (wheel.WheelCollider.isGrounded)
                {
                    groundedCount++;
                }
            }

            int totalCount = wheels.Count;
            float perWheelTorque = (totalCount * torque) / (groundedCount != 0 ? groundedCount : totalCount);
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in wheels)
            {
                wheel.UpdateWheelPhysics(_model.InputTorque, 0f, perWheelTorque, false);
            }
        }

        // PORTED_RVA: 0x4a6981c
        private void CompensateAtvRoll()
        {
            float x = Rigidbody.rotation.eulerAngles.x;
            x = x < 180f ? global::UnityEngine.Mathf.Clamp(x, 0f, 50f) : global::UnityEngine.Mathf.Clamp(x, 290f, 360f);
            float y = Rigidbody.rotation.eulerAngles.y;
            float z = Rigidbody.rotation.eulerAngles.z;
            z = z < 180f ? global::UnityEngine.Mathf.Clamp(z, 0f, 30f) : global::UnityEngine.Mathf.Clamp(z, 330f, 360f);
            CachedTransform.rotation = global::UnityEngine.Quaternion.Euler(x, y, z);
        }

        // PORTED_RVA: 0x4a69698
        private void CompensateMoveForwardInPivotRotate()
        {
            if (!_dynamicParameters.IsPivot)
            {
                return;
            }

            global::UnityEngine.Vector3 velocity = Rigidbody.linearVelocity;
            global::UnityEngine.Vector3 forward = transform.forward;
            global::UnityEngine.Vector3 right = transform.right;
            Rigidbody.AddForce(-forward * global::UnityEngine.Vector3.Dot(velocity, forward) * _pivotMoveFixLightCoef, global::UnityEngine.ForceMode.Acceleration);
            Rigidbody.AddForce(-right * global::UnityEngine.Vector3.Dot(velocity, right) * _pivotMoveFixLightCoef, global::UnityEngine.ForceMode.Acceleration);
        }

        // PORTED_RVA: 0x4a6a04c
        public DynamicAtvPhysicsController()
        {
            _angularDamping = 5f;
            _torqueLerpPower = 5f;
            _helpRotateLerpPower = 25000f;
            _pivotMoveFixLightCoef = 5f;
            _brakeSpeed = 500f;
            _maxBrake = 500f;
        }
    }
}
