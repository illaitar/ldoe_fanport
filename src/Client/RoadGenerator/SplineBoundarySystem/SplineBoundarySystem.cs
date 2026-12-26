// PORTED_CLASS: RoadGenerator.SplineBoundarySystem.SplineBoundarySystem
using System.Collections.Generic;
using RoadGenerator.Curves.CurveModels;
using UnityEngine;

namespace RoadGenerator.SplineBoundarySystem
{
    public class SplineBoundarySystem
    {
        private const float AngleStep = 5f;
        public int Density = 2;
        public Curve MainCurve;
        public List<Vector3> DebugPoints = new List<Vector3>();
        private readonly Vector3 _globalUp = Vector3.up;
        private readonly Vector3 _globalRight = Vector3.right;

        // PORTED_RVA: 0x5445208
        public List<BoundaryCurve> GenerateBoundaries(List<Vector3> mainCatmullRomSpline, float offset, List<IList<Vector3>> zoneShapes)
        {
            if (mainCatmullRomSpline.Count <= 1)
            {
                return new List<BoundaryCurve>();
            }
            Vector3[] array = DiscretizeCatmullRom(mainCatmullRomSpline).ToArray();
            List<Vector3> list = new List<Vector3> { mainCatmullRomSpline[0] };
            for (int i = 1; i < mainCatmullRomSpline.Count - 1; i++)
            {
                Vector3 from = mainCatmullRomSpline[i] - mainCatmullRomSpline[i - 1];
                Vector3 to = mainCatmullRomSpline[i + 1] - mainCatmullRomSpline[i];
                if (Vector3.Angle(from, to) > 0.001f)
                {
                    list.Add(mainCatmullRomSpline[i]);
                }
                int num = Density * i + Density / 2;
                if (Vector3.Distance(array[num], list[list.Count - 1]) > 1f && num < array.Length)
                {
                    list.Add(array[num]);
                }
                if (list.Count > 3)
                {
                    float num2 = Vector3.Angle(list[list.Count - 2] - list[list.Count - 1], list[list.Count - 4] - list[list.Count - 3]);
                    if (num2 > 5f && !Mathf.Approximately(num2, 180f))
                    {
                        list[list.Count - 3] = Vector3.Lerp(list[list.Count - 4], list[list.Count - 2], 0.5f);
                        list[list.Count - 2] = Vector3.Lerp(list[list.Count - 3], list[list.Count - 1], 0.5f);
                    }
                }
            }
            list.Add(mainCatmullRomSpline[mainCatmullRomSpline.Count - 1]);
            Vector3[] array2 = new KochanekBartelsCurve(new List<Vector3>(list), Density, 0f, 0f, 0f).Points.ToArray();
            if (array2.Length < 2)
            {
                return new List<BoundaryCurve>();
            }
            List<List<Vector3>> list2 = new List<List<Vector3>>();
            List<List<Vector3>> list3 = new List<List<Vector3>>();
            Vector3 vector = Vector3.forward;
            List<Vector3> list4 = new List<Vector3>();
            List<Vector3> list5 = new List<Vector3>();
            for (int j = 0; j < array2.Length; j++)
            {
                Vector3 vector2;
                if (j == 0)
                {
                    vector2 = array2[1] - array2[0];
                }
                else if (j == array2.Length - 1)
                {
                    vector2 = array2[j] + vector - array2[j - 1];
                }
                else
                {
                    vector2 = array2[j + 1] - array2[j - 1];
                }
                if (vector2.sqrMagnitude < 1E-06f)
                {
                    vector2 = (vector != Vector3.zero) ? vector : (array2[1] - array2[0]);
                }
                vector = vector2.normalized;
                Vector3 rhs = (Mathf.Abs(Vector3.Dot(vector, _globalUp)) > 0.99f) ? _globalRight : _globalUp;
                Vector3 normalized = Vector3.Cross(vector, rhs).normalized;
                Vector3 vector3 = array2[j] + normalized * offset;
                if (IsPointInZone(vector3, zoneShapes))
                {
                    list4.Add(vector3);
                }
                else if (list4.Count > 1)
                {
                    list2.Add(list4);
                    list4 = new List<Vector3>();
                }
                Vector3 vector4 = array2[j] - normalized * offset;
                if (IsPointInZone(vector4, zoneShapes))
                {
                    list5.Add(vector4);
                }
                else if (list5.Count > 1)
                {
                    list3.Add(list5);
                    list5 = new List<Vector3>();
                }
            }
            list2.Add(list4);
            list3.Add(list5);
            DebugPoints.Clear();
            List<BoundaryCurve> list6 = new List<BoundaryCurve>();
            ProcessBoundarySide(list2, new List<ZonePoint>(), true, list6);
            ProcessBoundarySide(list3, new List<ZonePoint>(), false, list6);
            return list6;
        }

