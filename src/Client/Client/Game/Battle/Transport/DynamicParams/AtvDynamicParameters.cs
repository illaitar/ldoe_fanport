// PORTED_CLASS: Client.Game.Battle.Transport.DynamicParams.AtvDynamicParameters
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using UnityEngine;

namespace Client.Game.Battle.Transport.DynamicParams
{
    public sealed class AtvDynamicParameters : TransportDynamicParametersBase
    {
        private List<Collider> _colliders;
        private Ray _ray;
        private RaycastHit _raycastHit;

        // PORTED_RVA: 0x5251ad0
        // PORTED_RVA: 0x5251ad8
        public float LeftTorque { get; private set; }

        // PORTED_RVA: 0x5251ae0
        // PORTED_RVA: 0x5251ae8
        public float RightTorque { get; private set; }

        // PORTED_RVA: 0x5251af0
        // PORTED_RVA: 0x5251af8
        public float LeftBreakTorque { get; private set; }

        // PORTED_RVA: 0x5251b00
        // PORTED_RVA: 0x5251b08
        public float RightBreakTorque { get; private set; }

        // PORTED_RVA: 0x5251b10
        // PORTED_RVA: 0x5251b18
        public float HelpRotation { get; private set; }

        // PORTED_RVA: 0x5251b20
        // PORTED_RVA: 0x5251b28
        public bool IsPivot { get; private set; }

        // PORTED_RVA: 0x5251b30
        // PORTED_RVA: 0x5251b38
        public float InputTorque { get; private set; }

        // PORTED_RVA: 0x5251b40
        // PORTED_RVA: 0x5251b48
        public float InputSteer { get; private set; }

        // PORTED_RVA: 0x5251b50
        // PORTED_RVA: 0x5251b58
        public IHarpoonTargetController HarpoonCurrentTarget { get; set; }

        // PORTED_RVA: 0x5251b60
        // PORTED_RVA: 0x5251b68
        public bool TurretEnabled { get; set; }

        // PORTED_RVA: 0x5251b70
        // PORTED_RVA: 0x5251b78
        public float LeftTrackTextureOffset { get; set; }

        // PORTED_RVA: 0x5251b80
        // PORTED_RVA: 0x5251b88
        public float RightTrackTextureOffset { get; set; }

        // PORTED_RVA: 0x5251b90
        public void SetParameters(float leftTorque, float rightTorque, float leftBreakTorque, float rightBreakTorque, float helpRotation, bool isPivot = false)
        {
            LeftTorque = leftTorque;
            RightTorque = rightTorque;
            LeftBreakTorque = leftBreakTorque;
            RightBreakTorque = rightBreakTorque;
            HelpRotation = helpRotation;
            IsPivot = isPivot;
            CallOnParametersChanged();
        }

        // PORTED_RVA: 0x5251be4
        public void SetColliders(List<Collider> colliders)
        {
            _colliders = colliders;
        }

        // PORTED_RVA: 0x5251bec
        public void SetControls(float inputTorque, float inputSteer)
        {
            InputTorque = inputTorque;
            InputSteer = inputSteer;
        }

        // PORTED_RVA: 0x5251bf4
        public override bool IsAccelerating()
        {
            return LeftTorque > 0.1f && RightTorque > 0.1f && LeftBreakTorque < 1f && RightBreakTorque < 1f;
        }

        // PORTED_RVA: 0x5251c48
        public override bool IsReverseEngine()
        {
            return InputTorque < -0.1f || IsPivot;
        }

        // PORTED_RVA: 0x5251c74
        public override bool IsMove()
        {
            return Mathf.Abs(InputTorque) > 0.01f;
        }

        // PORTED_RVA: 0x5251c90
        public override float GetMaxAbsTorque()
        {
            return Mathf.Max(Mathf.Abs(LeftTorque), Mathf.Abs(RightTorque));
        }

        // PORTED_RVA: 0x5251ca8
        public override Vector3 GetClosestPoint(Vector3 point)
        {
            Vector3 result = Vector3.zero;
            if (_colliders == null)
            {
                return result;
            }
            float minSqrDist = float.MaxValue;
            foreach (Collider collider in _colliders)
            {
                if (collider == null)
                {
                    continue;
                }
                Vector3 closest = collider.ClosestPoint(point);
                float sqrDist = (closest - point).sqrMagnitude;
                if (sqrDist < minSqrDist)
                {
                    minSqrDist = sqrDist;
                    result = closest;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5251f1c
        public override List<Collider> GetColliders()
        {
            return _colliders;
        }

        // PORTED_RVA: 0x5251f24
        public AtvDynamicParameters()
        {
        }
    }
}
