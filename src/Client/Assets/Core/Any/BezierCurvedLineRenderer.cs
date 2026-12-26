// PORTED_CLASS: Assets.Core.Any.BezierCurvedLineRenderer
using System.Collections.Generic;
using Assets.Core.Sync.Controllers.GlobalMap;
using UnityEngine;

namespace Assets.Core.Any
{
    public class BezierCurvedLineRenderer : BaseCurvedLineRenderer
    {
        // PORTED_RVA: 0x53176d0
        protected override List<Vector3> GeneratePoints(List<Vector3> keyPoints, float step)
        {
            CubicSpline spline = new CubicSpline(keyPoints[0], keyPoints[1], keyPoints[2], keyPoints[3]);
            float roughLength = GetRoughLength(spline);
            List<Vector3> points = new List<Vector3>();
            for (float t = 0f; t < 1f; t += step / roughLength)
            {
                points.Add(spline.GetPoint(t));
            }

            return points;
        }

        // PORTED_RVA: 0x53178ec
        private float GetRoughLength(CubicSpline spline)
        {
            List<Vector3> points = new List<Vector3>(11);
            for (float t = 0f; t < 1f; t += 0.1f)
            {
                points.Add(spline.GetPoint(t));
            }

            float length = 0f;
            for (int i = 0; i < points.Count - 1; i++)
            {
                length += Vector3.Distance(points[i], points[i + 1]);
            }

            return length;
        }

        // PORTED_RVA: 0x5317b18
        public BezierCurvedLineRenderer()
        {
        }
    }
}
