// PORTED_CLASS: ConcomitantObjects.AdjacentCurveSpawner
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Buffers;
using System.Collections.Generic;
using RoadGenerator.Bumpers;
using RoadGenerator.Curves.CurveModels;
using UnityEngine;
using UnityEngine.Rendering;

namespace ConcomitantObjects
{
    public static class AdjacentCurveSpawner
    {
        // PORTED_RVA: 0x55a6a08
        public static PlacementPoint[] CalculateAdjacentPoints(Curve[] curves, WeightedConcomitantObject[] weightedObjects, float placementFrequency, float decimationChance = 0f)
        {
            int totalWeight;
            if (curves == null || weightedObjects == null || curves.Length == 0 || placementFrequency <= 0f || weightedObjects.Length == 0 || (totalWeight = GetTotalWeight(weightedObjects)) < 1)
            {
                return Array.Empty<PlacementPoint>();
            }
            int capacity = EstimateTotalCapacity(curves, placementFrequency);
            if (capacity < 5)
            {
                capacity = 4;
            }
            PlacementPoint[] points = ArrayPool<PlacementPoint>.Shared.Rent(capacity);
            int totalCount = 0;
            for (int i = 0; i < curves.Length; i++)
            {
                AppendAdjacentPoints(curves[i], weightedObjects, totalWeight, placementFrequency, decimationChance, ref points, ref totalCount);
            }
            if (totalCount == 0)
            {
                ArrayPool<PlacementPoint>.Shared.Return(points);
                return Array.Empty<PlacementPoint>();
            }
            PlacementPoint[] result = new PlacementPoint[totalCount];
            Array.Copy(points, result, totalCount);
            ArrayPool<PlacementPoint>.Shared.Return(points);
            return result;
        }

        // PORTED_RVA: 0x55a6f00
        private static void AppendAdjacentPoints(Curve curve, WeightedConcomitantObject[] weightedObjects, int totalWeight, float placementFrequency, float decimationChance, ref PlacementPoint[] points, ref int totalCount)
        {
            if (curve == null || curve.Points == null || curve.Points.Count < 2)
            {
                return;
            }
            float totalDistance = curve.GetDistance(curve.Points.Count - 1);
            if (totalDistance <= 0f)
            {
                return;
            }
            for (float distance = 0f; distance < totalDistance; distance += placementFrequency)
            {
                if (UnityEngine.Random.value > decimationChance)
                {
                    int weightedIndex = GetRandomWeighted(totalWeight, weightedObjects);
                    if (weightedObjects[weightedIndex].TryGetRandomIndex(out int gameObjectIndex))
                    {
                        EnsurePlacementCapacity(ref points, totalCount + 1, totalCount);
                        Vector3 point = GetPointAtDistance(curve, distance);
                        points[totalCount++] = new PlacementPoint(point, weightedIndex, gameObjectIndex);
                    }
                }
            }
        }

        // PORTED_RVA: 0x55a780c
        public static void ChangeGameObjectProperties(GameObject gameObject, Material material, Mesh mesh)
        {
            gameObject.layer = LayerMask.NameToLayer("ShadowCasterDynamic");
            MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshFilter.sharedMesh = mesh;
            meshRenderer.shadowCastingMode = ShadowCastingMode.On;
            meshRenderer.receiveShadows = true;
            meshRenderer.lightProbeUsage = LightProbeUsage.Off;
        }

        // PORTED_RVA: 0x55a7918
        public static void InstantiateBumpers(Curve[] curves, Transform root, BumperData bumperData)
        {
            InstantiateBumpers((IReadOnlyList<Curve>)curves, root, bumperData);
        }

        // PORTED_RVA: 0x55a791c
        private static bool IsBumpersValid(IReadOnlyList<Curve> curves, BumperData data)
        {
            if (curves == null || data == null || curves.Count < 1)
            {
                return false;
            }
            if (data.UseGameObjectBumpers)
            {
                return true;
            }
            return data.BumperMaterial != null && data.BeamMesh != null && data.RackMesh != null;
        }

