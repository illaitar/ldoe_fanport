// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzMeshDataEditor
using System;
using System.Collections.Generic;
using System.Linq;
using BzKovSoft.ObjectSlicer.Polygon;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class BzMeshDataEditor
    {
        private const float MinPointDistanceSqr = 1E-05f;
        public List<IndexVector> CapEdges = new List<IndexVector>();
        private readonly IBzSliceAdapter _adapter;
        private readonly bool _skipIfNotClosed;
        private readonly BzMeshData _meshData;
        private readonly Plane _plane;
        private readonly Dictionary<IndexVector, int> _chashedOuterLines;

        // PORTED_RVA: 0x9594eb8
        public BzMeshDataEditor(BzMeshData meshData, Plane plane, IBzSliceAdapter adapter, bool skipIfNotClosed)
        {
            _meshData = meshData;
            _adapter = adapter;
            _skipIfNotClosed = skipIfNotClosed;
            _plane = plane;
            _chashedOuterLines = new Dictionary<IndexVector, int>();
        }

        // PORTED_RVA: 0x9594ff8
        public void DivideByPlane(int i1, int i2, int i3, List<BzTriangle> triangles, int subMeshIndex, bool side1, bool side2, bool side3)
        {
            if (!side1 && side2 && side3)
            {
                DivideTriangle(i1, i2, i3, triangles, subMeshIndex, true);
            }
            else if (side1 && !side2 && side3)
            {
                DivideTriangle(i2, i3, i1, triangles, subMeshIndex, true);
            }
            else if (side1 && side2 && !side3)
            {
                DivideTriangle(i3, i1, i2, triangles, subMeshIndex, true);
            }
            else if (side1 && !side2 && !side3)
            {
                DivideTriangle(i1, i2, i3, triangles, subMeshIndex, false);
            }
            else if (!side1 && side2 && !side3)
            {
                DivideTriangle(i2, i3, i1, triangles, subMeshIndex, false);
            }
            else if (!side1 && !side2 && side3)
            {
                DivideTriangle(i3, i1, i2, triangles, subMeshIndex, false);
            }
            else
            {
                throw new InvalidOperationException();
            }
        }

        // PORTED_RVA: 0x9596104
        // PORTED_RVA: 0x9598acc
        // PORTED_RVA: 0x9598b34
        // PORTED_RVA: 0x9598b3c
        private int GetIndexFor(int from, int to)
        {
            IndexVector key = new IndexVector(from, to);
            if (_chashedOuterLines.TryGetValue(key, out int index))
            {
                return index;
            }
            Vector3 vFrom = _adapter.GetWorldPos(_meshData, from);
            Vector3 vTo = _adapter.GetWorldPos(_meshData, to);
            float ratio = CalcGetRatio(vFrom, vTo, out Vector3 enter);
            if ((enter - vFrom).sqrMagnitude < float.Epsilon)
            {
                return from;
            }
            if ((enter - vTo).sqrMagnitude < float.Epsilon)
            {
                return to;
            }
            index = _meshData.Vertices.Count;
            _chashedOuterLines.Add(key, index);
            _meshData.Vertices.Add(Vector3.Lerp(_meshData.Vertices[from], _meshData.Vertices[to], ratio));
            _meshData.WorldVertices.Add(Vector3.Lerp(vFrom, vTo, ratio));
            if (_meshData.NormalsExists)
            {
                _meshData.Normals.Add(Vector3.Slerp(_meshData.Normals[from], _meshData.Normals[to], ratio));
            }
            if (_meshData.ColorsExists)
            {
                _meshData.Colors.Add(Color.Lerp(_meshData.Colors[from], _meshData.Colors[to], ratio));
            }
            if (_meshData.Colors32Exists)
            {
                _meshData.Colors32.Add(Color32.Lerp(_meshData.Colors32[from], _meshData.Colors32[to], ratio));
            }
            if (_meshData.UVExists)
            {
                AddValue(_meshData.UV, from, to, ratio);
            }
            if (_meshData.UV2Exists)
            {
                AddValue(_meshData.UV2, from, to, ratio);
            }
            if (_meshData.UV3Exists)
            {
                AddValue(_meshData.UV3, from, to, ratio);
            }
            if (_meshData.UV4Exists)
            {
                AddValue(_meshData.UV4, from, to, ratio);
            }
            if (_meshData.TangentsExists)
            {
                _meshData.Tangents.Add(Vector4.Lerp(_meshData.Tangents[from], _meshData.Tangents[to], ratio));
            }
            if (_meshData.BoneWeightsExists)
            {
                BoneWeight bw1 = _meshData.BoneWeights[from];
                BoneWeight bw2 = _meshData.BoneWeights[to];
                Dictionary<int, float> weights = new Dictionary<int, float>(8);
                float ratioInv = 1f - ratio;
                weights.TryGetValue(bw1.boneIndex0, out float w);
                weights[bw1.boneIndex0] = w + bw1.weight0 * ratio;
                weights.TryGetValue(bw1.boneIndex1, out w);
                weights[bw1.boneIndex1] = w + bw1.weight1 * ratio;
                weights.TryGetValue(bw1.boneIndex2, out w);
                weights[bw1.boneIndex2] = w + bw1.weight2 * ratio;
                weights.TryGetValue(bw1.boneIndex3, out w);
                weights[bw1.boneIndex3] = w + bw1.weight3 * ratio;
                weights.TryGetValue(bw2.boneIndex0, out w);
                weights[bw2.boneIndex0] = w + bw2.weight0 * ratioInv;
                weights.TryGetValue(bw2.boneIndex1, out w);
                weights[bw2.boneIndex1] = w + bw2.weight1 * ratioInv;
                weights.TryGetValue(bw2.boneIndex2, out w);
                weights[bw2.boneIndex2] = w + bw2.weight2 * ratioInv;
                weights.TryGetValue(bw2.boneIndex3, out w);
                weights[bw2.boneIndex3] = w + bw2.weight3 * ratioInv;
                KeyValuePair<int, float>[] top = weights.OrderByDescending(v => v.Value).Take(4).ToArray();
                KeyValuePair<int, float>[] padded = new KeyValuePair<int, float>[4];
                Array.Copy(top, padded, top.Length);
                float total = padded[0].Value + padded[1].Value + padded[2].Value + padded[3].Value;
                BoneWeight newBw = default(BoneWeight);
                if (top.Length > 0)
                {
                    float invTotal = 1f / total;
                    newBw.boneIndex0 = top[0].Key;
                    newBw.weight0 = top[0].Value * invTotal;
                    if (top.Length > 1)
                    {
                        newBw.boneIndex1 = top[1].Key;
                        newBw.weight1 = top[1].Value * invTotal;
                        if (top.Length > 2)
                        {
                            newBw.boneIndex2 = top[2].Key;
                            newBw.weight2 = top[2].Value * invTotal;
                            if (top.Length > 3)
                            {
                                newBw.boneIndex3 = top[3].Key;
                                newBw.weight3 = top[3].Value * invTotal;
                            }
                        }
                    }
                }
                _meshData.BoneWeights.Add(newBw);
            }
            return index;
        }

        // PORTED_RVA: 0x9597314
        private static void AddValue(List<Vector2> vectors, int from, int to, float ratioL)
        {
            Vector2 v = Vector2.Lerp(vectors[from], vectors[to], ratioL);
            vectors.Add(v);
        }

        // PORTED_RVA: 0x9595100
        public List<PolyMeshData> CapSlice(Material capMaterial)
        {
            List<LinkedLoop<int>> edgeLoops = GetEdgeLoops();
            List<BzPolyLoop> outerLoops = new List<BzPolyLoop>(edgeLoops.Count);
            List<BzPolyLoop> innerLoops = new List<BzPolyLoop>(edgeLoops.Count);
            foreach (LinkedLoop<int> edgeLoop in edgeLoops)
            {
                BzPolyLoop polyLoop = new BzPolyLoop(_meshData, edgeLoop, _plane.normal, _adapter);
                if (!polyLoop.Created)
                {
                    continue;
                }
                if (polyLoop.OuterLoop)
                {
                    outerLoops.Add(polyLoop);
                }
                else
                {
                    innerLoops.Add(polyLoop);
                }
            }
            List<PolyMeshData> meshes = new List<PolyMeshData>(outerLoops.Count);
            BzPolyLoop[] innerArray = innerLoops.ToArray();
            for (int i = 0; i < outerLoops.Count; i++)
            {
                BzPoly poly = new BzPoly(outerLoops[i], innerArray);
                if (poly.Created)
                {
                    meshes.Add(poly.GetMeshData());
                }
            }
            if (meshes.Count == 0)
            {
                return meshes;
            }
            List<BzTriangle> newTriangles = GetNewTriangles(meshes, _meshData.SubMeshCount);
            _meshData.SubMeshCount++;
            _meshData.Triangles.AddRange(newTriangles);
            if (_meshData.MaterialsExists)
            {
                Material[] newMaterials = new Material[_meshData.Materials.Length + 1];
                for (int i = 0; i < _meshData.Materials.Length; i++)
                {
                    newMaterials[i] = _meshData.Materials[i];
                }
                newMaterials[_meshData.Materials.Length] = capMaterial;
                _meshData.Materials = newMaterials;
            }
            return meshes;
        }

        // PORTED_RVA: 0x959744c
        public List<LinkedLoop<int>> GetEdgeLoops()
        {
            LinkedList<LinkedLoop<int>> edgeLoops = GetEdgeLoopsByIndex();
            EdgeLoops_JoinBySameValue(edgeLoops);
            List<LinkedLoop<int>> result = new List<LinkedLoop<int>>(edgeLoops.Count);
            LinkedListNode<LinkedLoop<int>> node = edgeLoops.First;
            while (node != null)
            {
                LinkedLoop<int> loop = node.Value;
                node = node.Next;
                Vector3 firstV = _meshData.Vertices[loop.first.value];
                Vector3 lastV = _meshData.Vertices[loop.last.value];
                float sqrDist = (firstV - lastV).sqrMagnitude;
                if (_skipIfNotClosed && sqrDist < MinPointDistanceSqr)
                {
                    continue;
                }
                if (sqrDist < MinPointDistanceSqr)
                {
                    loop.first.Remove();
                }
                int count = loop.size;
                if (count == 0)
                {
                    continue;
                }
                LoopNode<int> item = loop.first;
                Vector3 prev = lastV;
                for (int i = 0; i < count; i++)
                {
                    LoopNode<int> next = item.next;
                    Vector3 cur = _meshData.Vertices[item.value];
                    if (prev == cur)
                    {
                        item.Remove();
                    }
                    else
                    {
                        prev = cur;
                    }
                    item = next;
                }
                if (loop.size >= 3)
                {
                    result.Add(loop);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x9597ab0
        public void EdgeLoops_JoinBySameValue(LinkedList<LinkedLoop<int>> edgeLoops)
        {
            LinkedListNode<LinkedLoop<int>> node1 = edgeLoops.First;
            while (node1 != null)
            {
                while (true)
                {
                    LinkedLoop<int> loop1 = node1.Value;
                    Vector3 v1First = _meshData.Vertices[loop1.first.value];
                    Vector3 v1Last = _meshData.Vertices[loop1.last.value];
                    LinkedListNode<LinkedLoop<int>> node2 = node1.Next;
                    bool merged = false;
                    while (node2 != null)
                    {
                        LinkedLoop<int> loop2 = node2.Value;
                        Vector3 v2First = _meshData.Vertices[loop2.first.value];
                        Vector3 v2Last = _meshData.Vertices[loop2.last.value];
                        if ((v1Last - v2First).sqrMagnitude < MinPointDistanceSqr)
                        {
                            loop2.first.Remove();
                            LinkedLoop<int> combined = LinkedLoop.ConcatList(loop1, loop2);
                            edgeLoops.Remove(node2);
                            node1.Value = combined;
                            merged = true;
                            break;
                        }
                        if ((v1First - v2Last).sqrMagnitude < MinPointDistanceSqr)
                        {
                            loop1.first.Remove();
                            LinkedLoop<int> combined = LinkedLoop.ConcatList(loop2, loop1);
                            edgeLoops.Remove(node2);
                            node1.Value = combined;
                            merged = true;
                            break;
                        }
                        node2 = node2.Next;
                    }
                    if (!merged)
                    {
                        break;
                    }
                }
                node1 = node1.Next;
            }
        }

        // PORTED_RVA: 0x95978c0
        public LinkedList<LinkedLoop<int>> GetEdgeLoopsByIndex()
        {
            LinkedList<LinkedLoop<int>> loops = new LinkedList<LinkedLoop<int>>();
            LinkedLoop<IndexVector> edges = new LinkedLoop<IndexVector>(CapEdges);
            while (edges.size != 0)
            {
                LinkedLoop<int> loop = new LinkedLoop<int>();
                loops.AddLast(loop);
                LoopNode<IndexVector> firstNode = edges.first;
                IndexVector firstEdge = firstNode.value;
                firstNode.Remove();
                loop.AddLast(firstEdge.From);
                loop.AddLast(firstEdge.To);
                int remaining = edges.size;
                LoopNode<IndexVector> node = edges.first;
                while (remaining != 0)
                {
                    LoopNode<IndexVector> next = node.next;
                    if (TryAttachEdgeToList(node.value, loop))
                    {
                        node.Remove();
                        remaining = edges.size;
                    }
                    else
                    {
                        remaining--;
                    }
                    node = next;
                }
            }
            return loops;
        }

        // PORTED_RVA: 0x9597d8c
        private static bool TryAttachEdgeToList(IndexVector segment, LinkedLoop<int> toList)
        {
            if (toList.first.value == segment.To)
            {
                toList.AddFirst(segment.From);
                return true;
            }
            if (toList.last.value == segment.From)
            {
                toList.AddLast(segment.To);
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x9597778
        private List<BzTriangle> GetNewTriangles(List<PolyMeshData> meshes, int newSubMeshIndex)
        {
            int capacity = 0;
            for (int i = 0; i < meshes.Count; i++)
            {
                capacity += (meshes[i].triangles.Length / 3) * 2;
            }
            List<BzTriangle> triangles = new List<BzTriangle>(capacity);
            GeneratePolyTriangles(meshes, newSubMeshIndex, triangles, false);
            GeneratePolyTriangles(meshes, newSubMeshIndex, triangles, true);
            return triangles;
        }

        // PORTED_RVA: 0x9597e44
        private void GeneratePolyTriangles(List<PolyMeshData> meshes, int newSubMeshIndex, List<BzTriangle> triangles, bool side)
        {
            for (int i = 0; i < meshes.Count; i++)
            {
                int offset = _meshData.Vertices.Count;
                PolyMeshData polyMesh = meshes[i];
                for (int j = 0; j < polyMesh.vertices.Length; j++)
                {
                    Vector3 vertex = polyMesh.vertices[j];
                    Vector3 normal = polyMesh.normals[j];
                    Vector2 uv = polyMesh.uv[j];
                    BoneWeight? boneWeight = null;
                    Vector4? tangent = null;
                    if (polyMesh.boneWeights.Length != 0)
                    {
                        boneWeight = polyMesh.boneWeights[j];
                    }
                    if (polyMesh.tangents.Length != 0)
                    {
                        tangent = polyMesh.tangents[j];
                    }
                    if (side)
                    {
                        normal = -normal;
                        uv = -uv;
                    }
                    AddVertex(vertex, normal, null, null, uv, null, null, null, tangent, boneWeight);
                }
                int[] polyTris = polyMesh.triangles;
                for (int j = 0; j < polyTris.Length; j += 3)
                {
                    int i1 = polyTris[j] + offset;
                    int i2 = polyTris[j + 1] + offset;
                    int i3 = polyTris[j + 2] + offset;
                    if (side)
                    {
                        int tmp = i2;
                        i2 = i3;
                        i3 = tmp;
                    }
                    Vector3 v1 = _meshData.WorldVertices[i1];
                    Vector3 v2 = _meshData.WorldVertices[i2];
                    Vector3 v3 = _meshData.WorldVertices[i3];
                    triangles.Add(new BzTriangle(i1, i2, i3, v1, v2, v3, newSubMeshIndex, side));
                }
            }
        }

        // PORTED_RVA: 0x95983f8
        private void AddVertex(Vector3 vertex, Vector3? normal, Color? color, Color32? color32, Vector2? uv, Vector2? uv2, Vector2? uv3, Vector2? uv4, Vector4? tangent, BoneWeight? boneWeight)
        {
            _meshData.Vertices.Add(vertex);
            if (_meshData.NormalsExists)
            {
                _meshData.Normals.Add(normal.GetValueOrDefault());
            }
            if (_meshData.ColorsExists)
            {
                _meshData.Colors.Add(color.GetValueOrDefault());
            }
            if (_meshData.Colors32Exists)
            {
                _meshData.Colors32.Add(color32.GetValueOrDefault());
            }
            if (_meshData.UVExists)
            {
                _meshData.UV.Add(uv.GetValueOrDefault());
            }
            if (_meshData.UV2Exists)
            {
                _meshData.UV2.Add(uv2.GetValueOrDefault());
            }
            if (_meshData.UV3Exists)
            {
                _meshData.UV3.Add(uv3.GetValueOrDefault());
            }
            if (_meshData.UV4Exists)
            {
                _meshData.UV4.Add(uv4.GetValueOrDefault());
            }
            if (_meshData.TangentsExists)
            {
                _meshData.Tangents.Add(tangent.GetValueOrDefault());
            }
            if (_meshData.BoneWeightsExists)
            {
                _meshData.BoneWeights.Add(boneWeight.GetValueOrDefault());
            }
            _meshData.WorldVertices.Add(_adapter.GetWorldPos(_meshData, _meshData.Vertices.Count - 1));
        }

        // PORTED_RVA: 0x9595b1c
        private void DivideTriangle(int v, int a, int b, List<BzTriangle> triangles, int subMeshIndex, bool sideOfAB)
        {
            int iA;
            int iB;
            if (sideOfAB)
            {
                iB = GetIndexFor(v, b);
                iA = GetIndexFor(v, a);
            }
            else
            {
                iA = GetIndexFor(a, v);
                iB = GetIndexFor(b, v);
            }
            List<Vector3> worldVertices = _meshData.WorldVertices;
            if (iB == v || iA == v)
            {
                triangles.Add(new BzTriangle(b, v, a, worldVertices[b], worldVertices[v], worldVertices[a], subMeshIndex, sideOfAB));
            }
            else
            {
                triangles.Add(new BzTriangle(v, iA, iB, worldVertices[v], worldVertices[iB], worldVertices[iA], subMeshIndex, !sideOfAB));
                if (iA != a)
                {
                    triangles.Add(new BzTriangle(a, iB, iA, worldVertices[a], worldVertices[iB], worldVertices[iA], subMeshIndex, sideOfAB));
                }
                if (iB != b)
                {
                    triangles.Add(new BzTriangle(b, iB, a, worldVertices[b], worldVertices[iB], worldVertices[a], subMeshIndex, sideOfAB));
                }
            }
            if (iA == iB)
            {
                return;
            }
            IndexVector edge = sideOfAB ? new IndexVector(iB, iA) : new IndexVector(iA, iB);
            CapEdges.Add(edge);
        }

        // PORTED_RVA: 0x9597114
        private float CalcGetRatio(Vector3 v1, Vector3 v2, out Vector3 enter)
        {
            Vector3 dir = v2 - v1;
            Ray ray = new Ray(v1, dir);
            _plane.Raycast(ray, out float enterDist);
            float ratio = enterDist / dir.magnitude;
            enter = v1 + dir * ratio;
            return ratio;
        }
    }
}
