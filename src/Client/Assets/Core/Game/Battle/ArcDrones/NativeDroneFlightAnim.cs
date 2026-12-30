using UnityEngine;

namespace Assets.Core.Game.Battle.ArcDrones
{
    public enum NativeFlightState
    {
        HoverPatrol = 0,
        AlertOrbit = 1,
        AimLock = 2,
        DeadCrash = 3
    }

    public sealed class NativeDroneFlightAnim : MonoBehaviour
    {
        public Transform HullPivot;
        public Transform[] RotorDiscs;
        public Transform SensorGimbal;

        public float HoverAltitude = 1.75f;
        public float MaxPitchDeg = 24f;
        public float MaxRollDeg = 28f;
        public float TiltResponsiveness = 9.0f;
        public float RotorSpinDegPerSec = 2900f;

        private Vector3 _lastRootPos;
        private Vector3 _smoothedVel;
        private Vector3 _hitTiltOffset;
        private Vector3 _hitTiltVel;
        private float _turbulenceTimer;
        private float _rotorSpeedScale = 1f;
        private float _phase;
        private float _seedA;
        private float _seedB;
        private float _seedC;
        private float _crashAlt;
        private float _crashVelY;
        private float _crashSpinY;
        private bool _crashInit;

        private NativeFlightState _state = NativeFlightState.HoverPatrol;
        private Vector3 _lookWorldTarget;
        private bool _hasLookTarget;

        public float LastJitterMagnitude { get; private set; }
        public float CurrentVisualAltitude { get; private set; }

        private void Awake()
        {
            _lastRootPos = transform.position;
            _seedA = Random.Range(1.5f, 37.0f);
            _seedB = Random.Range(41.0f, 89.0f);
            _seedC = Random.Range(93.0f, 147.0f);
            _phase = Random.Range(0f, 6.283f);
            _crashAlt = HoverAltitude;
            CurrentVisualAltitude = HoverAltitude;
        }

        public void SetState(NativeFlightState state, Vector3 lookTarget, bool hasTarget)
        {
            _state = state;
            _lookWorldTarget = lookTarget;
            _hasLookTarget = hasTarget;
        }

        public void ApplyHitKick(Vector3 hitDirectionWorld, float strength = 1f)
        {
            Vector3 localDir = transform.InverseTransformDirection(hitDirectionWorld.sqrMagnitude > 1e-4f ? hitDirectionWorld.normalized : -transform.forward);
            _hitTiltVel += new Vector3(-localDir.z * 260f * strength, 0f, localDir.x * 260f * strength);
            _turbulenceTimer = Mathf.Max(_turbulenceTimer, 0.85f * strength);
        }

        public void ApplyFireRecoil()
        {
            _hitTiltVel += new Vector3(-135f, 0f, Random.Range(-45f, 45f));
            _turbulenceTimer = Mathf.Max(_turbulenceTimer, 0.25f);
        }

