// PORTED_CLASS: Client.Game.Battle.Transport.DynamicParams.MotorcycleDynamicParameters
using System.Collections.Generic;
using UnityEngine;

namespace Client.Game.Battle.Transport.DynamicParams
{
    public sealed class MotorcycleDynamicParameters : TransportDynamicParametersBase
    {
        // PORTED_RVA: 0x5251f34
        // PORTED_RVA: 0x5251f3c
        public float SteerAngle { get; private set; }

        // PORTED_RVA: 0x5251f44
        // PORTED_RVA: 0x5251f4c
        public float Torque { get; private set; }

        // PORTED_RVA: 0x5251f54
        // PORTED_RVA: 0x5251f5c
        public float BreakTorque { get; private set; }

        // PORTED_RVA: 0x5251f64
        public override bool IsAccelerating()
        {
            return Torque > 0.1f && BreakTorque < 1f;
        }

        // PORTED_RVA: 0x5251f94
        public override bool IsReverseEngine()
        {
            return false;
        }

        // PORTED_RVA: 0x5251f9c
        public override bool IsMove()
        {
            return Mathf.Abs(Torque) > 0.01f && Mathf.Abs(BreakTorque) < 1f;
        }

        // PORTED_RVA: 0x5251fd4
        public override float GetMaxAbsTorque()
        {
            return Mathf.Abs(Torque);
        }

        // PORTED_RVA: 0x5251fe0
        public override Vector3 GetClosestPoint(Vector3 point)
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x5252024
        public override List<Collider> GetColliders()
        {
            return null;
        }

        // PORTED_RVA: 0x525202c
        public void SetParameters(float steerAngle, float torque, float breakTorque)
        {
            SteerAngle = steerAngle;
            Torque = torque;
            BreakTorque = breakTorque;
            CallOnParametersChanged();
        }

        // PORTED_RVA: 0x5252054
        public MotorcycleDynamicParameters()
        {
        }
    }
}
