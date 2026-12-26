// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Atv.DynamicAtvAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Atv
{
    public sealed class DynamicAtvAnimationController : global::Assets.Core.Game.Battle.Transport.Atv.AtvAnimationController
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Rigidbody _rigidbody;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Animations Settings")]
        [global::UnityEngine.SerializeField]
        private float _forwardMoveModifier;
        [global::UnityEngine.SerializeField]
        private float _rotationAccelerationModifier;
        [global::UnityEngine.SerializeField]
        private float _totalMultiplier;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Left")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Renderer _leftTrack;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> _leftWheels;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Right")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Renderer _rightTrack;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> _rightWheels;
        private const float RpmToRps = 0.016666668f;

        // PORTED_RVA: 0x4a689cc
        protected override void OnInit()
        {
            base.OnInit();
            UpdateTrackMaterial(_leftTrack, _dynamicParameters.LeftTrackTextureOffset);
            UpdateTrackMaterial(_rightTrack, _dynamicParameters.RightTrackTextureOffset);
        }

        // PORTED_RVA: 0x4a68a1c
        public override void UpdateAnimations()
        {
            if (!InitedController)
            {
                return;
            }

            base.UpdateAnimations();
            AnimateTracks();
        }

        // PORTED_RVA: 0x4a68a44
        private void AnimateTracks()
        {
            (float leftRps, float leftRadius) = GetFirstGroundedWheelRps(_leftWheels);
            (float rightRps, float rightRadius) = GetFirstGroundedWheelRps(_rightWheels);
            float rotAccel = (_dynamicParameters.HelpRotation / _rigidbody.mass) * _rotationAccelerationModifier;

            float leftSpeed = _totalMultiplier * (leftRps * _forwardMoveModifier + rotAccel);
            _dynamicParameters.LeftTrackTextureOffset = global::UnityEngine.Mathf.Repeat(_dynamicParameters.LeftTrackTextureOffset - leftSpeed * global::UnityEngine.Time.fixedDeltaTime, 1f);
            UpdateTrackMaterial(_leftTrack, _dynamicParameters.LeftTrackTextureOffset);
            RotateWheels(_leftWheels, leftSpeed, leftRadius);

            float rightSpeed = _totalMultiplier * (rightRps * _forwardMoveModifier - rotAccel);
            _dynamicParameters.RightTrackTextureOffset = global::UnityEngine.Mathf.Repeat(_dynamicParameters.RightTrackTextureOffset - rightSpeed * global::UnityEngine.Time.fixedDeltaTime, 1f);
            UpdateTrackMaterial(_rightTrack, _dynamicParameters.RightTrackTextureOffset);
            RotateWheels(_rightWheels, rightSpeed, rightRadius);
        }

        // PORTED_RVA: 0x4a68bbc
        private static global::System.ValueTuple<float, float> GetFirstGroundedWheelRps(global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> wheels)
        {
            if (wheels.Count == 0)
            {
                return new global::System.ValueTuple<float, float>(0f, 1f);
            }

            float rpm = wheels[0].WheelCollider.rpm;
            float radius = wheels[0].WheelCollider.radius;
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in wheels)
            {
                if (wheel.WheelCollider.isGrounded)
                {
                    rpm = wheel.WheelCollider.rpm;
                    radius = wheel.WheelCollider.radius;
                    break;
                }
            }

            return new global::System.ValueTuple<float, float>(rpm * RpmToRps, radius);
        }

        // PORTED_RVA: 0x4a68e38
        private static void RotateWheels(global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> wheels, float speed, float radius)
        {
            float baseAngle = global::UnityEngine.Time.fixedDeltaTime * speed * 360f;
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer wheel in wheels)
            {
                wheel.WheelBone.Rotate(baseAngle * (radius / wheel.WheelCollider.radius), 0f, 0f, global::UnityEngine.Space.Self);
            }
        }

        // PORTED_RVA: 0x4a68fc8
        public DynamicAtvAnimationController()
        {
            _forwardMoveModifier = 1f;
            _rotationAccelerationModifier = 0.1f;
            _totalMultiplier = 1f;
        }
    }
}
