// PORTED_CLASS: Assets.LocationGenerator.CurveHandlerUtility
using System.Collections.Generic;
using UnityEngine;

namespace Assets.LocationGenerator
{
    public static class CurveHandlerUtility
    {
        // PORTED_RVA: 0x8c9de28
        public static Vector3[] HandleCurve(Vector3[] pointsArray, float cornerAngleThreshold = 90f, Vector2 cornerStartingAngleThreshold = default, float serpantineAngleThreshold = 120f, float sShapeThreshold = 120f, float baseDistance = 10f)
        {
            if (pointsArray.Length < 4)
            {
                return pointsArray;
            }
            List<Vector3> points = new List<Vector3>(pointsArray);
            points = HandleSShape(points, sShapeThreshold);
            points = HandleAcuteAngles(points, cornerAngleThreshold, false);
            points = HandleAcuteAngles(points, cornerAngleThreshold, true);
            points = HandleStartingAcuteAngles(points, cornerStartingAngleThreshold);
            points = HandleSerpantine(points, serpantineAngleThreshold, false);
            points = HandleSerpantine(points, serpantineAngleThreshold, true);
            HandleKnots(points, baseDistance);
            return points.ToArray();
        }

        // PORTED_RVA: 0x8ca01bc
        public static List<Vector3> HandleSerpantine(List<Vector3> points, float Threshold, bool reverse)
        {
            if (points == null || points.Count < 5)
            {
                return points;
            }
            List<Vector3> result = new List<Vector3>(points.Count);
            if (reverse)
            {
                points.Reverse();
            }
            result.Add(points[0]);
            result.Add(points[1]);
            result.Add(points[2]);
            int i = 3;
            while (i < points.Count - 3)
            {
                Vector3 prevDir = (points[i] - points[i - 1]).normalized;
                Vector3 nextDir = (points[i + 1] - points[i]).normalized;
                if (Vector3.Angle(prevDir, nextDir) >= Threshold)
                {
                    int nextIndex = i;
                    for (int j = 1; j < points.Count - 2; j++)
                    {
                        if (i + j + 1 >= points.Count - 1)
                        {
                            nextIndex = i + 1;
                            break;
                        }
                        Vector3 candidateDir = (points[i + j + 1] - points[i]).normalized;
                        if (Vector3.Angle(prevDir, candidateDir) < Threshold)
                        {
                            nextIndex = i + j;
                            break;
                        }
                    }
                    i = nextIndex;
                }
                else
                {
                    result.Add(points[i]);
                    i++;
                }
            }
            result.Add(points[points.Count - 3]);
            result.Add(points[points.Count - 2]);
            result.Add(points[points.Count - 1]);
            if (reverse)
            {
                result.Reverse();
            }
            return result;
        }

        // PORTED_RVA: 0x8c9e2f8
        public static List<Vector3> HandleAcuteAngles(List<Vector3> points, float Treshold, bool reverse)
        {
            if (points.Count < 5)
            {
                return points;
            }
            List<Vector3> result = new List<Vector3>(points.Count);
            if (reverse)
            {
                points.Reverse();
            }
            result.Add(points[0]);
            result.Add(points[1]);
            result.Add(points[2]);
            int half = (points.Count + 1) / 2;
            for (int i = 3; i < points.Count - 3; i++)
            {
                Vector3 prev = result[result.Count - 1];
                Vector3 curr = points[i];
                Vector3 next = points[i + 1];
                Vector3 dir1 = (curr - prev).normalized;
                Vector3 dir2 = (next - curr).normalized;
                float angle = Vector3.Angle(dir1, dir2);
                if (i >= half || angle <= Treshold)
                {
                    result.Add(curr);
                }
            }
            result.Add(points[points.Count - 3]);
            result.Add(points[points.Count - 2]);
            result.Add(points[points.Count - 1]);
            if (reverse)
            {
                result.Reverse();
            }
            return result;
        }

