using UnityEngine;

namespace Assets.Core.Game.Battle.ArcDrones
{
    public enum NativeCrabAnimState
    {
        Normal = 0,
        Combat = 1,
        Dead = 2
    }

    public sealed class NativeCrabProceduralRig : MonoBehaviour
    {
        public sealed class LegSlot
        {
            public Transform HipSocket;
            public Transform Coxa;
            public Transform Femur;
            public Transform Tibia;
            public Vector3 RestOffsetLocal;
            public int GaitGroup;

            public Vector3 CurrentFootWorld;
            public Vector3 StepStartWorld;
            public Vector3 StepTargetWorld;
            public float StepProgress = 1f;
            public bool IsStepping;
            public bool Initialized;
        }

        public Transform ChassisPivot;
        public LegSlot[] Legs = new LegSlot[0];

        public float FemurLength = 0.62f;
        public float TibiaLength = 0.78f;
        public float StepTriggerDistance = 0.42f;
        public float StepHeight = 0.24f;
        public float StepDuration = 0.16f;
        public float VelocityLeadScale = 0.14f;
        public float MaxVelocityLead = 0.36f;
        public float NominalRideHeight = 0.66f;

        private Vector3 _lastRootPos;
        private Vector3 _smoothedVel;
        private float _springY;
        private float _springVelY;
        private Vector3 _recoilOffset;
        private Vector3 _recoilVel;
        private NativeCrabAnimState _state = NativeCrabAnimState.Normal;
        private float _phase;

        public int TotalStepsTaken { get; private set; }

        private void Awake()
        {
            _lastRootPos = transform.position;
            _springY = NominalRideHeight;
            _phase = Random.Range(0f, 6.283f);
        }

        public void InitializeFeet()
        {
            for (int i = 0; i < Legs.Length; i++)
            {
                LegSlot leg = Legs[i];
                if (leg == null) continue;
                Vector3 restWorld = transform.TransformPoint(leg.RestOffsetLocal);
                leg.CurrentFootWorld = SampleGround(restWorld);
                leg.StepStartWorld = leg.CurrentFootWorld;
                leg.StepTargetWorld = leg.CurrentFootWorld;
                leg.StepProgress = 1f;
                leg.IsStepping = false;
                leg.Initialized = true;
            }
            _lastRootPos = transform.position;
            _springY = NominalRideHeight;
            _springVelY = 0f;
        }

        public void SetState(NativeCrabAnimState state)
        {
            _state = state;
        }

        public void ApplyRecoil(Vector3 worldImpulse)
        {
            _recoilVel += worldImpulse;
            _springVelY -= 1.6f;
        }

