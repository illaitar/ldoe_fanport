// PORTED_CLASS: RoadGenerator.Curves.CurveModels.CatmullRomCurve
using System.Collections.Generic;
using UnityEngine;

namespace RoadGenerator.Curves.CurveModels
{
    public class CatmullRomCurve : Curve
    {
        // PORTED_RVA: 0x544b96c
        public CatmullRomCurve(List<Vector3> points, int density) : base(points, density)
        {
            GenerateCurve(points);
        }

        // PORTED_RVA: 0x544c1d4
        protected sealed override void GenerateCurve(List<Vector3> controlPoints)
        {
            GenerateCubicPoints(controlPoints, 0, 0, 1, 2);
            for (int i = 0; i < controlPoints.Count - 3; i++)
            {
                GenerateCubicPoints(controlPoints, i, i + 1, i + 2, i + 3);
            }
            GenerateCubicPoints(controlPoints, controlPoints.Count - 3, controlPoints.Count - 2, controlPoints.Count - 1, controlPoints.Count - 1);
        }

        // PORTED_RVA: 0x544c290
        private void GenerateCubicPoints(List<Vector3> controlPoints, int i1, int i2, int i3, int i4)
        {
            for (int i = 0; i < Density; i++)
            {
                float t = ((float)i + 1f) / (float)Density;
                Vector3 position = CurveInterpolations.CatmullRom(controlPoints[i1], controlPoints[i2], controlPoints[i3], controlPoints[i4], t);
                AddCurvePoints(position);
            }
        }
    }
}
