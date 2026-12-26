// PORTED_CLASS: BzKovSoft.ObjectSlicer.MeshTriangleOptimizer
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public static class MeshTriangleOptimizer
    {
        private const float MinPointDistanceSqr = 1E-05f;
        private const float MinPointAngle = 1E-06f;

        // PORTED_RVA: 0x959fda0
        // PORTED_RVA: 0x95a08b0
        // PORTED_RVA: 0x95a0d28
        // PORTED_RVA: 0x95a0d3c
        public static void OptimizeEdgeTriangles(BzMeshDataEditor meshDataEditor, BzMeshData meshData, List<BzTriangle> bzTriangles)
        {
            LinkedList<LinkedLoop<int>> edgeLoopsByIndex = meshDataEditor.GetEdgeLoopsByIndex();
            bool[] array = new bool[bzTriangles.Count];
            List<int> list = new List<int>(64);
            LinkedListNode<LinkedLoop<int>> linkedListNode = edgeLoopsByIndex.First;
            while (linkedListNode != null)
            {
                LinkedLoop<int> value = linkedListNode.Value;
                linkedListNode = linkedListNode.Next;
                int num = value.size;
                if (num < 3)
                {
                    continue;
                }
                LoopNode<int> loopNode = value.first;
                while (value.size >= 3)
                {
                    LoopNode<int> next = loopNode.next;
                    int value2 = loopNode.value;
                    int value3 = next.value;
                    int value4 = next.next.value;
                    Vector3 vector = meshData.Vertices[value3] - meshData.Vertices[value2];
                    Vector3 vector2 = meshData.Vertices[value4] - meshData.Vertices[value3];
                    float sqrMagnitude = vector.sqrMagnitude;
                    float sqrMagnitude2 = vector2.sqrMagnitude;
                    float num2 = Vector3.Angle(vector.normalized, vector2.normalized);
                    if ((sqrMagnitude < MinPointDistanceSqr || sqrMagnitude2 < MinPointDistanceSqr || num2 < MinPointAngle) && RemoveRedundantIndex(value4, value3, value2, bzTriangles, array))
                    {
                        next.Remove();
                        list.Add(value3);
                        continue;
                    }
                    if (num < 2)
                    {
                        break;
                    }
                    num--;
                    loopNode = next;
                }
            }
            foreach (int index in list)
            {
                IndexVector[] array2 = meshDataEditor.CapEdges.Where((IndexVector _) => _.To == index).ToArray();
                IndexVector[] array3 = meshDataEditor.CapEdges.Where((IndexVector _) => _.From == index).ToArray();
                if (array3.Length == 1 && array2.Length == 1)
                {
                    IndexVector item = array2[0];
                    IndexVector item2 = array3[0];
                    meshDataEditor.CapEdges.Remove(item);
                    meshDataEditor.CapEdges.Remove(item2);
                    meshDataEditor.CapEdges.Add(new IndexVector(item.From, item2.To));
                }
            }
            int num3 = 0;
            for (int i = 0; i < bzTriangles.Count; i++)
            {
                if (!array[i])
                {
                    bzTriangles[num3] = bzTriangles[i];
                    num3++;
                }
            }
            bzTriangles.RemoveRange(num3, bzTriangles.Count - num3);
        }

        // PORTED_RVA: 0x95a064c
        private static bool RemoveRedundantIndex(int indexLeft, int indexMiddle, int indexRight, List<BzTriangle> bzTriangles, bool[] trToDelete)
        {
            int num = -1;
            int num2 = -1;
            int num3 = -1;
            int num4 = -1;
            int num5 = -1;
            int num6 = -1;
            for (int i = 0; i < bzTriangles.Count; i++)
            {
                BzTriangle bzTriangle = bzTriangles[i];
                if (trToDelete[i] || (bzTriangle.i1 != indexMiddle && bzTriangle.i2 != indexMiddle && bzTriangle.i3 != indexMiddle))
                {
                    continue;
                }
                if (bzTriangle.i1 == indexRight || bzTriangle.i2 == indexRight || bzTriangle.i3 == indexRight)
                {
                    if (bzTriangle.side)
                    {
                        if (num2 != -1)
                        {
                            return false;
                        }
                        num2 = i;
                    }
                    else
                    {
                        if (num4 != -1)
                        {
                            return false;
                        }
                        num4 = i;
                    }
                }
                else if (bzTriangle.i1 == indexLeft || bzTriangle.i2 == indexLeft || bzTriangle.i3 == indexLeft)
                {
                    if (bzTriangle.side)
                    {
                        if (num != -1)
                        {
                            return false;
                        }
                        num = i;
                    }
                    else
                    {
                        if (num3 != -1)
                        {
                            return false;
                        }
                        num3 = i;
                    }
                }
                else if (bzTriangle.side)
                {
                    if (num5 != -1)
                    {
                        return false;
                    }
                    num5 = i;
                }
                else
                {
                    if (num6 != -1)
                    {
                        return false;
                    }
                    num6 = i;
                }
            }
            if (num == -1 || num2 == -1 || num3 == -1 || num4 == -1)
            {
                return false;
            }
            RemoveRedundantIndex(indexLeft, indexMiddle, indexRight, bzTriangles, trToDelete, num4, num3, num6);
            RemoveRedundantIndex(indexRight, indexMiddle, indexLeft, bzTriangles, trToDelete, num, num2, num5);
            return true;
        }

        // PORTED_RVA: 0x95a08b8
        private static void RemoveRedundantIndex(int indexLeft, int indexMiddle, int indexRight, List<BzTriangle> bzTriangles, bool[] trToDelete, int trIndexRight, int trIndexLeft, int trInnerIndex)
        {
            BzTriangle bzTriangle = bzTriangles[trIndexRight];
            BzTriangle bzTriangle2 = bzTriangles[trIndexLeft];
            GetIndexesOrdered(bzTriangle, indexMiddle, out var _, out var i3, out var v2, out var v3);
            GetIndexesOrdered(bzTriangle2, indexMiddle, out var i4, out var _, out var v4, out var v5);
            if (i4 == i3)
            {
                bzTriangles[trIndexLeft] = new BzTriangle(i4, indexLeft, indexRight, v4, v5, v2, bzTriangle2.subMeshIndex, bzTriangle2.side);
                trToDelete[trIndexRight] = true;
                return;
            }
            bzTriangles[trIndexLeft] = new BzTriangle(i4, indexLeft, indexRight, v4, v5, v2, bzTriangle2.subMeshIndex, bzTriangle2.side);
            bzTriangles[trIndexRight] = new BzTriangle(i4, indexRight, i3, v4, v2, v3, bzTriangle.subMeshIndex, bzTriangle.side);
            if (trInnerIndex != -1)
            {
                trToDelete[trInnerIndex] = true;
            }
        }

        // PORTED_RVA: 0x95a0bf4
        private static bool GetIndexesOrdered(BzTriangle tr, int i1, out int i2, out int i3, out Vector3 v2, out Vector3 v3)
        {
            if (tr.i1 == i1)
            {
                i2 = tr.i2;
                i3 = tr.i3;
                v2 = tr.v2;
                v3 = tr.v3;
                return true;
            }
            if (tr.i2 == i1)
            {
                i2 = tr.i3;
                i3 = tr.i1;
                v2 = tr.v3;
                v3 = tr.v1;
                return true;
            }
            if (tr.i3 == i1)
            {
                i2 = tr.i1;
                i3 = tr.i2;
                v2 = tr.v1;
                v3 = tr.v2;
                return true;
            }
            i2 = -1;
            i3 = -2;
            v2 = Vector3.zero;
            v3 = Vector3.zero;
            return false;
        }
    }
}
