// PORTED_CLASS: BzKovSoft.ObjectSlicer.MeshGenerator.IcoSphere
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.MeshGenerator
{
    public static class IcoSphere
    {
        private struct TriangleIndices
        {
            public readonly int V1;
            public readonly int V2;
            public readonly int V3;

            // PORTED_RVA: 0x95a9018
            public TriangleIndices(int v1, int v2, int v3)
            {
                V1 = v1;
                V2 = v2;
                V3 = v3;
            }
        }

        // PORTED_RVA: 0x95a2fb4
        public static Mesh Create(float radius, Vector3 center, int recursionLevel = 1)
        {
            Mesh mesh = new Mesh();
            mesh.Clear();
            List<Vector3> vertices = new List<Vector3>();
            Dictionary<long, int> cache = new Dictionary<long, int>();
            float num = (1f + Mathf.Sqrt(5f)) / 2f;
            vertices.Add(new Vector3(-1f, num, 0f).normalized * radius);
            vertices.Add(new Vector3(1f, num, 0f).normalized * radius);
            vertices.Add(new Vector3(-1f, 0f - num, 0f).normalized * radius);
            vertices.Add(new Vector3(1f, 0f - num, 0f).normalized * radius);
            vertices.Add(new Vector3(0f, -1f, num).normalized * radius);
            vertices.Add(new Vector3(0f, 1f, num).normalized * radius);
            vertices.Add(new Vector3(0f, -1f, 0f - num).normalized * radius);
            vertices.Add(new Vector3(0f, 1f, 0f - num).normalized * radius);
            vertices.Add(new Vector3(num, 0f, -1f).normalized * radius);
            vertices.Add(new Vector3(num, 0f, 1f).normalized * radius);
            vertices.Add(new Vector3(0f - num, 0f, -1f).normalized * radius);
            vertices.Add(new Vector3(0f - num, 0f, 1f).normalized * radius);
            List<TriangleIndices> list = new List<TriangleIndices>();
            list.Add(new TriangleIndices(0, 11, 5));
            list.Add(new TriangleIndices(0, 5, 1));
            list.Add(new TriangleIndices(0, 1, 7));
            list.Add(new TriangleIndices(0, 7, 10));
            list.Add(new TriangleIndices(0, 10, 11));
            list.Add(new TriangleIndices(1, 5, 9));
            list.Add(new TriangleIndices(5, 11, 4));
            list.Add(new TriangleIndices(11, 10, 2));
            list.Add(new TriangleIndices(10, 7, 6));
            list.Add(new TriangleIndices(7, 1, 8));
            list.Add(new TriangleIndices(3, 9, 4));
            list.Add(new TriangleIndices(3, 4, 2));
            list.Add(new TriangleIndices(3, 2, 6));
            list.Add(new TriangleIndices(3, 6, 8));
            list.Add(new TriangleIndices(3, 8, 9));
            list.Add(new TriangleIndices(4, 9, 5));
            list.Add(new TriangleIndices(2, 4, 11));
            list.Add(new TriangleIndices(6, 2, 10));
            list.Add(new TriangleIndices(8, 6, 7));
            list.Add(new TriangleIndices(9, 8, 1));
            for (int i = 0; i < recursionLevel; i++)
            {
                List<TriangleIndices> list2 = new List<TriangleIndices>();
                foreach (TriangleIndices item in list)
                {
                    int middlePoint = GetMiddlePoint(item.V1, item.V2, ref vertices, ref cache, radius);
                    int middlePoint2 = GetMiddlePoint(item.V2, item.V3, ref vertices, ref cache, radius);
                    int middlePoint3 = GetMiddlePoint(item.V3, item.V1, ref vertices, ref cache, radius);
                    list2.Add(new TriangleIndices(item.V1, middlePoint, middlePoint3));
                    list2.Add(new TriangleIndices(item.V2, middlePoint2, middlePoint));
                    list2.Add(new TriangleIndices(item.V3, middlePoint3, middlePoint2));
                    list2.Add(new TriangleIndices(middlePoint, middlePoint2, middlePoint3));
                }
                list = list2;
            }
            if (Math.Abs(center.sqrMagnitude) > Mathf.Epsilon)
            {
                for (int j = 0; j < vertices.Count; j++)
                {
                    vertices[j] += center;
                }
            }
            mesh.vertices = vertices.ToArray();
            List<int> list3 = new List<int>();
            for (int k = 0; k < list.Count; k++)
            {
                list3.Add(list[k].V1);
                list3.Add(list[k].V2);
                list3.Add(list[k].V3);
            }
            mesh.triangles = list3.ToArray();
            mesh.uv = new Vector2[vertices.Count];
            Vector3[] array = new Vector3[vertices.Count];
            for (int l = 0; l < array.Length; l++)
            {
                array[l] = vertices[l].normalized;
            }
            mesh.normals = array;
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x95a9024
        private static int GetMiddlePoint(int p1, int p2, ref List<Vector3> vertices, ref Dictionary<long, int> cache, float radius)
        {
            bool flag = p1 < p2;
            long num = (flag ? p1 : p2);
            long num2 = (flag ? p2 : p1);
            long key = (num << 32) + num2;
            if (cache.TryGetValue(key, out var value))
            {
                return value;
            }
            Vector3 vector = vertices[p1];
            Vector3 vector2 = vertices[p2];
            Vector3 vector3 = new Vector3((vector.x + vector2.x) / 2f, (vector.y + vector2.y) / 2f, (vector.z + vector2.z) / 2f);
            int count = vertices.Count;
            vertices.Add(vector3.normalized * radius);
            cache.Add(key, count);
            return count;
        }
    }
}