        // PORTED_RVA: 0x55a7a74
        private static void CreateRackToCopy(BumperData bumperData, ref GameObject rackOriginal, ref GameObject endRack)
        {
            if (bumperData.UseGameObjectBumpers)
            {
                endRack = UnityEngine.Object.Instantiate(bumperData.RackPrefab);
                rackOriginal = endRack;
            }
            else
            {
                rackOriginal = new GameObject("Rack");
                ChangeGameObjectProperties(rackOriginal, bumperData.BumperMaterial, bumperData.RackMesh);
                endRack = rackOriginal;
            }
            if (bumperData.CustomEndRackMesh != null)
            {
                endRack = new GameObject("EndRack");
                ChangeGameObjectProperties(endRack, bumperData.BumperMaterial, bumperData.CustomEndRackMesh);
            }
        }

        // PORTED_RVA: 0x55a7c30
        private static Quaternion GenerateRandomAngle(BumperData bumperData)
        {
            float x = UnityEngine.Random.Range(bumperData.RandomXRotationRange.x, bumperData.RandomXRotationRange.y);
            float y = UnityEngine.Random.Range(bumperData.RandomYRotationRange.x, bumperData.RandomYRotationRange.y);
            float z = UnityEngine.Random.Range(bumperData.RandomZRotationRange.x, bumperData.RandomZRotationRange.y);
            return Quaternion.Euler(x, y, z);
        }

        // PORTED_RVA: 0x55a7cbc
        private static void AddRack(BumperData bumperData, float meshStart, Curve curve, float length, GameObject rackOriginal, Quaternion randomRotation, int sideMultiplier, Transform root, Vector3 position, Quaternion rotation)
        {
            if (bumperData.AddFromPivot)
            {
                InstantiateRack(rackOriginal, root, position, rotation, bumperData, sideMultiplier);
                return;
            }
            EvaluateByDistance(curve.Points, meshStart, length, out Vector3 evalPos, out Vector3 tangent, out Vector3 upVector);
            Quaternion finalRotation = Quaternion.LookRotation(tangent, upVector) * randomRotation;
            InstantiateRack(rackOriginal, root, evalPos, finalRotation, bumperData, sideMultiplier);
        }

        // PORTED_RVA: 0x55a8a80
        private static void AddRackAtEnd(BumperData bumperData, Curve curve, float length, int sideMultiplier, GameObject endRack, Transform root)
        {
            EvaluateByDistance(curve.Points, 0f, length, out Vector3 startPos, out Vector3 startTangent, out Vector3 startUp);
            Quaternion startRotation = Quaternion.LookRotation(startTangent, startUp);
            InstantiateRack(endRack, root, startPos, startRotation, bumperData, sideMultiplier);
            EvaluateByDistance(curve.Points, length, length, out Vector3 endPos, out Vector3 endTangent, out Vector3 endUp);
            Quaternion endRotation = Quaternion.LookRotation(endTangent, endUp);
            InstantiateRack(endRack, root, endPos, endRotation, bumperData, sideMultiplier);
        }

        // PORTED_RVA: 0x55a8c6c
        private static void CombineInstances(CombineInstance[] combineInstances, int combineInstanceCount, BumperData bumperData, Transform root)
        {
            if (combineInstanceCount == 0)
            {
                return;
            }
            GameObject combinedObj = new GameObject(bumperData.BeamMesh.name + "_Combined");
            combinedObj.transform.parent = root;
            Mesh combinedMesh = new Mesh();
            if (combineInstances.Length == combineInstanceCount)
            {
                combinedMesh.CombineMeshes(combineInstances);
            }
            else
            {
                CombineInstance[] trimmed = new CombineInstance[combineInstanceCount];
                Array.Copy(combineInstances, trimmed, combineInstanceCount);
                combinedMesh.CombineMeshes(trimmed);
            }
            ChangeGameObjectProperties(combinedObj, bumperData.BumperMaterial, combinedMesh);
            for (int i = 0; i < combineInstanceCount; i++)
            {
                UnityEngine.Object.Destroy(combineInstances[i].mesh);
            }
        }

