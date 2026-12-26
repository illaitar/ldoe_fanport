// PORTED_CLASS: RoadGenerator.Curves.CurveModels.LinearCurve
using System.Collections.Generic;
using UnityEngine;

namespace RoadGenerator.Curves.CurveModels
{
    public class LinearCurve : Curve
    {
        // PORTED_RVA: 0x544ba28
        public LinearCurve(List<Vector3> points, int density) : base(points, density)
        {
            GenerateCurve(points);
        }

        // PORTED_RVA: 0x544d320
        protected sealed override void GenerateCurve(List<Vector3> controlPoints)
        {
            for (int i = 0; i < controlPoints.Count - 1; i++)
            {
                GenerateLinearPoints(controlPoints[i], controlPoints[i + 1]);
            }
        }
    }
}
