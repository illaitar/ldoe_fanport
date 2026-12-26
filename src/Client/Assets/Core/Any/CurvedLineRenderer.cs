// PORTED_CLASS: Assets.Core.Any.CurvedLineRenderer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any
{
    public class CurvedLineRenderer : BaseCurvedLineRenderer
    {
        // PORTED_RVA: 0x5318414
        protected override List<Vector3> GeneratePoints(List<Vector3> keyPoints, float step)
        {
            int count = keyPoints.Count;
            AnimationCurve curveX = new AnimationCurve();
            AnimationCurve curveY = new AnimationCurve();
            AnimationCurve curveZ = new AnimationCurve();

            Keyframe[] keysX = new Keyframe[count];
            Keyframe[] keysY = new Keyframe[count];
            Keyframe[] keysZ = new Keyframe[count];

            for (int i = 0; i < count; i++)
            {
                keysX[i] = new Keyframe(i, keyPoints[i].x);
                keysY[i] = new Keyframe(i, keyPoints[i].y);
                keysZ[i] = new Keyframe(i, keyPoints[i].z);
            }

            curveX.keys = keysX;
            curveY.keys = keysY;
            curveZ.keys = keysZ;

            for (int i = 0; i < count; i++)
            {
                curveX.SmoothTangents(i, 0f);
                curveY.SmoothTangents(i, 0f);
                curveZ.SmoothTangents(i, 0f);
            }

            List<Vector3> result = new List<Vector3>();
            for (int i = 0; i < count; i++)
            {
                result.Add(keyPoints[i]);
                if (i + 1 < count)
                {
                    int segments = (int)(Vector3.Distance(keyPoints[i], keyPoints[i + 1]) / step);
                    for (int j = 1; j < segments; j++)
                    {
                        float t = (float)j / segments + i;
                        Vector3 point = new Vector3(curveX.Evaluate(t), curveY.Evaluate(t), curveZ.Evaluate(t));
                        result.Add(point);
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x53189a4
        public CurvedLineRenderer()
        {
        }
    }
}