        // PORTED_RVA: 0x55974f4
        public static void InstantiateBumpers(IReadOnlyList<Curve> curves, Transform root, BumperData bumperData)
        {
            if (!IsBumpersValid(curves, bumperData))
            {
                return;
            }
            GameObject rackOriginal = null;
            GameObject endRack = null;
            CreateRackToCopy(bumperData, ref rackOriginal, ref endRack);
            Vector3[] originalVertices = bumperData.UseGameObjectBumpers ? Array.Empty<Vector3>() : bumperData.BeamMesh.vertices;
            Vector3[] originalNormals = bumperData.UseGameObjectBumpers ? Array.Empty<Vector3>() : bumperData.BeamMesh.normals;
            int[] flippedTriangles = null;
            foreach (Curve curve in curves)
            {
                float length = curve.GetAllDistances();
                float meshLength = bumperData.UseGameObjectBumpers ? 1f : bumperData.BeamMesh.bounds.size.z + bumperData.BumperXOffset;
                int maxCount = (!bumperData.isClipped || bumperData.isBend)
                    ? Mathf.CeilToInt(length / meshLength)
                    : Mathf.FloorToInt(length / meshLength);
                if (maxCount < 1)
                {
                    continue;
                }
                int sideMultiplier = curve.IsLeft ? -1 : 1;
                CombineInstance[] combineInstances = new CombineInstance[maxCount];
                if (curve.IsLeft && !bumperData.UseGameObjectBumpers && flippedTriangles == null)
                {
                    flippedTriangles = CreateFlippedTriangles(bumperData.BeamMesh.triangles);
                }
                int combineCount = 0;
                if (length > 0f)
                {
                    float meshStart = 0f;
                    int iterations = 0;
                    while (true)
                    {
                        Quaternion randomRotation = GenerateRandomAngle(bumperData);
                        int randomChance = UnityEngine.Random.Range(0, 100);
                        Vector3 position = default;
                        Quaternion rotation = default;
                        float nextStart;
                        if (!bumperData.UseGameObjectBumpers)
                        {
                            Mesh deformedMesh = DeformMeshToLocalSpace(curve.Points, bumperData.BeamMesh, meshStart, length, out position, out rotation, originalVertices, originalNormals, sideMultiplier, bumperData.isBend, bumperData.isClipped, flippedTriangles);
                            nextStart = meshLength + meshStart;
                            if (randomChance >= bumperData.BumperSkipChance && deformedMesh != null)
                            {
                                rotation *= randomRotation;
                                CombineInstance instance = new CombineInstance
                                {
                                    mesh = deformedMesh,
                                    transform = Matrix4x4.TRS(new Vector3(position.x, bumperData.BeamMesh.bounds.center.y, position.z), rotation, Vector3.one),
                                };
                                combineInstances[combineCount++] = instance;
                                if (length - meshStart >= bumperData.BeamMesh.bounds.size.z)
                                {
                                    AddRack(bumperData, meshStart, curve, length, rackOriginal, randomRotation, sideMultiplier, root, position, rotation);
                                }
                            }
                        }
                        else
                        {
                            nextStart = meshStart + bumperData.RackDistance;
                            if (randomChance >= bumperData.BumperSkipChance)
                            {
                                EvaluateByDistance(curve.Points, meshStart + bumperData.RackDistance * 0.5f, length, out position, out Vector3 tangent, out Vector3 upVector);
                                rotation = Quaternion.LookRotation(tangent, upVector) * randomRotation;
                                AddRack(bumperData, meshStart, curve, length, rackOriginal, randomRotation, sideMultiplier, root, position, rotation);
                            }
                        }
                        meshStart = nextStart;
                        if (iterations >= 999 || meshStart >= length)
                        {
                            break;
                        }
                        iterations++;
                    }
                }
                if (bumperData.AddRackAtEnd)
                {
                    AddRackAtEnd(bumperData, curve, length, sideMultiplier, endRack, root);
                }
                CombineInstances(combineInstances, combineCount, bumperData, root);
            }
            UnityEngine.Object.Destroy(rackOriginal);
            if (endRack != rackOriginal)
            {
                UnityEngine.Object.Destroy(endRack);
            }
        }

