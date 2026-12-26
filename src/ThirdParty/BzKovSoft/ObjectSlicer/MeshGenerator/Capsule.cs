// PORTED_CLASS: BzKovSoft.ObjectSlicer.MeshGenerator.Capsule
using System;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.MeshGenerator
{
    public class Capsule
    {
        // PORTED_RVA: 0x95a4b54
        public static Mesh Create(float radius, float height, int direction, Vector3 center, int nbLong = 12, int nbLat = 4)
        {
            Mesh mesh = new Mesh();
            Vector3[] array = new Vector3[nbLat * 2 * nbLong + 2];
            float num = height * 0.5f - radius;
            if (num <= 0f)
            {
                num = 0f;
            }
            Vector3 vector = Vector3.up * num;
            array[0] = vector + Vector3.up * radius;
            for (int i = 0; i < nbLat; i++)
            {
                float f = (float)(i + 1) * (float)Math.PI / (float)nbLat * 0.5f;
                float num2 = Mathf.Sin(f);
                float num3 = Mathf.Cos(f);
                for (int j = 0; j < nbLong; j++)
                {
                    float f2 = (float)j * ((float)Math.PI * 2f) / (float)nbLong;
                    float num4 = Mathf.Sin(f2);
                    float num5 = Mathf.Cos(f2);
                    array[j + i * nbLong + 1] = vector + new Vector3(num2 * num5, num3, num2 * num4) * radius;
                }
            }
            vector = Vector3.up * (0f - num);
            for (int k = 0; k < nbLat; k++)
            {
                float f3 = (float)k * (float)Math.PI / (float)nbLat * 0.5f + (float)Math.PI / 2f;
                float num6 = Mathf.Sin(f3);
                float num7 = Mathf.Cos(f3);
                for (int l = 0; l < nbLong; l++)
                {
                    float f4 = (float)l * ((float)Math.PI * 2f) / (float)nbLong;
                    float num8 = Mathf.Sin(f4);
                    float num9 = Mathf.Cos(f4);
                    array[l + (nbLat + k) * nbLong + 1] = vector + new Vector3(num6 * num9, num7, num6 * num8) * radius;
                }
            }
            array[array.Length - 1] = vector - Vector3.up * radius;
            int[] array2 = new int[nbLong * 2 * (nbLat * 2) * 3];
            int num10 = 0;
            for (int m = 0; m < nbLong - 1; m++)
            {
                array2[num10++] = m + 2;
                array2[num10++] = m + 1;
                array2[num10++] = 0;
            }
            array2[num10++] = 1;
            array2[num10++] = nbLong;
            array2[num10++] = 0;
            for (int n = 0; n < nbLat * 2 - 1; n++)
            {
                for (int num11 = 0; num11 < nbLong - 1; num11++)
                {
                    int num12 = num11 + n * nbLong + 1;
                    int num13 = num12 + nbLong;
                    array2[num10++] = num12;
                    array2[num10++] = num12 + 1;
                    array2[num10++] = num13 + 1;
                    array2[num10++] = num12;
                    array2[num10++] = num13 + 1;
                    array2[num10++] = num13;
                }
                int num14 = (n + 1) * nbLong;
                int num15 = num14 + nbLong;
                array2[num10++] = num14;
                array2[num10++] = n * nbLong + 1;
                array2[num10++] = num14 + 1;
                array2[num10++] = num14;
                array2[num10++] = num14 + 1;
                array2[num10++] = num15;
            }
            for (int num16 = 0; num16 < nbLong - 1; num16++)
            {
                array2[num10++] = array.Length - 1;
                array2[num10++] = array.Length - (num16 + 2) - 1;
                array2[num10++] = array.Length - (num16 + 1) - 1;
            }
            array2[num10++] = array.Length - 1;
            array2[num10++] = array.Length - 2;
            array2[num10++] = array.Length - nbLong - 1;
            if (direction != 1)
            {
                for (int num17 = 0; num17 < array.Length; num17++)
                {
                    Vector3 vector2 = array[num17];
                    if (direction == 0)
                    {
                        array[num17] = new Vector3(vector2.y, vector2.z, vector2.x);
                    }
                    else if (direction == 2)
                    {
                        array[num17] = new Vector3(vector2.z, vector2.x, vector2.y);
                    }
                }
            }
            if (Math.Abs(center.sqrMagnitude) > Mathf.Epsilon)
            {
                for (int num18 = 0; num18 < array.Length; num18++)
                {
                    array[num18] += center;
                }
            }
            mesh.vertices = array;
            mesh.triangles = array2;
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x95a8ea8
        public static SliceResult IntersectsPlane(Transform transform, float radius, float height, int direction, Vector3 center, Plane plane)
        {
            Vector3 vector = new Vector3(0f, height * 0.5f, 0f);
            Vector3 vector2 = transform.TransformPoint(vector);
            Vector3 vector3 = transform.TransformPoint(-vector);
            Vector3 vector4 = plane.normal * radius;
            bool side = plane.GetSide(vector2 + vector4);
            bool side2 = plane.GetSide(vector2 - vector4);
            bool side3 = plane.GetSide(vector3 + vector4);
            bool side4 = plane.GetSide(vector3 - vector4);
            if (side == side2 && side == side3 && side == side4)
            {
                if (!side)
                {
                    return SliceResult.Neg;
                }
                return SliceResult.Pos;
            }
            return SliceResult.Sliced;
        }

        // PORTED_RVA: 0x95a9010
        public Capsule()
        {
        }
    }
}