        // PORTED_RVA: 0x5446484
        public bool IsPointInZone(Vector3 point, List<IList<Vector3>> zoneShapes)
        {
            for (int i = 0; i < zoneShapes.Count; i++)
            {
                if (IsPointInPolygon(point, zoneShapes[i]))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x54468d8
        public static bool IsPointInPolygon(Vector2 point, IList<Vector3> polygon)
        {
            bool flag = false;
            int count = polygon.Count;
            int index = count - 1;
            for (int i = 0; i < count; i++)
            {
                if ((polygon[i].z > point.y) != (polygon[index].z > point.y) &&
                    point.x < polygon[i].x + (point.y - polygon[i].z) * (polygon[index].x - polygon[i].x) / (polygon[index].z - polygon[i].z + float.Epsilon))
                {
                    flag = !flag;
                }
                index = i;
            }
            return flag;
        }

        // PORTED_RVA: 0x54468d0
        public static bool IsPointInPolygon(Vector3 point, IList<Vector3> polygon)
        {
            return IsPointInPolygon(new Vector2(point.x, point.z), polygon);
        }

        // PORTED_RVA: 0x5446bb4
        public List<BoundaryCurve> GenerateBoundaries(List<Vector3> mainCatmullRomSpline, float offset, List<ZonePoint> zonePoints, List<ZonePoint> maskedZonePoints)
        {
            if (mainCatmullRomSpline.Count <= 1)
            {
                return new List<BoundaryCurve>();
            }
            Vector3[] array = DiscretizeCatmullRom(mainCatmullRomSpline).ToArray();
            List<Vector3> list = new List<Vector3> { mainCatmullRomSpline[0] };
            for (int i = 1; i < mainCatmullRomSpline.Count - 1; i++)
            {
                Vector3 from = mainCatmullRomSpline[i] - mainCatmullRomSpline[i - 1];
                Vector3 to = mainCatmullRomSpline[i + 1] - mainCatmullRomSpline[i];
                if (Vector3.Angle(from, to) > 0.001f)
                {
                    list.Add(mainCatmullRomSpline[i]);
                }
                int num = Density * i + Density / 2;
                if (Vector3.Distance(array[num], list[list.Count - 1]) > 1f && num < array.Length)
                {
                    list.Add(array[num]);
                }
                if (list.Count > 3)
                {
                    float num2 = Vector3.Angle(list[list.Count - 2] - list[list.Count - 1], list[list.Count - 4] - list[list.Count - 3]);
                    if (num2 > 5f && !Mathf.Approximately(num2, 180f))
                    {
                        list[list.Count - 3] = Vector3.Lerp(list[list.Count - 4], list[list.Count - 2], 0.5f);
                        list[list.Count - 2] = Vector3.Lerp(list[list.Count - 3], list[list.Count - 1], 0.5f);
                    }
                }
            }
            list.Add(mainCatmullRomSpline[mainCatmullRomSpline.Count - 1]);
            Vector3[] array2 = new KochanekBartelsCurve(new List<Vector3>(list), Density, 0f, 0f, 0f).Points.ToArray();
            if (array2.Length < 2)
            {
                return new List<BoundaryCurve>();
            }
            List<List<Vector3>> list2 = new List<List<Vector3>>();
            List<List<Vector3>> list3 = new List<List<Vector3>>();
            Vector3 vector = Vector3.forward;
            List<Vector3> list4 = new List<Vector3>();
            List<Vector3> list5 = new List<Vector3>();
            ZonePoint currentZone = null;
            ZonePoint currentZone2 = null;
            Vector3 prevPoint = Vector3.zero;
            Vector3 prevPoint2 = Vector3.zero;
            for (int j = 0; j < array2.Length; j++)
            {
                Vector3 vector2;
                if (j == 0)
                {
                    vector2 = array2[1] - array2[0];
                }
                else if (j == array2.Length - 1)
                {
                    vector2 = array2[j] + vector - array2[j - 1];
                }
                else
                {
                    vector2 = array2[j + 1] - array2[j - 1];
                }
                if (vector2.sqrMagnitude < 1E-06f)
                {
                    vector2 = (vector != Vector3.zero) ? vector : (array2[1] - array2[0]);
                }
                vector = vector2.normalized;
                Vector3 rhs = (Mathf.Abs(Vector3.Dot(vector, _globalUp)) > 0.99f) ? _globalRight : _globalUp;
                Vector3 normalized = Vector3.Cross(vector, rhs).normalized;
                Vector3 vector3 = array2[j] + normalized * offset;
                Vector3 vector4 = array2[j] - normalized * offset;
                if (maskedZonePoints == null || maskedZonePoints.Count == 0)
                {
                    list4.Add(vector3);
                    list5.Add(vector4);
                }
                else
                {
                    CheckPointInZone(ref currentZone, vector3, prevPoint, list4, list2, maskedZonePoints, j == 0);
                    CheckPointInZone(ref currentZone2, vector4, prevPoint2, list5, list3, maskedZonePoints, j == 0);
                    if (currentZone == null || currentZone2 == null)
                    {
                        foreach (ZonePoint maskedZonePoint in maskedZonePoints)
                        {
                            float radiusSqrt = maskedZonePoint.Radius * maskedZonePoint.Radius;
                            if (currentZone == null)
                            {
                                TryEnterZone(ref currentZone, vector3, prevPoint, list4, maskedZonePoint, radiusSqrt, j == 0);
                            }
                            if (currentZone2 == null)
                            {
                                TryEnterZone(ref currentZone2, vector4, prevPoint2, list5, maskedZonePoint, radiusSqrt, j == 0);
                            }
                        }
                    }
                }
                prevPoint = vector3;
                prevPoint2 = vector4;
            }
            if (maskedZonePoints == null || currentZone != null || maskedZonePoints.Count == 0)
            {
                list2.Add(list4);
            }
            if (maskedZonePoints == null || currentZone2 != null || maskedZonePoints.Count == 0)
            {
                list3.Add(list5);
            }
            DebugPoints.Clear();
            List<BoundaryCurve> list6 = new List<BoundaryCurve>();
            ProcessBoundarySide(list2, zonePoints, true, list6);
            ProcessBoundarySide(list3, zonePoints, false, list6);
            return list6;
        }

        // PORTED_RVA: 0x5446540
        private void ProcessBoundarySide(List<List<Vector3>> sidePoints, List<ZonePoint> zonePoints, bool isLeftSide, List<BoundaryCurve> result)
        {
            foreach (List<Vector3> sidePoint in sidePoints)
            {
                List<Vector3> curve = new List<Vector3>(sidePoint);
                List<Vector3> curve2 = FindSelfIntersections(curve);
                foreach (List<Vector3> item in ProcessSide(curve2, zonePoints, isLeftSide))
                {
                    LineUtility.Simplify(item, 0.1f, item);
                    result.Add(new BoundaryCurve(item, isLeftSide));
                }
            }
        }

        // PORTED_RVA: 0x5448358
        private void TryEnterZone(ref ZonePoint currentZone, Vector3 point, Vector3 prevPoint, List<Vector3> maskedPoints, ZonePoint mask, float radiusSqrt, bool isStart)
        {
            if ((point - mask.Position).sqrMagnitude < radiusSqrt)
            {
                if (!isStart && SegmentCircleIntersection(prevPoint, point, mask.Position, radiusSqrt, out Vector3 entry, out Vector3 _))
                {
                    maskedPoints.Add(entry);
                }
                maskedPoints.Add(point);
                currentZone = mask;
            }
        }

        // PORTED_RVA: 0x5447e38
        private void CheckPointInZone(ref ZonePoint currentZone, Vector3 point, Vector3 prevPoint, List<Vector3> maskedPoints, List<List<Vector3>> zonePoints, List<ZonePoint> maskedZonePoints, bool isStart)
        {
            if (currentZone == null)
            {
                return;
            }
            float num = currentZone.Radius * currentZone.Radius;
            if ((point - currentZone.Position).sqrMagnitude < num)
            {
                maskedPoints.Add(point);
                return;
            }
            foreach (ZonePoint maskedZonePoint in maskedZonePoints)
            {
                if (maskedZonePoint != currentZone && (point - maskedZonePoint.Position).sqrMagnitude < maskedZonePoint.Radius * maskedZonePoint.Radius)
                {
                    maskedPoints.Add(point);
                    currentZone = maskedZonePoint;
                    return;
                }
            }
            if (!isStart && SegmentCircleIntersection(prevPoint, point, currentZone.Position, num, out Vector3 _, out Vector3 exit))
            {
                maskedPoints.Add(exit);
            }
            zonePoints.Add(new List<Vector3>(maskedPoints));
            maskedPoints.Clear();
            currentZone = null;
        }

        // PORTED_RVA: 0x5446388
        private List<Vector3> DiscretizeCatmullRom(List<Vector3> controlPoints)
        {
            MainCurve = new KochanekBartelsCurve(controlPoints, Density, 0f, 0f, 0f);
            return MainCurve.Points;
        }

        // PORTED_RVA: 0x5448ba0
        private List<List<Vector3>> ProcessSide(List<Vector3> curve, List<ZonePoint> allZones, bool isLeft)
        {
            List<ZonePoint> list = new List<ZonePoint>(allZones.Count);
            List<ZonePoint> list2 = new List<ZonePoint>(allZones.Count);
            bool flag = false;
            foreach (ZonePoint allZone in allZones)
            {
                if (isLeft ? allZone.AffectLeft : allZone.AffectRight)
                {
                    flag = true;
                    if (allZone.Type == ZoneType.Break)
                    {
                        list2.Add(allZone);
                    }
                    else if (allZone.Type == ZoneType.Bubble)
                    {
                        list.Add(allZone);
                    }
                }
            }
            if (!flag)
            {
                return new List<List<Vector3>>(1) { curve };
            }
            List<List<Vector3>> list3 = new List<List<Vector3>>(1) { curve };
            List<List<Vector3>> list4 = new List<List<Vector3>>(list3.Count * 2);
            for (int i = 0; i < list.Count; i++)
            {
                ZonePoint zone = list[i];
                list3 = MergeSegmentsIfJointInsideBubble(list3, zone);
                list4.Clear();
                for (int j = 0; j < list3.Count; j++)
                {
                    list4.AddRange(ApplyBubbleZone(list3[j], zone, list2));
                }
                List<List<Vector3>> list5 = list3;
                list3 = list4;
                list4 = list5;
            }
            if (list2.Count == 0)
            {
                return list3;
            }
            List<List<Vector3>> list6 = new List<List<Vector3>>(list3.Count);
            foreach (List<Vector3> item in list3)
            {
                list6.AddRange(ApplyBreakZones(item, list2));
            }
            return list6;
        }

        // PORTED_RVA: 0x54493b4
        private List<List<Vector3>> MergeSegmentsIfJointInsideBubble(List<List<Vector3>> curves, ZonePoint bubbleZone)
        {
            if (curves.Count < 2)
            {
                return curves;
            }
            List<List<Vector3>> list = new List<List<Vector3>>(curves.Count);
            float num = bubbleZone.Radius * bubbleZone.Radius;
            int num2 = 0;
            while (num2 < curves.Count)
            {
                if (num2 < curves.Count - 1)
                {
                    Vector3 vector = curves[num2][curves[num2].Count - 1];
                    Vector3 vector2 = curves[num2 + 1][0];
                    if ((vector - bubbleZone.Position).sqrMagnitude < num && (vector2 - bubbleZone.Position).sqrMagnitude < num)
                    {
                        List<Vector3> list2 = new List<Vector3>(curves[num2]);
                        list2.AddRange(curves[num2 + 1].GetRange(1, curves[num2 + 1].Count - 1));
                        list.Add(list2);
                        num2 += 2;
                        continue;
                    }
                }
                list.Add(curves[num2]);
                num2++;
            }
            return list;
        }

        // PORTED_RVA: 0x5448580
        public List<Vector3> FindSelfIntersections(List<Vector3> curve, float epsilon = 1E-05f, int density = 5)
        {
            int count = curve.Count;
            if (count < 4)
            {
                return new List<Vector3>(curve);
            }
            List<Vector2Int> list = new List<Vector2Int>(count);
            List<Vector3> list2 = new List<Vector3>(count);
            int num = int.MaxValue;
            int num2 = int.MinValue;
            for (int i = 0; i < count - 1; i++)
            {
                Vector3 vector = curve[i];
                Vector3 p = curve[i + 1];
                for (int j = i + 2; j < count - 1; j++)
                {
                    if (i == 0 && j == count - 2)
                    {
                        continue;
                    }
                    Vector3 q = curve[j];
                    Vector3 vector2 = curve[j + 1];
                    if (SegmentsIntersect(vector, p, q, vector2, out Vector3 _, epsilon))
                    {
                        if (i >= num2)
                        {
                            list.Add(new Vector2Int(i, j));
                            DebugPoints.Add(vector);
                            DebugPoints.Add(vector2);
                            num = i;
                            num2 = j;
                        }
                        else if (j > num2)
                        {
                            list[list.Count - 1] = new Vector2Int(num, j);
                            DebugPoints[DebugPoints.Count - 1] = vector2;
                            num2 = j;
                        }
                        break;
                    }
                }
            }
            int num3 = 0;
            for (int k = 0; k < list.Count; k++)
            {
                int x = list[k].x;
                int y = list[k].y;
                if (x >= num3)
                {
                    list2.AddRange(curve.GetRange(num3, x - num3 + 1));
                }
                num3 = y + 1;
            }
            int num4 = curve.Count - num3;
            if (num4 > 1)
            {
                list2.AddRange(curve.GetRange(num3, num4));
            }
            else if (num4 == 1)
            {
                list2.Add(curve[num3]);
            }
            return list2;
        }

        // PORTED_RVA: 0x5449b2c
        public static bool SegmentsIntersect(Vector3 p1, Vector3 p2, Vector3 q1, Vector3 q2, out Vector3 intersection, float epsilon = 1E-05f)
        {
            intersection = Vector3.zero;
            float num = p2.x - p1.x;
            float num2 = p2.z - p1.z;
            float num3 = q2.x - q1.x;
            float num4 = q2.z - q1.z;
            float num5 = num * num4 - num2 * num3;
            if (Mathf.Abs(num5) < epsilon)
            {
                return false;
            }
            float num6 = p1.x - q1.x;
            float num7 = p1.z - q1.z;
            float num8 = (num * num7 - num2 * num6) / num5;
            if (num8 < 0f || num8 > 1f)
            {
                return false;
            }
            float num9 = (num7 * num3 - num6 * num4) / num5;
            if (num9 < 0f || num9 > 1f)
            {
                return false;
            }
            intersection = new Vector3(p1.x + num * num9, Mathf.Lerp(p1.y, p2.y, num9), p1.z + num2 * num9);
            return true;
        }

        // PORTED_RVA: 0x544976c
        private List<List<Vector3>> ApplyBubbleZone(List<Vector3> curve, ZonePoint zone, List<ZonePoint> breakZones)
        {
            List<IntersectionPoint> list = FindCurveIntersections(curve, zone.Position, zone.Radius);
            if (list.Count < 2)
            {
                return HandleBubbleNoIntersections(curve, zone);
            }
            return HandleBubbleIntersections(curve, zone, list, breakZones);
        }

        // PORTED_RVA: 0x5449f70
        private List<List<Vector3>> HandleBubbleNoIntersections(List<Vector3> curve, ZonePoint zone)
        {
            float num = zone.Radius * zone.Radius;
            List<int> list = new List<int>();
            for (int i = 0; i < curve.Count; i++)
            {
                if ((curve[i] - zone.Position).sqrMagnitude < num)
                {
                    list.Add(i);
                }
            }
            if (list.Count < 2)
            {
                return new List<List<Vector3>> { curve };
            }
            int num2 = list[0];
            int num3 = list[list.Count - 1];
            Vector3 entryPoint = curve[num2];
            Vector3 exitPoint = curve[num3];
            List<Vector3> beforePart = curve.GetRange(0, num2 + 1);
            List<Vector3> afterPart = curve.GetRange(num3, curve.Count - num3);
            return CreateFinalBubbleSegments(beforePart, afterPart, entryPoint, exitPoint, zone);
        }

        // PORTED_RVA: 0x544a2dc
        private List<List<Vector3>> HandleBubbleIntersections(List<Vector3> curve, ZonePoint zone, List<IntersectionPoint> intersections, List<ZonePoint> breakZones)
        {
            IntersectionPoint intersectionPoint = intersections[0];
            IntersectionPoint intersectionPoint2 = intersections[intersections.Count - 1];
            List<Vector3> list = curve.GetRange(0, intersectionPoint.SegmentIndex + 1);
            list.Add(intersectionPoint.Point);
            List<Vector3> list2 = new List<Vector3>(curve.Count - intersectionPoint2.SegmentIndex);
            list2.Add(intersectionPoint2.Point);
            for (int i = intersectionPoint2.SegmentIndex + 1; i < curve.Count; i++)
            {
                list2.Add(curve[i]);
            }
            return CreateFinalBubbleSegments(list, list2, intersectionPoint.Point, intersectionPoint2.Point, zone);
        }

        // PORTED_RVA: 0x544a5f8
        private List<List<Vector3>> CreateFinalBubbleSegments(List<Vector3> beforePart, List<Vector3> afterPart, Vector3 entryPoint, Vector3 exitPoint, ZonePoint zone)
        {
            List<Vector3> list = GenerateBubbleArc(entryPoint, exitPoint, zone);
            if (list.Count == 0)
            {
                return new List<List<Vector3>> { MergeSegments(beforePart, afterPart) };
            }
            if (zone.SeparateCurve)
            {
                return new List<List<Vector3>> { beforePart, list, afterPart };
            }
            return new List<List<Vector3>> { MergeSegments(beforePart, list, afterPart) };
        }

        // PORTED_RVA: 0x544ad70
        private List<Vector3> MergeSegments(params List<Vector3>[] parts)
        {
            int num = 0;
            for (int i = 0; i < parts.Length; i++)
            {
                num += parts[i].Count;
            }
            List<Vector3> list = new List<Vector3>(num);
            for (int j = 0; j < parts.Length; j++)
            {
                list.AddRange(parts[j]);
            }
            return list;
        }

        // PORTED_RVA: 0x544a9ec
        private List<Vector3> GenerateBubbleArc(Vector3 entry, Vector3 exit, ZonePoint zone)
        {
            Vector3 position = zone.Position;
            float radius = zone.Radius;
            Vector3 normalized = (entry - position).normalized;
            Vector3 normalized2 = (exit - position).normalized;
            float num = Mathf.Atan2(normalized.z, normalized.x) * Mathf.Rad2Deg;
            float target = Mathf.Atan2(normalized2.z, normalized2.x) * Mathf.Rad2Deg;
            float num2 = Mathf.DeltaAngle(num, target);
            float num3 = (num2 >= 0f) ? AngleStep : -AngleStep;
            int num4 = Mathf.FloorToInt(Mathf.Abs(num2 / num3));
            Vector3[] array = new Vector3[num4 + 1];
            for (int i = 0; i <= num4; i++)
            {
                float f = (num + num3 * (float)i) * Mathf.Deg2Rad;
                array[i] = new Vector3(position.x + radius * Mathf.Cos(f), position.y, position.z + radius * Mathf.Sin(f));
            }
            return new List<Vector3>(array);
        }

        // PORTED_RVA: 0x54497fc
        private List<List<Vector3>> ApplyBreakZones(List<Vector3> curve, List<ZonePoint> zones)
        {
            if (zones == null || zones.Count == 0)
            {
                return new List<List<Vector3>>(1) { curve };
            }
            List<List<Vector3>> list = new List<List<Vector3>>(1) { curve };
            for (int i = 0; i < zones.Count; i++)
            {
                ZonePoint zone = zones[i];
                List<List<Vector3>> list2 = new List<List<Vector3>>(list.Count * 2);
                for (int j = 0; j < list.Count; j++)
                {
                    List<List<Vector3>> list3 = SplitCurveByZone(list[j], zone);
                    for (int k = 0; k < list3.Count; k++)
                    {
                        list2.Add(list3[k]);
                    }
                }
                list = list2;
            }
            return list;
        }

        // PORTED_RVA: 0x544aea0
        private List<List<Vector3>> SplitCurveByZone(List<Vector3> curve, ZonePoint zone)
        {
            List<List<Vector3>> list = new List<List<Vector3>>();
            if (curve.Count < 2)
            {
                return list;
            }
            float num = zone.Radius * zone.Radius;
            List<Vector3> list2 = new List<Vector3>(curve.Count);
            for (int i = 0; i < curve.Count - 1; i++)
            {
                Vector3 vector = curve[i];
                Vector3 vector2 = curve[i + 1];
                bool flag = (vector - zone.Position).sqrMagnitude < num;
                bool flag2 = (vector2 - zone.Position).sqrMagnitude < num;
                if (!flag && !flag2)
                {
                    if (SegmentCircleIntersection(vector, vector2, zone.Position, num, out Vector3 entry, out Vector3 exit))
                    {
                        if (list2.Count == 0)
                        {
                            list2.Add(vector);
                        }
                        list2.Add(entry);
                        if (list2.Count > 1)
                        {
                            list.Add(new List<Vector3>(list2));
                        }
                        list2.Clear();
                        list2.Add(exit);
                    }
                    else if (list2.Count == 0)
                    {
                        list2.Add(vector);
                    }
                    list2.Add(vector2);
                }
                else if (!flag && flag2)
                {
                    if (SegmentCircleIntersection(vector, vector2, zone.Position, num, out Vector3 entry2, out Vector3 _))
                    {
                        list2.Add(entry2);
                        if (list2.Count > 1)
                        {
                            list.Add(new List<Vector3>(list2));
                        }
                        list2.Clear();
                    }
                }
                else if (flag && !flag2)
                {
                    if (SegmentCircleIntersection(vector, vector2, zone.Position, num, out Vector3 _, out Vector3 exit2))
                    {
                        list2.Add(exit2);
                        list2.Add(vector2);
                    }
                }
            }
            if (list2.Count > 1)
            {
                list.Add(list2);
            }
            return list;
        }

        // PORTED_RVA: 0x5449c98
        private List<IntersectionPoint> FindCurveIntersections(List<Vector3> curve, Vector3 center, float radius)
        {
            List<IntersectionPoint> list = new List<IntersectionPoint>();
            float radiusSqr = radius * radius;
            for (int i = 0; i < curve.Count - 1; i++)
            {
                if (SegmentCircleIntersection(curve[i], curve[i + 1], center, radiusSqr, out Vector3 entry, out Vector3 exit))
                {
                    if (entry != Vector3.zero)
                    {
                        list.Add(new IntersectionPoint(i, entry));
                    }
                    if (exit != Vector3.zero && exit != entry)
                    {
                        list.Add(new IntersectionPoint(i, exit));
                    }
                }
            }
            return list;
        }

        // PORTED_RVA: 0x5449280
        private bool SegmentCircleIntersection(Vector3 p1, Vector3 p2, Vector3 center, float radiusSqr, out Vector3 entry, out Vector3 exit)
        {
            entry = Vector3.zero;
            exit = Vector3.zero;
            Vector3 vector = p2 - p1;
            Vector3 vector2 = p1 - center;
            float sqrMagnitude = vector.sqrMagnitude;
            float num = 2f * Vector3.Dot(vector, vector2);
            float num2 = vector2.sqrMagnitude - radiusSqr;
            float num3 = num * num - 4f * sqrMagnitude * num2;
            if (num3 < 0f)
            {
                return false;
            }
            float num4 = Mathf.Sqrt(num3);
            float num5 = (-num - num4) / (2f * sqrMagnitude);
            float num6 = (-num + num4) / (2f * sqrMagnitude);
            bool flag = num5 >= 0f && num5 <= 1f;
            bool flag2 = num6 >= 0f && num6 <= 1f;
            if (flag)
            {
                entry = p1 + vector * num5;
            }
            if (flag2)
            {
                exit = p1 + vector * num6;
            }
            return flag || flag2;
        }

        // PORTED_RVA: 0x544b5c4
        public SplineBoundarySystem()
        {
        }
    }
}
