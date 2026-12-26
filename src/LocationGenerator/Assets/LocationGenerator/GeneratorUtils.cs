// PORTED_CLASS: Assets.LocationGenerator.GeneratorUtils
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.LocationGenerator
{
    public static class GeneratorUtils
    {
        // PORTED_RVA: 0x8cafbc4
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 GetCross(Vector3 from, Vector3 to)
        {
            return Vector3.Cross((to - from).normalized, Vector3.up);
        }

        // PORTED_RVA: 0x8cafd10
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 GetCrossDirection(Vector3 p1, Vector3 p2, Vector3 point)
        {
            Vector3 normalized = (p2 - p1).normalized;
            Vector3 normalized2 = (point - (p1 + p2) * 0.5f).normalized;
            Vector3 vector = new Vector3(-normalized.z, 0f, normalized.x);
            if (Vector3.Dot(vector, normalized2) > 0f)
            {
                return vector;
            }
            return -vector;
        }

        // PORTED_RVA: 0x8caff20
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static float Orientation(Vector3 p, Vector3 q, Vector3 r)
        {
            return (q.z - p.z) * (r.x - q.x) - (q.x - p.x) * (r.z - q.z);
        }

        // PORTED_RVA: 0x8caff48
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool OnSegment(Vector3 p, Vector3 q, Vector3 r)
        {
            return r.x <= Mathf.Max(p.x, q.x) && r.x >= Mathf.Min(p.x, q.x) && r.z <= Mathf.Max(p.z, q.z) && r.z >= Mathf.Min(p.z, q.z);
        }

        // PORTED_RVA: 0x8caff98
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsZero(float value, float epsilon = 1E-06f)
        {
            return value > -epsilon && value < epsilon;
        }

        // PORTED_RVA: 0x8cab9f0
        public static bool DoSegmentsIntersect(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2)
        {
            if (p1 == p2 || p1 == q2 || q1 == p2 || q1 == q2)
            {
                return false;
            }
            float o1 = Orientation(p1, q1, p2);
            float o2 = Orientation(p1, q1, q2);
            float o3 = Orientation(p2, q2, p1);
            float o4 = Orientation(p2, q2, q1);
            if (o1 * o2 < 0f && o3 * o4 < 0f)
            {
                return true;
            }
            if (IsZero(o1) && OnSegment(p1, q1, p2))
            {
                return true;
            }
            if (IsZero(o2) && OnSegment(p1, q1, q2))
            {
                return true;
            }
            if (IsZero(o3) && OnSegment(p2, q2, p1))
            {
                return true;
            }
            if (IsZero(o4) && OnSegment(p2, q2, q1))
            {
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x8caffac
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool ArrayContainsVector3(Vector3[] array, Vector3 target)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == target)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8cabc70
        public static float DistancePointToLine(Vector3 lineStart, Vector3 lineEnd, Vector3 point)
        {
            Vector3 closest = GetClosestPointOnSegment(lineStart, lineEnd, point);
            return Vector3.Distance(point, closest);
        }

        // PORTED_RVA: 0x8cb0038
        private static Vector3 GetClosestPointOnSegment(Vector3 A, Vector3 B, Vector3 P)
        {
            Vector3 ab = B - A;
            float magnitude = ab.magnitude;
            if (magnitude < 0.0001f)
            {
                return A;
            }
            Vector3 dir = ab / magnitude;
            float proj = Vector3.Dot(P - A, dir);
            if (proj <= 0f)
            {
                return A;
            }
            if (proj >= magnitude)
            {
                return B;
            }
            return A + dir * proj;
        }

        // PORTED_RVA: 0x8cb016c
        public static List<Vector3> GeneratePoints(float radius, Vector3 sampleRegionSize, int rejectionSamples = 30, int maxPoints = 30)
        {
            float cellSize = radius / 1.4142135f;
            int[,] grid = new int[Mathf.CeilToInt(sampleRegionSize.x / cellSize), Mathf.CeilToInt(sampleRegionSize.z / cellSize)];
            List<Vector3> points = new List<Vector3>(maxPoints);
            List<Vector3> spawnPoints = new List<Vector3>();
            spawnPoints.Add(sampleRegionSize * 0.5f);
            while (spawnPoints.Count > 0 && points.Count < maxPoints)
            {
                int spawnIndex = Random.Range(0, spawnPoints.Count);
                Vector3 spawnCentre = spawnPoints[spawnIndex];
                bool candidateAccepted = false;
                for (int i = 0; i < rejectionSamples; i++)
                {
                    float angle = Random.value * Mathf.PI * 2f;
                    Vector3 dir = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                    Vector3 candidate = spawnCentre + dir * Random.Range(radius, 2f * radius);
                    if (IsValid(candidate, sampleRegionSize, cellSize, radius, points, grid))
                    {
                        points.Add(candidate);
                        spawnPoints.Add(candidate);
                        grid[(int)(candidate.x / cellSize), (int)(candidate.z / cellSize)] = points.Count;
                        candidateAccepted = true;
                        break;
                    }
                }
                if (!candidateAccepted)
                {
                    int lastIndex = spawnPoints.Count - 1;
                    spawnPoints[spawnIndex] = spawnPoints[lastIndex];
                    spawnPoints.RemoveAt(lastIndex);
                }
            }
            return points;
        }

        // PORTED_RVA: 0x8cb0688
        private static bool IsValid(Vector3 candidate, Vector3 sampleRegionSize, float cellSize, float radius, List<Vector3> points, int[,] grid)
        {
            if (candidate.x >= 0f && candidate.x < sampleRegionSize.x && candidate.z >= 0f && candidate.z < sampleRegionSize.z)
            {
                int cellX = (int)(candidate.x / cellSize);
                int cellZ = (int)(candidate.z / cellSize);
                int searchStartX = Mathf.Max(0, cellX - 2);
                int searchEndX = Mathf.Min(cellX + 2, grid.GetLength(0) - 1);
                int searchStartZ = Mathf.Max(0, cellZ - 2);
                int searchEndZ = Mathf.Min(cellZ + 2, grid.GetLength(1) - 1);
                for (int x = searchStartX; x <= searchEndX; x++)
                {
                    for (int z = searchStartZ; z <= searchEndZ; z++)
                    {
                        int pointIndex = grid[x, z] - 1;
                        if (pointIndex != -1)
                        {
                            float sqrDst = (candidate - points[pointIndex]).sqrMagnitude;
                            if (sqrDst < radius * radius)
                            {
                                return false;
                            }
                        }
                    }
                }
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x8cb08a4
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 RotatePoint(in Vector3 point, float angle)
        {
            return Quaternion.Euler(0f, angle, 0f) * point;
        }

        // PORTED_RVA: 0x66cfb34
        public static void Shuffle<T>(IList<T> list, System.Random random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                T temp = list[j];
                list[j] = list[i];
                list[i] = temp;
            }
        }
    }
}
