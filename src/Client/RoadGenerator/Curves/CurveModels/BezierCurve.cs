// PORTED_CLASS: RoadGenerator.Curves.CurveModels.BezierCurve
using System.Collections.Generic;
using UnityEngine;

namespace RoadGenerator.Curves.CurveModels
{
    public class BezierCurve : Curve
    {
        // PORTED_RVA: 0x544b99c
        public BezierCurve(List<Vector3> controlPoints, int density) : base(controlPoints, density)
        {
            if (controlPoints.Count >= 3)
            {
                GenerateCurve(controlPoints);
            }
        }

        // PORTED_RVA: 0x544bc98
        protected override void GenerateCurve(List<Vector3> controlPoints)
        {
            for (int i = 0; i < controlPoints.Count - 1; i++)
            {
                Vector3 vector = controlPoints[i];
                Vector3 vector2 = controlPoints[i + 1];
                Vector3 vector3 = (i > 0) ? ((vector2 - controlPoints[i - 1]) * 0.5f) : (vector2 - vector);
                Vector3 vector4 = (i < controlPoints.Count - 2) ? ((controlPoints[i + 2] - vector) * 0.5f) : (vector2 - vector);
                Vector3 p = vector + vector3 / 3f;
                Vector3 p2 = vector2 - vector4 / 3f;
                for (int j = 0; j <= Density; j++)
                {
                    float num = (float)j / (float)Density;
                    Vector3 position = CurveInterpolations.CubicBezier(vector, p, p2, vector2, num);
                    if (_curvePoints.Count == 0 || Mathf.Approximately(num, 1f))
                    {
                        AddCurvePoints(position);
                    }
                }
            }
        }
    }
}
