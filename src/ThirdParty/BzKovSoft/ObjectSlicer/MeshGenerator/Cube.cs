// PORTED_CLASS: BzKovSoft.ObjectSlicer.MeshGenerator.Cube
using System;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.MeshGenerator
{
    internal static class Cube
    {
        // PORTED_RVA: 0x95a2620
        public static Mesh Create(Vector3 size, Vector3 center)
        {
            Mesh mesh = new Mesh();
            Vector3 vector = new Vector3((0f - size.x) * 0.5f, (0f - size.y) * 0.5f, size.z * 0.5f);
            Vector3 vector2 = new Vector3(size.x * 0.5f, (0f - size.y) * 0.5f, size.z * 0.5f);
            Vector3 vector3 = new Vector3(size.x * 0.5f, (0f - size.y) * 0.5f, (0f - size.z) * 0.5f);
            Vector3 vector4 = new Vector3((0f - size.x) * 0.5f, (0f - size.y) * 0.5f, (0f - size.z) * 0.5f);
            Vector3 vector5 = new Vector3((0f - size.x) * 0.5f, size.y * 0.5f, size.z * 0.5f);
            Vector3 vector6 = new Vector3(size.x * 0.5f, size.y * 0.5f, size.z * 0.5f);
            Vector3 vector7 = new Vector3(size.x * 0.5f, size.y * 0.5f, (0f - size.z) * 0.5f);
            Vector3 vector8 = new Vector3((0f - size.x) * 0.5f, size.y * 0.5f, (0f - size.z) * 0.5f);
            Vector3[] array = new Vector3[24]
            {
                vector, vector2, vector3, vector4,
                vector8, vector5, vector, vector4,
                vector5, vector6, vector2, vector,
                vector7, vector8, vector4, vector3,
                vector6, vector7, vector3, vector2,
                vector8, vector7, vector6, vector5
            };
            Vector3 up = Vector3.up;
            Vector3 down = Vector3.down;
            Vector3 forward = Vector3.forward;
            Vector3 back = Vector3.back;
            Vector3 left = Vector3.left;
            Vector3 right = Vector3.right;
            Vector3[] normals = new Vector3[24]
            {
                down, down, down, down,
                left, left, left, left,
                forward, forward, forward, forward,
                back, back, back, back,
                right, right, right, right,
                up, up, up, up
            };
            Vector2 vector9 = new Vector2(0f, 0f);
            Vector2 vector10 = new Vector2(1f, 0f);
            Vector2 vector11 = new Vector2(0f, 1f);
            Vector2 vector12 = new Vector2(1f, 1f);
            Vector2[] uv = new Vector2[24]
            {
                vector12, vector11, vector9, vector10,
                vector12, vector11, vector9, vector10,
                vector12, vector11, vector9, vector10,
                vector12, vector11, vector9, vector10,
                vector12, vector11, vector9, vector10,
                vector12, vector11, vector9, vector10
            };
            int[] triangles = new int[36]
            {
                3, 1, 0, 3, 2, 1,
                7, 5, 4, 7, 6, 5,
                11, 9, 8, 11, 10, 9,
                15, 13, 12, 15, 14, 13,
                19, 17, 16, 19, 18, 17,
                23, 21, 20, 23, 22, 21
            };
            if (Math.Abs(center.sqrMagnitude) > Mathf.Epsilon)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    array[i] += center;
                }
            }
            mesh.vertices = array;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
