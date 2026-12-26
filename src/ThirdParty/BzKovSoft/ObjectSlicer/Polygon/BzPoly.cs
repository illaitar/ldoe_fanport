// PORTED_CLASS: BzKovSoft.ObjectSlicer.Polygon.BzPoly
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.Polygon
{
    public class BzPoly
    {
        private LoopIndex[] _loopPoints;
        private List<int> _newTriangles;
        public List<IndexVector> outerToInnerConnections = new List<IndexVector>();

        // PORTED_RVA: 0x95a5ea0
        // PORTED_RVA: 0x95a5ea8
        public bool Created { get; private set; }

        // PORTED_RVA: 0x95a5eb0
        public BzPoly(BzPolyLoop outer, BzPolyLoop[] inners)
        {
            _loopPoints = CombineLoops(outer, inners);
            _newTriangles = GetTriangles();
            if (_newTriangles.Count != 0)
            {
                Created = true;
            }
        }

        // PORTED_RVA: 0x95a5fb0
        private LoopIndex[] CombineLoops(BzPolyLoop outer, BzPolyLoop[] inners)
        {
            LinkedLoop<LoopIndex> indexCollection = GetIndexCollection(outer);
            LinkedLoop<LoopIndex>[] array = new LinkedLoop<LoopIndex>[inners.Length];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = GetIndexCollection(inners[i]);
            }
            BzPolyLoop[] array2 = new BzPolyLoop[inners.Length + 1];
            array2[0] = outer;
            Array.Copy(inners, 0, array2, 1, inners.Length);
            for (int j = 0; j < array.Length; j++)
            {
                BzPolyLoop bzPolyLoop = inners[j];
                if (bzPolyLoop.Volume >= outer.Volume)
                {
                    continue;
                }
                LinkedLoop<LoopIndex> innerData = array[j];
                if (bzPolyLoop.IsInside(outer) && GetShortestConnection(indexCollection, innerData, array2, out var minOliNode, out var minIliNode))
                {
                    outerToInnerConnections.Add(new IndexVector(minOliNode.value.indexPointer.value, minIliNode.value.indexPointer.value));
                    LinkedLoop<LoopIndex> list = minOliNode.list;
                    list.InsertAfter(minOliNode, minOliNode.value);
                    list.InsertAfter(minOliNode, minIliNode.value);
                    list.InsertAfter(minOliNode, minIliNode, minIliNode.previous);
                }
            }
            LoopIndex[] array3 = new LoopIndex[indexCollection.size];
            LoopNode<LoopIndex> loopNode = indexCollection.first;
            for (int k = 0; k < indexCollection.size; k++)
            {
                array3[k] = loopNode.value;
                loopNode = loopNode.next;
            }
            return array3;
        }

        // PORTED_RVA: 0x95a6898
        private bool GetShortestConnection(LinkedLoop<LoopIndex> outerData, LinkedLoop<LoopIndex> innerData, BzPolyLoop[] allLoops, out LoopNode<LoopIndex> minOliNode, out LoopNode<LoopIndex> minIliNode)
        {
            minOliNode = null;
            minIliNode = null;
            float num = float.MaxValue;
            LoopNode<LoopIndex> loopNode = outerData.first;
            for (int i = 0; i < outerData.size; i++)
            {
                LoopIndex value = loopNode.value;
                LoopNode<LoopIndex> loopNode2 = innerData.first;
                for (int j = 0; j < innerData.size; j++)
                {
                    LoopIndex value2 = loopNode2.value;
                    LoopNode<LoopIndex> next = loopNode2.next;
                    float sqrMagnitude = (value2.vector2d - value.vector2d).sqrMagnitude;
                    if (sqrMagnitude < num && !HaveLineSegmentsIntersection(allLoops, value, value2))
                    {
                        LoopIndex value3 = loopNode.previous.value;
                        LoopIndex value4 = loopNode.next.value;
                        float num2 = Mathf.Atan2(value3.vector2d.y - value.vector2d.y, value3.vector2d.x - value.vector2d.x);
                        float num3 = Mathf.Atan2(value2.vector2d.y - value.vector2d.y, value2.vector2d.x - value.vector2d.x);
                        float num4 = Mathf.Atan2(value4.vector2d.y - value.vector2d.y, value4.vector2d.x - value.vector2d.x);
                        if (num3 < num2)
                        {
                            num3 += (float)Math.PI * 2f;
                        }
                        if (num4 < num2)
                        {
                            num4 += (float)Math.PI * 2f;
                        }
                        if (num3 > num2 && num3 < num4)
                        {
                            minOliNode = loopNode;
                            minIliNode = loopNode2;
                            num = sqrMagnitude;
                        }
                    }
                    loopNode2 = next;
                }
                loopNode = loopNode.next;
            }
            return minOliNode != null;
        }

        // PORTED_RVA: 0x95a65f0
        private static LinkedLoop<LoopIndex> GetIndexCollection(BzPolyLoop loop)
        {
            LinkedLoop<LoopIndex> linkedLoop = new LinkedLoop<LoopIndex>();
            LoopNode<int> loopNode = loop.edgeLoop.first;
            for (int i = 0; i < loop.edgeLoop.size; i++)
            {
                LoopIndex value = new LoopIndex(loop, loopNode, loop.polyVertices2D[i]);
                linkedLoop.AddLast(value);
                loopNode = loopNode.next;
            }
            return linkedLoop;
        }

        // PORTED_RVA: 0x95a6c9c
        private static bool HaveLineSegmentsIntersection(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2)
        {
            float num = (a2.x - a1.x) * (b2.y - b1.y) - (a2.y - a1.y) * (b2.x - b1.x);
            if (num == 0f)
            {
                return false;
            }
            float num2 = ((a2.y - a1.y) * (b1.x - a1.x) - (a2.x - a1.x) * (b1.y - a1.y)) / num;
            if (num2 > 1f || num2 < 0f)
            {
                return false;
            }
            float num3 = ((b1.x - a1.x) * (b2.y - b1.y) - (b1.y - a1.y) * (b2.x - b1.x)) / num;
            if (num3 >= 0f && num3 <= 1f)
            {
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x95a6ab0
        private static bool HaveLineSegmentsIntersection(BzPolyLoop[] loops, LoopIndex l1, LoopIndex l2)
        {
            int value = l1.indexPointer.value;
            int value2 = l2.indexPointer.value;
            Vector2 vector2d = l1.vector2d;
            Vector2 vector2d2 = l2.vector2d;
            for (int i = 0; i < loops.Length; i++)
            {
                BzPolyLoop bzPolyLoop = loops[i];
                int size = bzPolyLoop.edgeLoop.size;
                LoopNode<int> loopNode = bzPolyLoop.edgeLoop.first;
                Vector2 b = bzPolyLoop.polyVertices2D[size - 1];
                int num = loopNode.previous.value;
                for (int j = 0; j < size; j++)
                {
                    int value3 = loopNode.value;
                    Vector2 vector = bzPolyLoop.polyVertices2D[j];
                    loopNode = loopNode.next;
                    if (value3 != value2 && num != value && num != value2 && value3 != value && HaveLineSegmentsIntersection(vector2d, vector2d2, b, vector))
                    {
                        return true;
                    }
                    b = vector;
                    num = value3;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x95a639c
        private List<int> GetTriangles()
        {
            if (_loopPoints.Length < 3)
            {
                return new List<int>();
            }
            List<int> list = new List<int>((_loopPoints.Length - 2) * 3);
            LinkedLoop<int> linkedLoop = new LinkedLoop<int>();
            for (int i = 0; i < _loopPoints.Length; i++)
            {
                linkedLoop.AddLast(i);
            }
            while (linkedLoop.size >= 3)
            {
                float num = float.MaxValue;
                LoopNode<int> loopNode = null;
                int i2 = 0;
                int i3 = 0;
                LoopNode<int> loopNode2 = linkedLoop.first;
                for (int j = 0; j < linkedLoop.size; j++)
                {
                    LoopNode<int> next = loopNode2.next;
                    LoopNode<int> next2 = next.next;
                    int value = loopNode2.value;
                    int value2 = next.value;
                    int value3 = next2.value;
                    float distance = GetDistance(value, value3);
                    if (distance < num && IsAllowedToCreateTriangle(linkedLoop, value, value2, value3))
                    {
                        loopNode = next;
                        num = distance;
                        i2 = value;
                        i3 = value3;
                    }
                    loopNode2 = next;
                }
                if (loopNode == null)
                {
                    break;
                }
                loopNode.Remove();
                CreateTriangle(list, i2, loopNode.value, i3);
            }
            return list;
        }

        // PORTED_RVA: 0x95a6d1c
        private float GetDistance(int i1, int i2)
        {
            return (_loopPoints[i2].vector2d - _loopPoints[i1].vector2d).sqrMagnitude;
        }

        // PORTED_RVA: 0x95a6ff4
        private static void CreateTriangle(List<int> triangles, int i1, int i2, int i3)
        {
            triangles.Add(i1);
            triangles.Add(i2);
            triangles.Add(i3);
        }

        // PORTED_RVA: 0x95a6d78
        private bool IsAllowedToCreateTriangle(LinkedLoop<int> linkList, int i1, int i2, int i3)
        {
            LoopIndex loopIndex = _loopPoints[i1];
            LoopIndex loopIndex2 = _loopPoints[i2];
            LoopIndex loopIndex3 = _loopPoints[i3];
            Vector2 v = loopIndex.vector2d;
            Vector2 v2 = loopIndex2.vector2d;
            Vector2 v3 = loopIndex3.vector2d;
            if ((v.y - v2.y) * (v3.x - v2.x) - (v.x - v2.x) * (v3.y - v2.y) >= 0f)
            {
                return false;
            }
            int value = loopIndex.indexPointer.value;
            int value2 = loopIndex2.indexPointer.value;
            int value3 = loopIndex3.indexPointer.value;
            LoopNode<int> loopNode = linkList.first;
            _ = _loopPoints[loopNode.previous.value];
            for (int i = 0; i < linkList.size; i++)
            {
                LoopIndex loopIndex4 = _loopPoints[loopNode.value];
                int value4 = loopIndex4.indexPointer.value;
                loopNode = loopNode.next;
                if (value4 == value2 || value4 == value || value4 == value3)
                {
                    continue;
                }
                Vector2 pt = loopIndex4.vector2d;
                if (!((pt - v3).sqrMagnitude < 1E-10f) && !((pt - v).sqrMagnitude < 1E-10f) && !((pt - v2).sqrMagnitude < 1E-10f) && PointInTriangle(ref pt, ref v, ref v2, ref v3))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x95a716c
        private static bool PointInTriangle(ref Vector2 pt, ref Vector2 v1, ref Vector2 v2, ref Vector2 v3)
        {
            float num = (v2.x - v1.x) * (pt.y - v1.y) - (v2.y - v1.y) * (pt.x - v1.x);
            float num2 = (pt.y - v2.y) * (v3.x - v2.x) - (pt.x - v2.x) * (v3.y - v2.y);
            float num3 = (v1.x - v3.x) * (pt.y - v3.y) - (pt.x - v3.x) * (v1.y - v3.y);
            if (num2 <= 0f && num <= 0f)
            {
                return num3 <= 0f;
            }
            return false;
        }

        // PORTED_RVA: 0x95a71e8
        public PolyMeshData GetMeshData()
        {
            if (!Created)
            {
                throw new InvalidOperationException("You cannot get mesh if Created == False");
            }
            OptimizeData(out var newLoopIndexers, out var triangles);
            PolyMeshData polyMeshData = new PolyMeshData();
            polyMeshData.triangles = triangles;
            polyMeshData.vertices = new Vector3[newLoopIndexers.Length];
            for (int i = 0; i < newLoopIndexers.Length; i++)
            {
                LoopIndex loopIndex = newLoopIndexers[i];
                polyMeshData.vertices[i] = loopIndex.loop.meshData.Vertices[loopIndex.indexPointer.value];
            }
            polyMeshData.normals = new Vector3[newLoopIndexers.Length];
            for (int j = 0; j < polyMeshData.triangles.Length; j += 3)
            {
                int num = polyMeshData.triangles[j];
                int num2 = polyMeshData.triangles[j + 1];
                int num3 = polyMeshData.triangles[j + 2];
                Vector3 vector = polyMeshData.vertices[num];
                Vector3 vector2 = polyMeshData.vertices[num2];
                Vector3 vector3 = polyMeshData.vertices[num3];
                Vector3 vector4 = vector3 - vector;
                Vector3 vector5 = vector2 - vector;
                Vector3 vector6 = vector4 * (1f / Mathf.Sqrt(vector4.sqrMagnitude));
                Vector3 vector7 = vector5 * (1f / Mathf.Sqrt(vector5.sqrMagnitude));
                Vector3 vector8 = Vector3.Cross(vector7, vector6);
                vector8 *= 1f / Mathf.Sqrt(vector8.sqrMagnitude);
                polyMeshData.normals[num] += vector8;
                polyMeshData.normals[num2] += vector8;
                polyMeshData.normals[num3] += vector8;
            }
            for (int k = 0; k < polyMeshData.normals.Length; k++)
            {
                Vector3 vector9 = polyMeshData.normals[k];
                polyMeshData.normals[k] = vector9 * (1f / Mathf.Sqrt(vector9.sqrMagnitude));
            }
            Vector2 vector10 = newLoopIndexers[0].vector2d;
            Vector2 vector11 = vector10;
            for (int l = 1; l < newLoopIndexers.Length; l++)
            {
                Vector2 vector2d = newLoopIndexers[l].vector2d;
                if (vector2d.x < vector10.x)
                {
                    vector10.x = vector2d.x;
                }
                if (vector2d.y < vector10.y)
                {
                    vector10.y = vector2d.y;
                }
                if (vector2d.x > vector11.x)
                {
                    vector11.x = vector2d.x;
                }
                if (vector2d.y > vector11.y)
                {
                    vector11.y = vector2d.y;
                }
            }
            float num4 = vector11.x - vector10.x;
            float num5 = vector11.y - vector10.y;
            float num6 = ((num4 > num5) ? num4 : num5);
            polyMeshData.uv = new Vector2[newLoopIndexers.Length];
            for (int m = 0; m < newLoopIndexers.Length; m++)
            {
                Vector2 vector2d2 = newLoopIndexers[m].vector2d;
                polyMeshData.uv[m] = new Vector2((vector2d2.x - (vector10.x + (num4 - num6) * 0.5f)) / num6, (vector2d2.y - (vector10.y + (num5 - num6) * 0.5f)) / num6);
            }
            if (newLoopIndexers[0].loop.meshData.TangentsExists)
            {
                Vector3[] array = new Vector3[newLoopIndexers.Length];
                Vector3[] array2 = new Vector3[newLoopIndexers.Length];
                for (int n = 0; n < triangles.Length; n += 3)
                {
                    int num7 = triangles[n];
                    int num8 = triangles[n + 1];
                    int num9 = triangles[n + 2];
                    Vector3 vector12 = polyMeshData.vertices[num7];
                    Vector3 vector13 = polyMeshData.vertices[num8];
                    Vector3 vector14 = polyMeshData.vertices[num9];
                    Vector2 vector15 = polyMeshData.uv[num7];
                    Vector2 vector16 = polyMeshData.uv[num8];
                    Vector2 vector17 = polyMeshData.uv[num9];
                    float num10 = vector13.x - vector12.x;
                    float num11 = vector14.x - vector12.x;
                    float num12 = vector13.y - vector12.y;
                    float num13 = vector14.y - vector12.y;
                    float num14 = vector13.z - vector12.z;
                    float num15 = vector14.z - vector12.z;
                    float num16 = vector16.x - vector15.x;
                    float num17 = vector17.x - vector15.x;
                    float num18 = vector16.y - vector15.y;
                    float num19 = vector17.y - vector15.y;
                    float num20 = 1f / (num16 * num19 - num17 * num18);
                    Vector3 vector18 = new Vector3((num19 * num10 - num18 * num11) * num20, (num19 * num12 - num18 * num13) * num20, (num19 * num14 - num18 * num15) * num20);
                    Vector3 vector19 = new Vector3((num17 * num10 - num16 * num11) * num20, (num17 * num12 - num16 * num13) * num20, (num17 * num14 - num16 * num15) * num20);
                    array[num7] += vector18;
                    array[num8] += vector18;
                    array[num9] += vector18;
                    array2[num7] += vector19;
                    array2[num8] += vector19;
                    array2[num9] += vector19;
                }
                polyMeshData.tangents = new Vector4[newLoopIndexers.Length];
                for (int num21 = 0; num21 < newLoopIndexers.Length; num21++)
                {
                    Vector3 lhs = polyMeshData.normals[num21];
                    Vector3 rhs = array[num21];
                    float w = ((!(Vector3.Dot(Vector3.Cross(lhs, rhs), array2[num21]) < 0f)) ? 1f : (-1f));
                    Vector3 vector20 = rhs - lhs * Vector3.Dot(lhs, rhs);
                    vector20 *= 1f / Mathf.Sqrt(vector20.sqrMagnitude);
                    polyMeshData.tangents[num21] = new Vector4(vector20.x, vector20.y, vector20.z, w);
                }
            }
            else
            {
                polyMeshData.tangents = new Vector4[0];
            }
            if (newLoopIndexers[0].loop.meshData.BoneWeightsExists)
            {
                polyMeshData.boneWeights = new BoneWeight[newLoopIndexers.Length];
                BoneWeight boneWeight = default(BoneWeight);
                bool flag = false;
                for (int num22 = 0; num22 < newLoopIndexers.Length; num22++)
                {
                    LoopIndex loopIndex2 = newLoopIndexers[num22];
                    int value = loopIndex2.indexPointer.value;
                    BzMeshData meshData = loopIndex2.loop.meshData;
                    if (meshData.BoneWeightsExists)
                    {
                        boneWeight = meshData.BoneWeights[value];
                    }
                    else
                    {
                        flag = true;
                    }
                    polyMeshData.boneWeights[num22] = boneWeight;
                }
                if (flag)
                {
                    Debug.LogError("BoneWaight not exists for some vertices of the model");
                }
            }
            else
            {
                polyMeshData.boneWeights = new BoneWeight[0];
            }
            return polyMeshData;
        }

        // PORTED_RVA: 0x95a7d7c
        private void OptimizeData(out LoopIndex[] newLoopIndexers, out int[] triangles)
        {
            bool[] array = new bool[_loopPoints.Length];
            int count = _newTriangles.Count;
            for (int i = 0; i < count; i++)
            {
                int num = _newTriangles[i];
                int value = _loopPoints[num].indexPointer.value;
                for (int j = i + 1; j < count; j++)
                {
                    int num2 = _newTriangles[j];
                    int value2 = _loopPoints[num2].indexPointer.value;
                    if (num != num2 && value == value2)
                    {
                        _newTriangles[j] = num;
                    }
                }
            }
            for (int k = 0; k < count; k++)
            {
                array[_newTriangles[k]] = true;
            }
            int num3 = 0;
            for (int l = 0; l < array.Length; l++)
            {
                if (array[l])
                {
                    num3++;
                }
            }
            int[] array2 = new int[_loopPoints.Length];
            newLoopIndexers = new LoopIndex[num3];
            int num4 = 0;
            for (int m = 0; m < _loopPoints.Length; m++)
            {
                if (array[m])
                {
                    array2[m] = num4;
                    newLoopIndexers[num4] = _loopPoints[m];
                    num4++;
                }
                else
                {
                    array2[m] = -1;
                }
            }
            triangles = new int[count];
            for (int n = 0; n < triangles.Length; n++)
            {
                triangles[n] = array2[_newTriangles[n]];
            }
        }
    }
}