        private void LateUpdate()
        {
            float dt = Mathf.Clamp(Time.deltaTime, 0.001f, 0.05f);
            _phase += dt;

            if (Legs.Length > 0 && !Legs[0].Initialized)
                InitializeFeet();

            Vector3 rawVel = (transform.position - _lastRootPos) / dt;
            _lastRootPos = transform.position;
            _smoothedVel = Vector3.Lerp(_smoothedVel, rawVel, dt * 10f);

            // 1. Alternating diagonal stepping gait
            if (_state != NativeCrabAnimState.Dead)
            {
                for (int i = 0; i < Legs.Length; i++)
                {
                    LegSlot leg = Legs[i];
                    if (leg == null || !leg.Initialized) continue;

                    if (leg.IsStepping)
                    {
                        leg.StepProgress += dt / Mathf.Max(0.05f, StepDuration);
                        float t = Mathf.Clamp01(leg.StepProgress);
                        Vector3 ideal = ComputeIdealFoot(leg, _smoothedVel);
                        leg.StepTargetWorld = Vector3.Lerp(leg.StepTargetWorld, ideal, dt * 12f);

                        Vector3 pos = Vector3.Lerp(leg.StepStartWorld, leg.StepTargetWorld, t);
                        pos.y += Mathf.Sin(t * Mathf.PI) * StepHeight;
                        leg.CurrentFootWorld = pos;

                        if (t >= 1f)
                        {
                            leg.IsStepping = false;
                            leg.CurrentFootWorld = leg.StepTargetWorld;
                            TotalStepsTaken++;
                            _springVelY -= 0.45f;
                        }
                    }
                    else
                    {
                        int otherGroup = 1 - leg.GaitGroup;
                        if (!IsGroupStepping(otherGroup))
                        {
                            Vector3 ideal = ComputeIdealFoot(leg, _smoothedVel);
                            float err = FlatDist(leg.CurrentFootWorld, ideal);
                            if (err > StepTriggerDistance)
                            {
                                leg.IsStepping = true;
                                leg.StepProgress = 0f;
                                leg.StepStartWorld = leg.CurrentFootWorld;
                                leg.StepTargetWorld = ideal;
                            }
                        }
                    }
                }
            }

            // 2. Spring-damper chassis suspension + micro mechanical jitter + terrain tilt
            float avgFootY = transform.position.y;
            if (Legs.Length > 0)
            {
                float sumY = 0f;
                int cnt = 0;
                for (int i = 0; i < Legs.Length; i++)
                {
                    if (Legs[i] != null && Legs[i].Initialized)
                    {
                        sumY += Legs[i].CurrentFootWorld.y;
                        cnt++;
                    }
                }
                if (cnt > 0) avgFootY = sumY / cnt;
            }

            float desiredRide = NominalRideHeight;
            float targetPitch = 0f;
            if (_state == NativeCrabAnimState.Combat)
            {
                desiredRide = NominalRideHeight * 0.88f + Mathf.Sin(_phase * 7.5f) * 0.015f;
                targetPitch = 4.5f;
            }
            else if (_state == NativeCrabAnimState.Dead)
            {
                desiredRide = 0.14f;
                targetPitch = 11f;
            }
            else
            {
                desiredRide = NominalRideHeight + Mathf.Sin(_phase * 3.1f) * 0.018f;
            }

            float targetLocalY = (avgFootY - transform.position.y) + desiredRide;
            float springAcc = 135f * (targetLocalY - _springY) - 16f * _springVelY;
            _springVelY += springAcc * dt;
            _springY = Mathf.Clamp(_springY + _springVelY * dt, 0.10f, NominalRideHeight + 0.35f);

            Vector3 recAcc = -95f * _recoilOffset - 16f * _recoilVel;
            _recoilVel += recAcc * dt;
            _recoilOffset += _recoilVel * dt;

            if (ChassisPivot != null)
            {
                Vector3 localRec = transform.InverseTransformVector(_recoilOffset);
                ChassisPivot.localPosition = new Vector3(localRec.x, _springY, localRec.z);

                float pitchDeg = targetPitch;
                float rollDeg = 0f;
                if (Legs.Length >= 4 && Legs[0].Initialized && Legs[1].Initialized && Legs[2].Initialized && Legs[3].Initialized)
                {
                    float frontY = 0.5f * (Legs[0].CurrentFootWorld.y + Legs[1].CurrentFootWorld.y);
                    float backY = 0.5f * (Legs[2].CurrentFootWorld.y + Legs[3].CurrentFootWorld.y);
                    float leftY = 0.5f * (Legs[0].CurrentFootWorld.y + Legs[2].CurrentFootWorld.y);
                    float rightY = 0.5f * (Legs[1].CurrentFootWorld.y + Legs[3].CurrentFootWorld.y);
                    pitchDeg += Mathf.Clamp((backY - frontY) * 26f, -14f, 14f);
                    rollDeg += Mathf.Clamp((leftY - rightY) * 26f, -14f, 14f);
                }

                ChassisPivot.localRotation = Quaternion.Slerp(
                    ChassisPivot.localRotation,
                    Quaternion.Euler(pitchDeg, 0f, rollDeg),
                    dt * 12f);
            }

            // 3. Exact 3-DOF analytical IK for all 4 legs
            Transform solveSpace = ChassisPivot != null ? ChassisPivot : transform;
            for (int i = 0; i < Legs.Length; i++)
            {
                LegSlot leg = Legs[i];
                if (leg == null || !leg.Initialized || leg.HipSocket == null) continue;
                Vector3 hipLocal = solveSpace.InverseTransformPoint(leg.HipSocket.position);
                Vector3 footLocal = solveSpace.InverseTransformPoint(leg.CurrentFootWorld);
                NativeCrabLegIK.Solution sol = NativeCrabLegIK.Solve3DOF(hipLocal, footLocal, FemurLength, TibiaLength);
                NativeCrabLegIK.Apply(leg.Coxa, leg.Femur, leg.Tibia, sol);
            }
        }

        private bool IsGroupStepping(int group)
        {
            for (int i = 0; i < Legs.Length; i++)
                if (Legs[i] != null && Legs[i].GaitGroup == group && Legs[i].IsStepping)
                    return true;
            return false;
        }

        private Vector3 ComputeIdealFoot(LegSlot leg, Vector3 vel)
        {
            Vector3 restWorld = transform.TransformPoint(leg.RestOffsetLocal);
            Vector3 lead = Vector3.ClampMagnitude(vel * VelocityLeadScale, MaxVelocityLead);
            return SampleGround(restWorld + lead);
        }

        private Vector3 SampleGround(Vector3 worldPos)
        {
            Vector3 origin = new Vector3(worldPos.x, transform.position.y + 1.6f, worldPos.z);
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 3.6f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(transform))
                    return hit.point;
            }
            return new Vector3(worldPos.x, transform.position.y, worldPos.z);
        }

        private static float FlatDist(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
