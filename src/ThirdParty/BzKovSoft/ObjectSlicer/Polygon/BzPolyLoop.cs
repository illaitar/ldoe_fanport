// PORTED_CLASS: BzKovSoft.ObjectSlicer.Polygon.BzPolyLoop
using System.Collections.Generic;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.Polygon
{
    public class BzPolyLoop
    {
        private readonly List<int> triangles;
        public readonly LinkedLoop<int> edgeLoop;
        public readonly Vector2[] polyVertices2D;
        public readonly BzMeshData meshData;

        // PORTED_RVA: 0x95a8188
        // PORTED_RVA: 0x95a8190
        public bool OuterLoop { get; private set; }

        // PORTED_RVA: 0x95a8198
        // PORTED_RVA: 0x95a81a0
        public float Volume { get; private set; }

        // PORTED_RVA: 0x95a81a8
        // PORTED_RVA: 0x95a81b0
        public Vector2 Center { get; private set; }

        // PORTED_RVA: 0x95a81b8
        // PORTED_RVA: 0x95a81c0
        public bool Created { get; private set; }

        // PORTED_RVA: 0x95a81c8
        public BzPolyLoop(BzMeshData meshData, LinkedLoop<int> edgeLoop, Vector3 normal, IBzSliceAdapter adapter)
        {
            this.meshData = meshData;
            this.edgeLoop = edgeLoop;
            if (edgeLoop.size >= 3)
            {
                polyVertices2D = ConvertV3ToV2(adapter, normal);
                List<int> list = MakeMesh(right: true);
                List<int> list2 = MakeMesh(right: false);
                OuterLoop = list.Count >= list2.Count;
                triangles = (OuterLoop ? list : list2);
                if (triangles.Count != 0)
                {
                    CalculateMetodata();
                    Created = true;
                }
            }
        }

        // PORTED_RVA: 0x95a673c
        public bool IsInside(BzPolyLoop outer)
        {
            Vector2 pt = Center;
            for (int i = 0; i < outer.triangles.Count; i += 3)
            {
                int num = outer.triangles[i];
                int num2 = outer.triangles[i + 1];
                int num3 = outer.triangles[i + 2];
                Vector2 v = outer.polyVertices2D[num];
                Vector2 v2 = outer.polyVertices2D[num2];
                Vector2 v3 = outer.polyVertices2D[num3];
                if (PointInTriangle(ref pt, ref v, ref v2, ref v3))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x95a8890
        private void CalculateMetodata()
        {
            float num = 0f;
            for (int i = 0; i < triangles.Count; i += 3)
            {
                int num2 = triangles[i];
                int num3 = triangles[i + 1];
                int num4 = triangles[i + 2];
                Vector2 p = polyVertices2D[num2];
                Vector2 p2 = polyVertices2D[num3];
                Vector2 p3 = polyVertices2D[num4];
                num += VolumeOfTriangle(p, p2, p3);
            }
            Volume = num;
            Vector2 zero = Vector2.zero;
            for (int j = 0; j < polyVertices2D.Length; j++)
            {
                zero += polyVertices2D[j];
            }
            Center = zero / polyVertices2D.Length;
        }

        // PORTED_RVA: 0x95a8ac0
        private static float VolumeOfTriangle(Vector2 p1, Vector2 p2, Vector2 p3)
        {
            return Mathf.Abs(new Matrix4x4(new Vector4(p1.x, p1.y, 1f, 1f), new Vector4(p2.x, p2.y, 1f, 1f), new Vector4(p3.x, p3.y, 1f, 1f), new Vector4(0f, 0f, 0f, 1f)).determinant / 6f);
        }

        // PORTED_RVA: 0x95a8698
        private List<int> MakeMesh(bool right)
        {
            List<int> list = new List<int>(polyVertices2D.Length - 2);
            if (polyVertices2D.Length < 3)
            {
                return list;
            }
            LinkedLoop<int> linkedLoop = new LinkedLoop<int>();
            for (int i = 0; i < polyVertices2D.Length; i++)
            {
                linkedLoop.AddLast(i);
            }
            int num = 0;
            LoopNode<int> loopNode = linkedLoop.first;
            while (linkedLoop.size >= 3)
            {
                LoopNode<int> next = loopNode.next;
                LoopNode<int> next2 = next.next;
                int value = loopNode.value;
                int value2 = next.value;
                int value3 = next2.value;
                if (IsAllowedToCreateTriangle(linkedLoop, value, value2, value3, right))
                {
                    CreateTriangle(list, value, value2, value3, right);
                    next.Remove();
                    loopNode = next2;
                    num = 0;
                }
                else
                {
                    loopNode = next;
                    num++;
                }
                if (num >= linkedLoop.size)
                {
                    break;
                }
            }
            return list;
        }

        // PORTED_RVA: 0x95a8304
        private Vector2[] ConvertV3ToV2(IBzSliceAdapter adapter, Vector3 normal)
        {
            Vector3 vector = adapter.InverseTransformDirection(normal);
            Quaternion quaternion = ((!(Vector3.Dot(vector, Vector3.back) < 0f)) ? Quaternion.FromToRotation(vector, Vector3.back) : (Quaternion.Euler(180f, 0f, 0f) * Quaternion.FromToRotation(-vector, Vector3.back)));
            Vector2[] array = new Vector2[edgeLoop.size];
            LoopNode<int> loopNode = edgeLoop.first;
            for (int i = 0; i < edgeLoop.size; i++)
            {
                Vector3 fixedPos = adapter.GetFixedPos(meshData, loopNode.value);
                Vector3 vector2 = quaternion * fixedPos;
                array[i] = new Vector2(vector2.x, vector2.y);
                loopNode = loopNode.next;
            }
            return array;
        }

        // PORTED_RVA: 0x95a8c6c
        private static void CreateTriangle(List<int> triangles, int i1, int i2, int i3, bool right)
        {
            triangles.Add(i1);
            if (right)
            {
                triangles.Add(i2);
                triangles.Add(i3);
            }
            else
            {
                triangles.Add(i3);
                triangles.Add(i2);
            }
        }

        // PORTED_RVA: 0x95a8b2c
        private bool IsAllowedToCreateTriangle(LinkedLoop<int> linkList, int i1, int i2, int i3, bool right)
        {
            Vector2 v = polyVertices2D[i1];
            Vector2 v2 = polyVertices2D[i2];
            Vector2 v3 = polyVertices2D[i3];
            bool flag = SideOfLine(ref v, ref v2, ref v3) < 0f;
            if (!right)
            {
                flag = !flag;
            }
            if (!flag)
            {
                return false;
            }
            LoopNode<int> loopNode = linkList.first;
            for (int i = 0; i < linkList.size; i++)
            {
                int value = loopNode.value;
                loopNode = loopNode.next;
                if (value != i1 && value != i2 && value != i3)
                {
                    Vector2 pt = polyVertices2D[value];
                    if (PointInTriangle(ref pt, ref v, ref v2, ref v3))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x95a8a30
        private static bool PointInTriangle(ref Vector2 pt, ref Vector2 v1, ref Vector2 v2, ref Vector2 v3)
        {
            float num = SideOfLine(ref pt, ref v1, ref v2);
            float num2 = SideOfLine(ref pt, ref v2, ref v3);
            float num3 = SideOfLine(ref pt, ref v3, ref v1);
            bool flag = num2 <= 0f && num <= 0f && num3 <= 0f;
            bool flag2 = num2 >= 0f && num >= 0f && num3 >= 0f;
            return flag || flag2;
        }

        // PORTED_RVA: 0x95a8e80
        private static float SideOfLine(ref Vector2 p, ref Vector2 a, ref Vector2 b)
        {
            return (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
        }
    }
}
