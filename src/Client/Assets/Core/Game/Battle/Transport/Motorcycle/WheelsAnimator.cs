// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.WheelsAnimator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public sealed class WheelsAnimator
    {
        private readonly global::Assets.Core.Models.Transport.TransportModel _transportModel;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> _wheels;
        private readonly global::UnityEngine.Rigidbody _rigidbody;
        private readonly global::UnityEngine.Transform _bikeTransform;
        private readonly global::System.Collections.Generic.IDictionary<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer, global::Assets.Core.Game.Battle.Transport.RearSuspensionProperties> _rearSuspensionProperties;
        private float _driveSpeedNormalized;
        private float _steerAngleView;
        private float _steerAngleNormalized;
        private float _inputTorqueOld;

        // PORTED_RVA: 0x4a622f8
        public WheelsAnimator(global::Assets.Core.Models.Transport.TransportModel transportModel, global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> wheels, global::UnityEngine.Rigidbody rigidbody, global::UnityEngine.Transform bikeTransform)
        {
            _rearSuspensionProperties = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer, global::Assets.Core.Game.Battle.Transport.RearSuspensionProperties>();
            _transportModel = transportModel;
            _wheels = wheels;
            _rigidbody = rigidbody;
            _bikeTransform = bikeTransform;
            SetupRearWheelsStartPositions();
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _wheels)
            {
                wheel.LoadFrictionSfx(_transportModel.Context.ModelView.LoadManager, _transportModel.SurfaceDescription);
            }
        }

        // PORTED_RVA: 0x4a628cc
        public void UpdateWheels()
        {
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _wheels)
            {
                UpdateWheelTransform(wheel);
                wheel.UpdateRearWheel(_driveSpeedNormalized);
                UpdateWheelSfx(wheel);
            }
        }

        // PORTED_RVA: 0x4a6254c
        private void SetupRearWheelsStartPositions()
        {
            _rearSuspensionProperties.Clear();
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in _wheels)
            {
                if (!wheel.ForkedRearWheel)
                {
                    continue;
                }

                global::UnityEngine.Vector3 wheelPosLocal = _bikeTransform.InverseTransformPoint(wheel.WheelBone.position);
                global::UnityEngine.Vector3 forkPosLocal = _bikeTransform.InverseTransformPoint(wheel.RearForkBone.position);
                _rearSuspensionProperties.Add(wheel, new global::Assets.Core.Game.Battle.Transport.RearSuspensionProperties
                {
                    Direction = wheelPosLocal - forkPosLocal,
                    Rotation = wheel.RearForkBone.localEulerAngles
                });
            }
        }

        // PORTED_RVA: 0x4a62a28
        private void UpdateWheelTransform(global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel)
        {
            wheel.WheelCollider.GetWorldPose(out global::UnityEngine.Vector3 pos, out global::UnityEngine.Quaternion rot);
            if (wheel.UseFork)
            {
                wheel.UpdateForkWheel(_bikeTransform.InverseTransformPoint(pos), _steerAngleView, _steerAngleNormalized);
            }
            else if (wheel.ForkedRearWheel)
            {
                UpdateForkedRearWheel(wheel, pos, rot);
            }
            else
            {
                wheel.WheelBone.position = pos;
                wheel.WheelBone.rotation = rot;
            }
        }

        // PORTED_RVA: 0x4a62b90
        private void UpdateForkedRearWheel(global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel, global::UnityEngine.Vector3 wheelObjectPosition, global::UnityEngine.Quaternion wheelObjectRotation)
        {
            wheel.WheelBone.rotation = wheelObjectRotation;
            global::Assets.Core.Game.Battle.Transport.RearSuspensionProperties rearSuspensionProperties = _rearSuspensionProperties[wheel];
            global::UnityEngine.Vector3 forkPosLocal = _bikeTransform.InverseTransformPoint(wheel.RearForkBone.position);
            global::UnityEngine.Vector3 wheelPosLocal = _bikeTransform.InverseTransformPoint(wheelObjectPosition);
            float angle = global::UnityEngine.Vector3.Angle(rearSuspensionProperties.Direction, wheelPosLocal - forkPosLocal);
            global::UnityEngine.Vector3 targetEuler = rearSuspensionProperties.Rotation + new global::UnityEngine.Vector3(angle, 0f, 0f);
            if (wheel.RearForkBone.localEulerAngles != targetEuler)
            {
                wheel.RearForkBone.localEulerAngles = targetEuler;
            }
        }

        // PORTED_RVA: 0x4a62b00
        private void UpdateWheelSfx(global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel)
        {
            if (_rigidbody.linearVelocity.sqrMagnitude > 16f)
            {
                wheel.UpdateWheelSfx(_transportModel.Context.ModelView.LoadManager, _transportModel.SurfaceDescription);
            }
        }

        // PORTED_RVA: 0x4a62ec8
        public void UpdatePhysicsParams(float steerAngleNormalized, float steerAngleView, float driveSpeedNormalized)
        {
            _steerAngleNormalized = steerAngleNormalized;
            _steerAngleView = steerAngleView;
            _driveSpeedNormalized = driveSpeedNormalized;
        }
    }
}
