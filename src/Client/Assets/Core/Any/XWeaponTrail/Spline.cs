// PORTED_CLASS: Assets.Core.Any.XWeaponTrail.Spline
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any.XWeaponTrail
{
    public class Spline
    {
        private readonly List<SplineControlPoint> _mControlPoints = new List<SplineControlPoint>();
        private readonly List<SplineControlPoint> _mSegments = new List<SplineControlPoint>();
        public int Granularity = 20;

        // PORTED_RVA: 0x532ee00
        public SplineControlPoint this[int index]
        {
            get
            {
                if (index > -1 && index < _mSegments.Count)
                {
                    return _mSegments[index];
                }
                return null;
            }
        }

        // PORTED_RVA: 0x532ee84
        public List<SplineControlPoint> Segments => _mSegments;

        // PORTED_RVA: 0x532ee8c
        public List<SplineControlPoint> ControlPoints => _mControlPoints;

        // PORTED_RVA: 0x532ee94
        public SplineControlPoint NextControlPoint(SplineControlPoint controlpoint)
        {
            if (_mControlPoints.Count == 0)
            {
                return null;
            }
            int i = controlpoint.ControlPointIndex + 1;
            if (i >= _mControlPoints.Count)
            {
                return null;
            }
            return _mControlPoints[i];
        }

        // PORTED_RVA: 0x532ef20
        public SplineControlPoint PreviousControlPoint(SplineControlPoint controlpoint)
        {
            if (_mControlPoints.Count == 0)
            {
                return null;
            }
            int i = controlpoint.ControlPointIndex - 1;
            if (i < 0)
            {
                return null;
            }
            return _mControlPoints[i];
        }

        // PORTED_RVA: 0x532efa8
        public Vector3 NextPosition(SplineControlPoint controlpoint)
        {
            SplineControlPoint next = NextControlPoint(controlpoint);
            if (next != null)
            {
                return next.Position;
            }
            return controlpoint.Position;
        }

        // PORTED_RVA: 0x532efd4
        public Vector3 PreviousPosition(SplineControlPoint controlpoint)
        {
            SplineControlPoint prev = PreviousControlPoint(controlpoint);
            if (prev != null)
            {
                return prev.Position;
            }
            return controlpoint.Position;
        }

        // PORTED_RVA: 0x532f000
        public Vector3 PreviousNormal(SplineControlPoint controlpoint)
        {
            SplineControlPoint prev = PreviousControlPoint(controlpoint);
            if (prev != null)
            {
                return prev.Normal;
            }
            return controlpoint.Normal;
        }

        // PORTED_RVA: 0x532f02c
        public Vector3 NextNormal(SplineControlPoint controlpoint)
        {
            SplineControlPoint next = NextControlPoint(controlpoint);
            if (next != null)
            {
                return next.Normal;
            }
            return controlpoint.Normal;
        }

        // PORTED_RVA: 0x532f058
        public SplineControlPoint LenToSegment(float t, out float localF)
        {
            SplineControlPoint seg = null;
            t = Mathf.Clamp01(t);
            float len = t * _mSegments[_mSegments.Count - 1].Dist;
            int index = 0;
            for (index = 0; index < _mSegments.Count; index++)
            {
                if (_mSegments[index].Dist >= len)
                {
                    seg = _mSegments[index];
                    break;
                }
            }
            if (index == 0)
            {
                localF = 0f;
                return seg;
            }
            SplineControlPoint prevSeg = _mSegments[seg.SegmentIndex - 1];
            localF = (len - prevSeg.Dist) / (seg.Dist - prevSeg.Dist);
            return prevSeg;
        }

        // PORTED_RVA: 0x532f1b4
        public static Vector3 CatmulRom(Vector3 t0, Vector3 p0, Vector3 p1, Vector3 t1, float f)
        {
            double d = f;
            double ax = -0.5 * t0.x + 1.5 * p0.x - 1.5 * p1.x + 0.5 * t1.x;
            double ay = -0.5 * t0.y + 1.5 * p0.y - 1.5 * p1.y + 0.5 * t1.y;
            double az = -0.5 * t0.z + 1.5 * p0.z - 1.5 * p1.z + 0.5 * t1.z;
            double bx = t0.x - 2.5 * p0.x + 2.0 * p1.x - 0.5 * t1.x;
            double by = t0.y - 2.5 * p0.y + 2.0 * p1.y - 0.5 * t1.y;
            double bz = t0.z - 2.5 * p0.z + 2.0 * p1.z - 0.5 * t1.z;
            double cx = -0.5 * t0.x + 0.5 * p1.x;
            double cy = -0.5 * t0.y + 0.5 * p1.y;
            double cz = -0.5 * t0.z + 0.5 * p1.z;
            return new Vector3(
                (float)(((ax * d + bx) * d + cx) * d + p0.x),
                (float)(((ay * d + by) * d + cy) * d + p0.y),
                (float)(((az * d + bz) * d + cz) * d + p0.z));
        }

        // PORTED_RVA: 0x532f2fc
        public Vector3 InterpolateByLen(float tl)
        {
            SplineControlPoint seg = LenToSegment(tl, out float localF);
            return seg.Interpolate(localF);
        }

        // PORTED_RVA: 0x532f3cc
        public Vector3 InterpolateNormalByLen(float tl)
        {
            SplineControlPoint seg = LenToSegment(tl, out float localF);
            return seg.InterpolateNormal(localF);
        }

        // PORTED_RVA: 0x532f49c
        public SplineControlPoint AddControlPoint(Vector3 pos, Vector3 up)
        {
            SplineControlPoint cp = new SplineControlPoint();
            cp.Init(this);
            cp.Position = pos;
            cp.Normal = up;
            _mControlPoints.Add(cp);
            cp.ControlPointIndex = _mControlPoints.Count - 1;
            return cp;
        }

        // PORTED_RVA: 0x532f620
        public void Clear()
        {
            _mControlPoints.Clear();
        }

        // PORTED_RVA: 0x532f690
        private void RefreshDistance()
        {
            if (_mSegments.Count < 1)
            {
                return;
            }
            _mSegments[0].Dist = 0f;
            for (int i = 1; i < _mSegments.Count; i++)
            {
                float dist = (_mSegments[i].Position - _mSegments[i - 1].Position).magnitude;
                _mSegments[i].Dist = _mSegments[i - 1].Dist + dist;
            }
        }

        // PORTED_RVA: 0x532f83c
        public void RefreshSpline()
        {
            _mSegments.Clear();
            foreach (SplineControlPoint cp in _mControlPoints)
            {
                if (cp.IsValid)
                {
                    _mSegments.Add(cp);
                    cp.SegmentIndex = _mSegments.Count - 1;
                }
            }
            RefreshDistance();
        }

        // PORTED_RVA: 0x532fa8c
        public Spline()
        {
        }
    }
}