        // PORTED_RVA: 0x55a88bc
        private static void InstantiateRack(GameObject rackOriginal, Transform root, Vector3 position, Quaternion rotation, BumperData bumperData, float sideMultiplier)
        {
            GameObject rack = UnityEngine.Object.Instantiate(rackOriginal, root);
            float y = bumperData.UseGameObjectBumpers ? 0f : bumperData.BeamMesh.bounds.center.y;
            rack.transform.position = new Vector3(position.x, y, position.z);
            rack.transform.rotation = rotation;
            rack.transform.Translate(new Vector3(bumperData.RackHorizontalOffset * sideMultiplier, bumperData.RackVerticalOffset, 0f), Space.Self);
            if (sideMultiplier < 0f)
            {
                rack.transform.Rotate(0f, 180f, 0f);
            }
        }

        // PORTED_RVA: 0x55a99a4
        public static GameObject[] InstantiateConcomitantObjects(Curve[] curves, WeightedConcomitantObject[] weightedObjects, float placementFrequency, float decimationChance)
        {
            PlacementPoint[] points = CalculateAdjacentPoints(curves, weightedObjects, placementFrequency, decimationChance);
            GameObject[] result = new GameObject[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                WeightedConcomitantObject weighted = weightedObjects[points[i].WeightedObjectIndex];
                if (!weighted.IsBent)
                {
                    GameObject instance = UnityEngine.Object.Instantiate(weighted.ConcomitantObjects[points[i].GameObjectIndex]);
                    instance.transform.position = new Vector3(points[i].Placement.x, 0f, points[i].Placement.z);
                    instance.transform.rotation = Quaternion.Euler(0f, points[i].Placement.y, 0f);
                    result[i] = instance;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x55a7ea8
        public static void EvaluateByDistance(IList<Vector3> points, float distance, float totalLength, out Vector3 position, out Vector3 tangent, out Vector3 upVector)
        {
            if (points == null || points.Count == 0)
            {
                position = Vector3.zero;
                tangent = Vector3.zero;
                upVector = Vector3.zero;
                return;
            }
            if (points.Count == 1)
            {
                position = points[0];
                tangent = Vector3.forward;
                upVector = Vector3.up;
                return;
            }
            float accumulated = 0f;
            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector3 p0 = points[i];
                Vector3 p1 = points[i + 1];
                float segmentLength = Vector3.Distance(p0, p1);
                if (accumulated + segmentLength >= distance)
                {
                    float t = segmentLength > 0f ? Mathf.Clamp01((distance - accumulated) / segmentLength) : 0f;
                    position = Vector3.Lerp(p0, p1, t);
                    tangent = (p1 - p0).normalized;
                    upVector = Vector3.up;
                    return;
                }
                accumulated += segmentLength;
            }
            position = points[points.Count - 1];
            tangent = (points[points.Count - 1] - points[points.Count - 2]).normalized;
            upVector = Vector3.up;
        }

        // PORTED_RVA: 0x55a8f2c
        public static Mesh DeformMeshToLocalSpace(IList<Vector3> curvePoints, Mesh originalMesh, float meshStartDistance, float totalCurveLength, out Vector3 position, out Quaternion rotation, Vector3[] originalVertices, Vector3[] originalNormals, float sideMultiplier = 1f, bool isBend = true, bool isClipped = true, int[] flippedTriangles = null)
        {
            Mesh deformedMesh = UnityEngine.Object.Instantiate(originalMesh);
            int vertexCount = originalVertices.Length;
            Vector3[] deformedVertices = ArrayPool<Vector3>.Shared.Rent(vertexCount);
            Vector3[] deformedNormals = ArrayPool<Vector3>.Shared.Rent(vertexCount);
            try
            {
                float meshLength = originalMesh.bounds.size.z;
                Vector3 center = originalMesh.bounds.center;
                EvaluateByDistance(curvePoints, meshStartDistance + meshLength * 0.5f, totalCurveLength, out position, out Vector3 tangent, out Vector3 upVector);
                rotation = Quaternion.LookRotation(tangent, upVector);
                Matrix4x4 pivotMatrix = Matrix4x4.TRS(new Vector3(position.x, 0f, position.z), rotation, Vector3.one);
                Matrix4x4 inversePivotMatrix = pivotMatrix.inverse;
                if (isBend || (totalCurveLength - meshStartDistance < meshLength && !isClipped))
                {
                    for (int i = 0; i < vertexCount; i++)
                    {
                        Vector3 v = originalVertices[i];
                        float normalizedZ = (v.z - originalMesh.bounds.min.z) / meshLength;
                        float vertexDistance = meshStartDistance + meshLength * normalizedZ;
                        EvaluateByDistance(curvePoints, vertexDistance, totalCurveLength, out Vector3 pointPos, out Vector3 pointTangent, out Vector3 pointUp);
                        Quaternion pointRotation = Quaternion.LookRotation(pointTangent, pointUp);
                        Matrix4x4 pointMatrix = Matrix4x4.TRS(new Vector3(pointPos.x, 0f, pointPos.z), pointRotation, Vector3.one);
                        Vector3 worldPos = pointMatrix.MultiplyPoint3x4(new Vector3((v.x - center.x) * sideMultiplier, v.y - center.y, 0f));
                        deformedVertices[i] = inversePivotMatrix.MultiplyPoint3x4(worldPos);
                        Vector3 worldNormal = pointRotation * originalNormals[i];
                        if (sideMultiplier < 0f)
                        {
                            Vector3 cross = Vector3.Cross(pointUp, pointTangent);
                            worldNormal -= 2f * Vector3.Dot(worldNormal, cross) * cross;
                        }
                        deformedNormals[i] = Quaternion.Inverse(rotation) * worldNormal;
                    }
                }
                else
                {
                    if (totalCurveLength - meshStartDistance < meshLength)
                    {
                        UnityEngine.Object.Destroy(deformedMesh);
                        return null;
                    }
                    for (int i = 0; i < vertexCount; i++)
                    {
                        Vector3 v = originalVertices[i];
                        deformedVertices[i] = new Vector3((v.x - center.x) * sideMultiplier, v.y - center.y, v.z - center.z);
                        Vector3 n = originalNormals[i];
                        deformedNormals[i] = new Vector3(sideMultiplier < 0f ? -n.x : n.x, n.y, n.z);
                    }
                }
                deformedMesh.SetVertices(deformedVertices, 0, vertexCount);
                deformedMesh.SetNormals(deformedNormals, 0, vertexCount);
                if (sideMultiplier < 0f && flippedTriangles != null)
                {
                    deformedMesh.triangles = flippedTriangles;
                }
                deformedMesh.RecalculateBounds();
                return deformedMesh;
            }
            finally
            {
                ArrayPool<Vector3>.Shared.Return(deformedVertices);
                ArrayPool<Vector3>.Shared.Return(deformedNormals);
            }
        }

        // PORTED_RVA: 0x55a72e4
        private static Vector3 GetPointAtDistance(Curve curve, float targetDistance)
        {
            if (targetDistance <= 0f)
            {
                Vector3 p0 = curve.Points[0];
                Vector3 p1 = curve.Points[1];
                Vector3 dir = (p0 - p1).normalized;
                return new Vector3(p0.x, DirectionToRotation(-dir), p0.z);
            }
            if (curve.DistancesSize - 1f <= 0f)
            {
                return Vector3.zero;
            }
            float accumulated = 0f;
            Vector3 lastPos = default;
            Vector3 lastDir = default;
            for (int i = 0; i < curve.DistancesSize - 1f; i++)
            {
                Vector3 p0 = curve.Points[i];
                Vector3 p1 = curve.Points[i + 1];
                float segmentLength = curve.GetDistance(i + 1) - curve.GetDistance(i);
                if (accumulated + segmentLength >= targetDistance)
                {
                    float t = Mathf.Clamp01((targetDistance - accumulated) / segmentLength);
                    Vector3 pos = Vector3.Lerp(p0, p1, t);
                    Vector3 dir = (p1 - pos).normalized;
                    return new Vector3(pos.x, DirectionToRotation(dir), pos.z);
                }
                lastPos = curve.Points[curve.Points.Count - 1];
                lastDir = (lastPos - curve.Points[curve.Points.Count - 2]).normalized;
                accumulated += segmentLength;
            }
            return new Vector3(lastPos.x, DirectionToRotation(lastDir), lastPos.z);
        }

        // PORTED_RVA: 0x55a708c
        private static int GetRandomWeighted(int sum, WeightedConcomitantObject[] weightedObjects)
        {
            int roll = UnityEngine.Random.Range(0, sum);
            int accumulated = 0;
            for (int i = 0; i < weightedObjects.Length; i++)
            {
                accumulated += weightedObjects[i].Weight;
                if (roll < accumulated)
                {
                    return i;
                }
            }
            return 0;
        }

        // PORTED_RVA: 0x55a6e2c
        private static int EstimateTotalCapacity(Curve[] curves, float placementFrequency)
        {
            float totalLength = 0f;
            for (int i = 0; i < curves.Length; i++)
            {
                totalLength += curves[i].Length;
            }
            return Mathf.CeilToInt(totalLength / placementFrequency);
        }

        // PORTED_RVA: 0x55a6dc4
        private static int GetTotalWeight(WeightedConcomitantObject[] weightedObjects)
        {
            int total = 0;
            for (int i = 0; i < weightedObjects.Length; i++)
            {
                total += Mathf.Max(0, weightedObjects[i].Weight);
            }
            return total;
        }

        // PORTED_RVA: 0x55a7108
        private static void EnsurePlacementCapacity(ref PlacementPoint[] points, int requiredCapacity, int currentCount)
        {
            if (requiredCapacity <= points.Length)
            {
                return;
            }
            int newCapacity = Mathf.Max(requiredCapacity, points.Length * 2);
            PlacementPoint[] next = ArrayPool<PlacementPoint>.Shared.Rent(newCapacity);
            Array.Copy(points, next, currentCount);
            ArrayPool<PlacementPoint>.Shared.Return(points);
            points = next;
        }

        // PORTED_RVA: 0x55a8e60
        private static int[] CreateFlippedTriangles(int[] sourceTriangles)
        {
            int[] flipped = new int[sourceTriangles.Length];
            Array.Copy(sourceTriangles, flipped, sourceTriangles.Length);
            for (int i = 0; i < flipped.Length; i += 3)
            {
                int temp = flipped[i + 1];
                flipped[i + 1] = flipped[i];
                flipped[i] = temp;
            }
            return flipped;
        }

        // PORTED_RVA: 0x55a9bc4
        private static float DirectionToRotation(in Vector3 direction)
        {
            return Mathf.Atan2(direction.x, direction.z) * 57.29578f;
        }
    }
}
