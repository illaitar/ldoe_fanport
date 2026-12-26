// PORTED_CLASS: Assets.Core.Any.XWeaponTrail.SplineControlPoint
using UnityEngine;

namespace Assets.Core.Any.XWeaponTrail
{
    public class SplineControlPoint
    {
        public Vector3 Position;
        public Vector3 Normal;
        public int ControlPointIndex = -1;
        public int SegmentIndex = -1;
        public float Dist;
        protected Spline MSpline;

        // PORTED_RVA: 0x532fb40
        public SplineControlPoint NextControlPoint => MSpline.NextControlPoint(this);

        // PORTED_RVA: 0x532fb58
        public SplineControlPoint PreviousControlPoint => MSpline.PreviousControlPoint(this);

        // PORTED_RVA: 0x532fb70
        public Vector3 NextPosition => MSpline.NextPosition(this);

        // PORTED_RVA: 0x532fb88
        public Vector3 PreviousPosition => MSpline.PreviousPosition(this);

        // PORTED_RVA: 0x532fba0
        public Vector3 NextNormal => MSpline.NextNormal(this);

        // PORTED_RVA: 0x532fbb8
        public Vector3 PreviousNormal => MSpline.PreviousNormal(this);

        // PORTED_RVA: 0x532fa74
        public bool IsValid => NextControlPoint != null;

        // PORTED_RVA: 0x532fbd0
        private Vector3 GetNext2Position()
        {
            SplineControlPoint next = NextControlPoint;
            if (next != null)
            {
                return next.NextPosition;
            }
            return NextPosition;
        }

        // PORTED_RVA: 0x532fbec
        private Vector3 GetNext2Normal()
        {
            SplineControlPoint next = NextControlPoint;
            if (next != null)
            {
                return next.NextNormal;
            }
            return Normal;
        }

        // PORTED_RVA: 0x532f320
        public Vector3 Interpolate(float localF)
        {
            localF = Mathf.Clamp01(localF);
            return Spline.CatmulRom(PreviousPosition, Position, NextPosition, GetNext2Position(), localF);
        }

        // PORTED_RVA: 0x532f3f0
        public Vector3 InterpolateNormal(float localF)
        {
            localF = Mathf.Clamp01(localF);
            return Spline.CatmulRom(PreviousNormal, Normal, NextNormal, GetNext2Normal(), localF);
        }

        // PORTED_RVA: 0x532f5fc
        public void Init(Spline owner)
        {
            MSpline = owner;
            SegmentIndex = -1;
        }

        // PORTED_RVA: 0x532f5ec
        public SplineControlPoint()
        {
        }
    }
}