        private void LateUpdate()
        {
            float dt = Mathf.Clamp(Time.deltaTime, 0.001f, 0.05f);
            _phase += dt;
            if (_turbulenceTimer > 0f) _turbulenceTimer = Mathf.Max(0f, _turbulenceTimer - dt);

            Vector3 rawVel = (transform.position - _lastRootPos) / dt;
            _lastRootPos = transform.position;
            _smoothedVel = Vector3.Lerp(_smoothedVel, rawVel, dt * 8.5f);

            // Spring-damper for hit/recoil flinch
            Vector3 springAcc = -115f * _hitTiltOffset - 13.5f * _hitTiltVel;
            _hitTiltVel += springAcc * dt;
            _hitTiltOffset += _hitTiltVel * dt;

            if (_state == NativeFlightState.DeadCrash)
            {
                TickCrash(dt);
                return;
            }

            float t = Time.time;
            float speed = new Vector2(_smoothedVel.x, _smoothedVel.z).magnitude;
            float turb = 1.0f + _turbulenceTimer * 2.4f + Mathf.Clamp01(speed * 0.12f) * 0.45f;
            float aimSteady = _state == NativeFlightState.AimLock ? 0.52f : 1.0f;

            // Multi-layered Perlin + incommensurate harmonic flight jitter (positional + micro-PID attitude corrections)
            float nX = (Mathf.PerlinNoise(_seedA, t * 2.9f) - 0.5f) * 2f;
            float nY = (Mathf.PerlinNoise(_seedB, t * 3.7f) - 0.5f) * 2f;
            float nZ = (Mathf.PerlinNoise(_seedC, t * 2.6f) - 0.5f) * 2f;

            float highY = Mathf.Sin(_phase * 14.3f) * 0.016f + Mathf.Cos(_phase * 23.7f) * 0.009f;
            float slowBob = Mathf.Sin(_phase * 2.7f) * 0.055f + Mathf.Sin(_phase * 5.3f) * 0.022f;

            float jx = (nX * 0.048f + Mathf.Sin(_phase * 11.1f) * 0.012f) * turb * aimSteady;
            float jy = (slowBob + nY * 0.036f + highY * turb) * aimSteady;
            float jz = (nZ * 0.048f + Mathf.Cos(_phase * 12.7f) * 0.012f) * turb * aimSteady;

            float jPitch = ((Mathf.PerlinNoise(_seedB + 11f, t * 6.4f) - 0.5f) * 7.2f + Mathf.Sin(_phase * 17.5f) * 1.4f) * turb * aimSteady;
            float jRoll  = ((Mathf.PerlinNoise(_seedC + 19f, t * 6.9f) - 0.5f) * 8.4f + Mathf.Cos(_phase * 19.2f) * 1.6f) * turb * aimSteady;
            float jYaw   = ((Mathf.PerlinNoise(_seedA + 27f, t * 4.5f) - 0.5f) * 4.5f) * turb * aimSteady;

            Vector3 localVel = transform.InverseTransformDirection(_smoothedVel);
            float velPitch = Mathf.Clamp(localVel.z * 4.6f, -MaxPitchDeg, MaxPitchDeg);
            float velRoll  = Mathf.Clamp(-localVel.x * 5.6f, -MaxRollDeg, MaxRollDeg);

            float targetAlt = HoverAltitude + jy;
            CurrentVisualAltitude = targetAlt;
            LastJitterMagnitude = new Vector3(jx, jy, jz).magnitude + (Mathf.Abs(jPitch) + Mathf.Abs(jRoll)) * 0.01f;

            if (HullPivot != null)
            {
                HullPivot.localPosition = new Vector3(jx, targetAlt, jz);
                float aimPitchBias = _state == NativeFlightState.AimLock ? 8.5f : 0f;
                Quaternion desired = Quaternion.Euler(
                    velPitch + aimPitchBias + jPitch + _hitTiltOffset.x,
                    jYaw,
                    velRoll + jRoll + _hitTiltOffset.z);
                HullPivot.localRotation = Quaternion.Slerp(HullPivot.localRotation, desired, dt * TiltResponsiveness);
            }

            _rotorSpeedScale = Mathf.Lerp(_rotorSpeedScale, 1f + Mathf.Clamp01(_turbulenceTimer) * 0.25f, dt * 6f);
            SpinRotors(dt);

            if (SensorGimbal != null && _hasLookTarget)
            {
                Vector3 toTarget = _lookWorldTarget - SensorGimbal.position;
                if (toTarget.sqrMagnitude > 0.01f)
                {
                    Quaternion worldLook = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
                    SensorGimbal.rotation = Quaternion.Slerp(SensorGimbal.rotation, worldLook, dt * 11f);
                }
            }
        }

        private void TickCrash(float dt)
        {
            if (!_crashInit)
            {
                _crashInit = true;
                _crashAlt = HullPivot != null ? HullPivot.localPosition.y : HoverAltitude;
                _crashVelY = 0.6f;
                _crashSpinY = Random.value > 0.5f ? 320f : -320f;
            }

            _rotorSpeedScale = Mathf.Lerp(_rotorSpeedScale, 0f, dt * 3.8f);
            SpinRotors(dt);

            if (_crashAlt > 0.16f || Mathf.Abs(_crashVelY) > 0.08f)
            {
                _crashVelY -= 14.5f * dt;
                _crashAlt += _crashVelY * dt;
                if (_crashAlt <= 0.16f)
                {
                    _crashAlt = 0.16f;
                    _crashVelY = -_crashVelY * 0.26f;
                    _crashSpinY *= 0.35f;
                }
            }
            else
            {
                _crashSpinY = Mathf.Lerp(_crashSpinY, 0f, dt * 8f);
            }

            CurrentVisualAltitude = _crashAlt;
            if (HullPivot != null)
            {
                HullPivot.localPosition = new Vector3(0f, _crashAlt, 0f);
                Vector3 e = HullPivot.localEulerAngles;
                float targetPitch = _crashAlt <= 0.20f ? 14f : 28f;
                float targetRoll = _crashAlt <= 0.20f ? -18f : -34f;
                Quaternion tilted = Quaternion.Euler(
                    Mathf.LerpAngle(e.x, targetPitch, dt * 6f),
                    e.y + _crashSpinY * dt,
                    Mathf.LerpAngle(e.z, targetRoll, dt * 6f));
                HullPivot.localRotation = tilted;
            }
        }

        private void SpinRotors(float dt)
        {
            if (RotorDiscs == null) return;
            float step = RotorSpinDegPerSec * _rotorSpeedScale * dt;
            for (int i = 0; i < RotorDiscs.Length; i++)
            {
                if (RotorDiscs[i] != null)
                {
                    float dir = (i % 2 == 0) ? 1f : -1f;
                    RotorDiscs[i].Rotate(0f, dir * step, 0f, Space.Self);
                }
            }
        }
    }
}