        // PORTED_RVA: 0x8c9eac0
        public static List<Vector3> HandleStartingAcuteAngles(List<Vector3> points, Vector2 angles)
        {
            if (points == null || points.Count <= 5)
            {
                return points;
            }
            Vector3 startDir1 = (points[2] - points[1]).normalized;
            Vector3 startDir2 = (points[3] - points[2]).normalized;
            float startAngle = Vector3.Angle(startDir1, startDir2);
            if (startAngle > angles.x && startAngle < angles.y)
            {
                Vector3 lineDir = (points[1] - points[0]).normalized;
                Vector3 projected = ProjectPointOnLine(points[2], points[0], lineDir);
                points[2] = Vector3.Lerp(points[2], projected, 0.5f);
            }
            else if (startAngle > angles.y)
            {
                float dist12 = Vector3.Distance(points[1], points[2]);
                float dist01 = Vector3.Distance(points[0], points[1]);
                if (dist12 < dist01)
                {
                    points[2] += (points[2] - points[1]).normalized * dist01;
                }
                points[2] += (points[2] - points[1]).normalized * dist12;
                float dist23 = Vector3.Distance(points[2], points[3]);
                Vector3 dir23 = (points[3] - points[2]).normalized;
                Vector3 perp = new Vector3(-dir23.z, 0f, dir23.x).normalized;
                Vector3 dir12 = (points[2] - points[1]).normalized;
                if (Vector3.Dot(perp, dir12) < 0f)
                {
                    perp = -perp;
                }
                Vector3 inserted = points[2] + dir23 * (dist23 * 0.33f) + perp * (dist23 * 0.25f);
                points.Insert(3, inserted);
            }
            Vector3 endDir1 = (points[points.Count - 3] - points[points.Count - 2]).normalized;
            Vector3 endDir2 = (points[points.Count - 4] - points[points.Count - 3]).normalized;
            float endAngle = Vector3.Angle(endDir1, endDir2);
            if (endAngle > angles.x && endAngle < angles.y)
            {
                Vector3 lineDir = (points[points.Count - 2] - points[points.Count - 1]).normalized;
                Vector3 projected = ProjectPointOnLine(points[points.Count - 3], points[points.Count - 1], lineDir);
                points[points.Count - 3] = Vector3.Lerp(points[points.Count - 3], projected, 0.5f);
            }
            else if (endAngle > angles.y)
            {
                float dist23 = Vector3.Distance(points[points.Count - 2], points[points.Count - 3]);
                float dist12 = Vector3.Distance(points[points.Count - 1], points[points.Count - 2]);
                if (dist23 < dist12)
                {
                    points[points.Count - 3] += (points[points.Count - 3] - points[points.Count - 2]).normalized * dist12;
                }
                points[points.Count - 3] += (points[points.Count - 3] - points[points.Count - 2]).normalized * dist23;
                float dist34 = Vector3.Distance(points[points.Count - 3], points[points.Count - 4]);
                Vector3 dir34 = (points[points.Count - 4] - points[points.Count - 3]).normalized;
                Vector3 perp = new Vector3(-dir34.z, 0f, dir34.x).normalized;
                Vector3 dir23 = (points[points.Count - 3] - points[points.Count - 2]).normalized;
                if (Vector3.Dot(perp, dir23) < 0f)
                {
                    perp = -perp;
                }
                Vector3 inserted = points[points.Count - 3] + dir34 * (dist34 * 0.33f) + perp * (dist34 * 0.25f);
                points.Insert(points.Count - 3, inserted);
            }
            return points;
        }

        // PORTED_RVA: 0x8ca0cf0
        private static Vector3 ProjectPointOnLine(Vector3 point, Vector3 lineOrigin, Vector3 lineDir)
        {
            return lineOrigin + Vector3.Dot(point - lineOrigin, lineDir.normalized) * lineDir.normalized;
        }

        // PORTED_RVA: 0x8c9df68
        public static List<Vector3> HandleSShape(List<Vector3> points, float Threshold)
        {
            if (points.Count < 7)
            {
                Vector3 startDir = (points[1] - points[0]).normalized;
                Vector3 endDir = (points[points.Count - 1] - points[points.Count - 2]).normalized;
                if (Vector3.Angle(startDir, endDir) < Threshold)
                {
                    while (points.Count > 4)
                    {
                        points.RemoveAt(2);
                    }
                }
            }
            return points;
        }

        // PORTED_RVA: 0x8ca0ab8
        public static void HandleKnots(List<Vector3> points, float baseDistance)
        {
            for (int i = points.Count - 2; i >= 2; i--)
            {
                if (Vector3.Distance(points[i], points[i - 1]) < baseDistance * 0.5f)
                {
                    points.RemoveAt(i);
                }
            }
            for (int i = points.Count - 2; i >= 2; i--)
            {
                if (Vector3.Distance(points[i], points[i + 1]) < baseDistance * 0.5f)
                {
                    points.RemoveAt(i);
                }
            }
        }
    }
}
