// PORTED_CLASS: RoadGenerator.Curves.CurveModels.KochanekBartelsCurve
using System.Collections.Generic;
using UnityEngine;

namespace RoadGenerator.Curves.CurveModels
{
    public class KochanekBartelsCurve : Curve
    {
        public float Tension;
        public float Continuity;
        public float Bias;

        // PORTED_RVA: 0x544642c
        public KochanekBartelsCurve(List<Vector3> points, int density, float tension, float continuity, float bias) : base(points, density)
        {
            Tension = tension;
            Continuity = continuity;
            Bias = bias;
            GenerateCurve(points);
        }

        // PORTED_RVA: 0x544c7c4
        protected sealed override void GenerateCurve(List<Vector3> controlPoints)
        {
            if (controlPoints.Count < 2)
            {
                return;
            }
            AddCurvePoints(controlPoints[0]);
            for (int i = 0; i < controlPoints.Count - 1; i++)
            {
                Vector3 p = controlPoints[(i != 0) ? (i - 1) : 0];
                Vector3 vector = controlPoints[i];
                Vector3 vector2 = controlPoints[i + 1];
                Vector3 p2 = controlPoints[(i + 2 < controlPoints.Count) ? (i + 2) : (i + 1)];
                Vector3[] array = GenerateSegment(p, vector, vector2, p2);
                if (i == 0 || i == controlPoints.Count - 2)
                {
                    Vector3[] array2 = GenerateLinearSegment(vector, vector2);
                    for (int j = 0; j < array.Length; j++)
                    {
                        float num = Mathf.Clamp01((float)j / ((float)array.Length / 2f));
                        float t = (i == 0) ? (1f - num) : num;
                        array[j] = Vector3.LerpUnclamped(array[j], array2[j], t);
                    }
                }
                for (int k = 0; k < array.Length; k++)
                {
                    AddCurvePoints(array[k]);
                }
            }
        }

        // PORTED_RVA: 0x544ca6c
        private Vector3[] GenerateSegment(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
        {
            Vector3[] array = new Vector3[Density];
            if (Density > 0)
            {
                Vector3 tangent = GetTangent(p1, p2, p3, false);
                Vector3 tangent2 = GetTangent(p0, p1, p2, true);
                for (int i = 0; i < Density; i++)
                {
                    float t = (float)i / (float)Density;
                    array[i] = CurveInterpolations.Hermite(p1, p2, tangent2, tangent, t);
                }
            }
            return array;
        }

        // PORTED_RVA: 0x544cc04
        private Vector3 GetTangent(Vector3 prev, Vector3 curr, Vector3 next, bool outgoing)
        {
            float num = 0.5f * (1f - Tension);
            float num2 = outgoing ? (1f + Continuity) : (1f - Continuity);
            float num3 = outgoing ? (1f - Continuity) : (1f + Continuity);
            float num4 = outgoing ? (1f + Bias) : (1f - Bias);
            float num5 = outgoing ? (1f - Bias) : (1f + Bias);
            return num * num4 * num2 * (curr - prev) + num * num5 * num3 * (next - curr);
        }

        // PORTED_RVA: 0x544cca4
        public override List<Vector3> StripPoints()
        {
            if (_curvePoints.Count < 2)
            {
                return _curvePoints;
            }
            List<Vector3> list = new List<Vector3>(_curvePoints);
            float num = 0f;
            for (int i = list.Count - 2; i >= 1; i--)
            {
                Vector3 normalized = (list[i] - list[i - 1]).normalized;
                Vector3 normalized2 = (list[i + 1] - list[i]).normalized;
                float num2 = num + Vector3.Distance(list[i - 1], list[i]);
                if (num2 < 3f && Vector3.Dot(normalized, normalized2) >= 0.9998f)
                {
                    list.RemoveAt(i);
                    _distances.RemoveAt(i);
                    num = num2;
                }
                else
                {
                    num = 0f;
                }
            }
            Vector3 normalized3 = (list[list.Count - 1] - list[list.Count - 2]).normalized;
            float num3 = Vector3.Distance(list[list.Count - 1], list[list.Count - 2]);
            list.Add(list[list.Count - 1] + normalized3 * num3);
            float item = (_distances.Count > 0) ? (_distances[_distances.Count - 1] + num3) : num3;
            _distances.Add(item);
            return list;
        }
    }
}
