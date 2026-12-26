// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public sealed class BikeWheelContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.HeaderAttribute("Wheel")]
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.WheelCollider WheelCollider;
        public global::UnityEngine.Transform WheelBone;
        public global::UnityEngine.Vector3 WheelBoneOffset;
        [global::UnityEngine.HeaderAttribute("Parameters")]
        public bool IsSteering;
        public bool IsMotor;
        public bool IsBreaking;
        public bool IsSmokes;
        [global::UnityEngine.HeaderAttribute("Fork")]
        public bool UseFork;
        public global::UnityEngine.Transform SteeringWheelBone;
        public global::UnityEngine.Transform ForkBone;
        public global::UnityEngine.Transform ForkDamper;
        public global::UnityEngine.Transform HandleLeft;
        public global::UnityEngine.Transform HandleRight;
        public float HandlesRotation;
        [global::UnityEngine.HeaderAttribute("RearFork")]
        public bool ForkedRearWheel;
        public global::UnityEngine.Transform RearForkBone;
        [global::UnityEngine.HeaderAttribute("FrictionSfx")]
        public global::UnityEngine.Transform FrictionSfxTransform;
        public global::UnityEngine.ParticleSystem FrictionSfxParticles;
        public float FrictionSfxPower;
        public float FrictionSfxForward;
        public float FrictionSfxSideways;
        public float FrictionSfxEmitCount;
        [global::UnityEngine.HideInInspector]
        public float WheelSpring;
        [global::UnityEngine.HideInInspector]
        public float WheelSpringTarget;
        [global::UnityEngine.HeaderAttribute("Suspension Setup")]
        public bool OverrideSuspensionSetups;
        [global::UnityEngine.RangeAttribute(0f, 20f)]
        public float NaturalFrequency;
        [global::UnityEngine.RangeAttribute(0f, 3f)]
        public float DampingRatio;
        public bool SetSuspensionDistance;
        public bool UpdateFrictionStiffness;
        private readonly global::System.Collections.Generic.Dictionary<string, global::UnityEngine.ParticleSystem> _frictionSfxParticles;

        // PORTED_RVA: 0x4a59320
        public void LoadFrictionSfx(global::Assets.Core.Manager.LoadManager loadManager, global::Assets.Core.Models.Transport.SurfaceDescription surfaceDescription)
        {
            foreach (global::UnityEngine.ParticleSystem value in _frictionSfxParticles.Values)
            {
                global::UnityEngine.Object.Destroy(value.gameObject);
            }

            _frictionSfxParticles.Clear();
            if (surfaceDescription != null && !string.IsNullOrEmpty(surfaceDescription.MotorcycleFrictionSfx))
            {
                GetOrCreateFrictionSfx(loadManager, surfaceDescription.MotorcycleFrictionSfx);
            }
        }

        // PORTED_RVA: 0x4a5967c
        public void TryToUpdateSuspension(float naturalFrequency, float dampingRatio, bool setSuspensionDistance)
        {
            if (OverrideSuspensionSetups)
            {
                UpdateSuspension(NaturalFrequency, DampingRatio, SetSuspensionDistance);
            }
            else
            {
                UpdateSuspension(naturalFrequency, dampingRatio, setSuspensionDistance);
            }
        }

        // PORTED_RVA: 0x4a59830
        public void UpdateRearWheel(float driveSpeedNormalized)
        {
            if (!WheelCollider.isGrounded)
            {
                return;
            }

            if (global::UnityEngine.Mathf.Approximately(WheelSpring, WheelSpringTarget))
            {
                WheelSpringTarget = global::UnityEngine.Random.value * 0.3f - 0.15f;
            }
            else
            {
                WheelSpring = global::UnityEngine.Mathf.MoveTowards(WheelSpring, WheelSpringTarget, global::UnityEngine.Time.deltaTime * 3f);
            }

            global::UnityEngine.JointSpring suspensionSpring = WheelCollider.suspensionSpring;
            suspensionSpring.targetPosition = global::UnityEngine.Mathf.Clamp01(driveSpeedNormalized) * WheelSpring + 0.5f;
            WheelCollider.suspensionSpring = suspensionSpring;
        }

        // PORTED_RVA: 0x4a5999c
        public void UpdateForkWheel(global::UnityEngine.Vector3 wheelObjectPositionLocal, float steerAngleView, float steerAngleNormalized)
        {
            ForkDamper.localPosition = new global::UnityEngine.Vector3(0f, 0f, (1f - (Transform.localPosition.y - wheelObjectPositionLocal.y) / WheelCollider.suspensionDistance) * -0.1f);
            ForkBone.localRotation = global::UnityEngine.Quaternion.Euler(ForkBone.localEulerAngles.x, 0f, -steerAngleView);
            WheelBone.Rotate(WheelCollider.rpm / 10f, 0f, 0f, global::UnityEngine.Space.Self);
            HandleLeft.localRotation = global::UnityEngine.Quaternion.Euler(global::UnityEngine.Mathf.Clamp01(-steerAngleNormalized) * HandlesRotation, 0f, 0f);
            HandleRight.localRotation = global::UnityEngine.Quaternion.Euler(global::UnityEngine.Mathf.Clamp01(steerAngleNormalized) * HandlesRotation, 0f, 0f);
        }

        // PORTED_RVA: 0x4a59b94
        public void UpdateWheelSfx(global::Assets.Core.Manager.LoadManager loadManager, global::Assets.Core.Models.Transport.SurfaceDescription surfaceDescription)
        {
            int count = 0;
            if (FrictionSfxTransform != null && WheelCollider.GetGroundHit(out global::UnityEngine.WheelHit hit))
            {
                FrictionSfxTransform.position = hit.point;
                count = (int)global::UnityEngine.Mathf.Clamp((global::UnityEngine.Mathf.Abs(hit.forwardSlip) * FrictionSfxForward + global::UnityEngine.Mathf.Abs(hit.sidewaysSlip) * FrictionSfxSideways) * FrictionSfxPower, 0f, FrictionSfxEmitCount);
            }

            if (IsSmokes && WheelCollider.isGrounded && global::UnityEngine.Mathf.Abs(WheelCollider.rpm) > 1f)
            {
                count += (int)global::UnityEngine.Mathf.Clamp(global::UnityEngine.Random.Range(-1f, 2f), 0f, 1f);
            }

            if (count > 0)
            {
                global::UnityEngine.ParticleSystem particles = (surfaceDescription == null || string.IsNullOrEmpty(surfaceDescription.MotorcycleFrictionSfx))
                    ? FrictionSfxParticles
                    : GetOrCreateFrictionSfx(loadManager, surfaceDescription.MotorcycleFrictionSfx);
                particles.Emit(count);
            }
        }

        // PORTED_RVA: 0x4a59504
        private global::UnityEngine.ParticleSystem GetOrCreateFrictionSfx(global::Assets.Core.Manager.LoadManager loadManager, string sfxPrefabId)
        {
            if (_frictionSfxParticles.TryGetValue(sfxPrefabId, out global::UnityEngine.ParticleSystem particleSystem))
            {
                return particleSystem;
            }

            global::UnityEngine.GameObject prefab = loadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Sfx).Get<global::UnityEngine.GameObject>(sfxPrefabId);
            particleSystem = global::UnityEngine.Object.Instantiate(prefab, FrictionSfxParticles.transform.parent).GetComponent<global::UnityEngine.ParticleSystem>();
            _frictionSfxParticles.Add(sfxPrefabId, particleSystem);
            return particleSystem;
        }

        // PORTED_RVA: 0x4a59d98
        public void UpdateWheelPhysics(float inputTorque, float steerAngleLerp, float torque, bool updateFrictionStiffness)
        {
            if (IsSteering)
            {
                WheelCollider.steerAngle = steerAngleLerp;
            }

            if (IsMotor)
            {
                WheelCollider.motorTorque = torque;
            }

            if (OverrideSuspensionSetups ? UpdateFrictionStiffness : updateFrictionStiffness)
            {
                float stiffness = global::UnityEngine.Mathf.Abs(inputTorque) > 0.5f ? 1f : 0.5f;
                global::UnityEngine.WheelFrictionCurve forwardFriction = WheelCollider.forwardFriction;
                forwardFriction.stiffness = stiffness;
                WheelCollider.forwardFriction = forwardFriction;
                global::UnityEngine.WheelFrictionCurve sidewaysFriction = WheelCollider.sidewaysFriction;
                sidewaysFriction.stiffness = stiffness;
                WheelCollider.sidewaysFriction = sidewaysFriction;
            }
        }

        // PORTED_RVA: 0x4a59698
        private void UpdateSuspension(float naturalFrequency, float dampingRatio, bool setSuspensionDistance)
        {
            global::UnityEngine.JointSpring suspensionSpring = WheelCollider.suspensionSpring;
            float num = global::UnityEngine.Mathf.Sqrt(WheelCollider.sprungMass) * naturalFrequency;
            suspensionSpring.spring = num * num;
            suspensionSpring.damper = 2f * dampingRatio * global::UnityEngine.Mathf.Sqrt(suspensionSpring.spring * WheelCollider.sprungMass);
            WheelCollider.suspensionSpring = suspensionSpring;
            if (suspensionSpring.targetPosition > 0f && setSuspensionDistance)
            {
                WheelCollider.suspensionDistance = WheelCollider.sprungMass * global::UnityEngine.Physics.gravity.magnitude / (suspensionSpring.targetPosition * suspensionSpring.spring);
            }
        }

        // PORTED_RVA: 0x4a59ed4
        public BikeWheelContainer()
        {
            HandlesRotation = 60f;
            FrictionSfxPower = 5f;
            FrictionSfxForward = 1f;
            FrictionSfxSideways = 0.5f;
            FrictionSfxEmitCount = 5f;
            NaturalFrequency = 10f;
            DampingRatio = 0.8f;
            SetSuspensionDistance = true;
            UpdateFrictionStiffness = true;
            _frictionSfxParticles = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.ParticleSystem>();
        }
    }
}
