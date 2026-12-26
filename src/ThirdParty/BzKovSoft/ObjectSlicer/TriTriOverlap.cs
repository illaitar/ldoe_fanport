// PORTED_CLASS: BzKovSoft.ObjectSlicer.TriTriOverlap
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public static class TriTriOverlap
    {
        // PORTED_RVA: 0x95a5540
        private static void Sort(ref Vector2 v)
        {
            if (v.x > v.y)
            {
                float x = v.x;
                v.x = v.y;
                v.y = x;
            }
        }

        // PORTED_RVA: 0x95a5554
        private static bool EdgeEdgeTest(Vector3 v0, Vector3 v1, Vector3 u0, Vector3 u1, int i0, int i1)
        {
            float num = v1[i0] - v0[i0];
            float num2 = v1[i1] - v0[i1];
            float num3 = u0[i0] - u1[i0];
            float num4 = u0[i1] - u1[i1];
            float num5 = v0[i0] - u0[i0];
            float num6 = v0[i1] - u0[i1];
            float num7 = num2 * num3 - num * num4;
            float num8 = num4 * num5 - num3 * num6;
            if ((num7 > 0f && num8 >= 0f && num8 <= num7) || (num7 < 0f && num8 <= 0f && num8 >= num7))
            {
                float num9 = num * num6 - num2 * num5;
                if (num7 > 0f)
                {
                    if (num9 >= 0f && num9 <= num7)
                    {
                        return true;
                    }
                }
                else if (num9 <= 0f && num9 >= num7)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x95a5768
        private static bool EdgeAgainstTriEdges(Vector3 v0, Vector3 v1, ref BzTriangle tr, short i0, short i1)
        {
            if (EdgeEdgeTest(v0, v1, tr.v1, tr.v2, i0, i1))
            {
                return true;
            }
            if (EdgeEdgeTest(v0, v1, tr.v2, tr.v3, i0, i1))
            {
                return true;
            }
            if (EdgeEdgeTest(v0, v1, tr.v3, tr.v1, i0, i1))
            {
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x95a58ac
        private static bool PointInTri(Vector3 v0, Vector3 u0, Vector3 u1, Vector3 u2, short i0, short i1)
        {
            float num = u1[i1] - u0[i1];
            float num2 = 0f - (u1[i0] - u0[i0]);
            float num3 = (0f - num) * u0[i0] - num2 * u0[i1];
            float num4 = num * v0[i0] + num2 * v0[i1] + num3;
            num = u2[i1] - u1[i1];
            num2 = 0f - (u2[i0] - u1[i0]);
            num3 = (0f - num) * u1[i0] - num2 * u1[i1];
            float num5 = num * v0[i0] + num2 * v0[i1] + num3;
            num = u0[i1] - u2[i1];
            num2 = 0f - (u0[i0] - u2[i0]);
            num3 = (0f - num) * u2[i0] - num2 * u2[i1];
            float num6 = num * v0[i0] + num2 * v0[i1] + num3;
            if (num4 * num5 > 0f && num4 * num6 > 0f)
            {
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x95a5bcc
        private static bool TriTriCoplanar(Vector3 N, ref BzTriangle tr1, ref BzTriangle tr2)
        {
            float[] array = new float[3]
            {
                Mathf.Abs(N.x),
                Mathf.Abs(N.y),
                Mathf.Abs(N.z)
            };
            short i;
            short i2;
            if (array[0] > array[1])
            {
                if (array[0] > array[2])
                {
                    i = 1;
                    i2 = 2;
                }
                else
                {
                    i = 0;
                    i2 = 1;
                }
            }
            else if (array[2] > array[1])
            {
                i = 0;
                i2 = 1;
            }
            else
            {
                i = 0;
                i2 = 2;
            }
            if (EdgeAgainstTriEdges(tr1.v1, tr1.v2, ref tr2, i, i2))
            {
                return true;
            }
            if (EdgeAgainstTriEdges(tr1.v2, tr1.v3, ref tr2, i, i2))
            {
                return true;
            }
            if (EdgeAgainstTriEdges(tr1.v3, tr1.v1, ref tr2, i, i2))
            {
                return true;
            }
            if (PointInTri(tr1.v1, tr2.v1, tr2.v2, tr2.v3, i, i2))
            {
                return true;
            }
            if (PointInTri(tr2.v1, tr1.v1, tr1.v2, tr1.v3, i, i2))
            {
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x95a5ddc
        private static bool ComputeIntervals(float VV0, float VV1, float VV2, float D0, float D1, float D2, float D0D1, float D0D2, ref float A, ref float B, ref float C, ref float X0, ref float X1)
        {
            if (D0D1 > 0f)
            {
                A = VV2;
                B = (VV0 - VV2) * D2;
                C = (VV1 - VV2) * D2;
                X0 = D2 - D0;
                X1 = D2 - D1;
            }
            else if (D0D2 > 0f)
            {
                A = VV1;
                B = (VV0 - VV1) * D1;
                C = (VV2 - VV1) * D1;
                X0 = D1 - D0;
                X1 = D1 - D2;
            }
            else if (D1 * D2 > 0f || D0 != 0f)
            {
                A = VV0;
                B = (VV1 - VV0) * D0;
                C = (VV2 - VV0) * D0;
                X0 = D0 - D1;
                X1 = D0 - D2;
            }
            else if (D1 != 0f)
            {
                A = VV1;
                B = (VV0 - VV1) * D1;
                C = (VV2 - VV1) * D1;
                X0 = D1 - D0;
                X1 = D1 - D2;
            }
            else
            {
                if (D2 == 0f)
                {
                    return true;
                }
                A = VV2;
                B = (VV0 - VV2) * D2;
                C = (VV1 - VV2) * D2;
                X0 = D2 - D0;
                X1 = D2 - D1;
            }
            return false;
        }

        // PORTED_RVA: 0x959bf4c
        public static bool TriTriIntersect(ref BzTriangle tr1, ref BzTriangle tr2)
        {
            Vector2 v = Vector2.zero;
            Vector2 v2 = Vector2.zero;
            Vector3 lhs = tr1.v2 - tr1.v1;
            Vector3 rhs = tr1.v3 - tr1.v1;
            Vector3 vector = Vector3.Cross(lhs, rhs);
            float num = 0f - Vector3.Dot(vector, tr1.v1);
            float num2 = Vector3.Dot(vector, tr2.v1) + num;
            float num3 = Vector3.Dot(vector, tr2.v2) + num;
            float num4 = Vector3.Dot(vector, tr2.v3) + num;
            if (Mathf.Abs(num2) < Mathf.Epsilon)
            {
                num2 = 0f;
            }
            if (Mathf.Abs(num3) < Mathf.Epsilon)
            {
                num3 = 0f;
            }
            if (Mathf.Abs(num4) < Mathf.Epsilon)
            {
                num4 = 0f;
            }
            float num5 = num2 * num3;
            float num6 = num2 * num4;
            if (num5 > 0f && num6 > 0f)
            {
                return false;
            }
            lhs = tr2.v2 - tr2.v1;
            rhs = tr2.v3 - tr2.v1;
            Vector3 rhs2 = Vector3.Cross(lhs, rhs);
            float num7 = 0f - Vector3.Dot(rhs2, tr2.v1);
            float num8 = Vector3.Dot(rhs2, tr1.v1) + num7;
            float num9 = Vector3.Dot(rhs2, tr1.v2) + num7;
            float num10 = Vector3.Dot(rhs2, tr1.v3) + num7;
            if (Mathf.Abs(num8) < Mathf.Epsilon)
            {
                num8 = 0f;
            }
            if (Mathf.Abs(num9) < Mathf.Epsilon)
            {
                num9 = 0f;
            }
            if (Mathf.Abs(num10) < Mathf.Epsilon)
            {
                num10 = 0f;
            }
            float num11 = num8 * num9;
            float num12 = num8 * num10;
            if (num11 > 0f && num12 > 0f)
            {
                return false;
            }
            Vector3 vector2 = Vector3.Cross(vector, rhs2);
            short num13 = 0;
            float num14 = Mathf.Abs(vector2[0]);
            float num15 = Mathf.Abs(vector2[1]);
            float num16 = Mathf.Abs(vector2[2]);
            if (num15 > num14)
            {
                num14 = num15;
                num13 = 1;
            }
            if (num16 > num14)
            {
                num13 = 2;
            }
            float vV = tr1.v1[num13];
            float vV2 = tr1.v2[num13];
            float vV3 = tr1.v3[num13];
            float vV4 = tr2.v1[num13];
            float vV5 = tr2.v2[num13];
            float vV6 = tr2.v3[num13];
            float A = 0f;
            float B = 0f;
            float C = 0f;
            float X = 0f;
            float X2 = 0f;
            if (ComputeIntervals(vV, vV2, vV3, num8, num9, num10, num11, num12, ref A, ref B, ref C, ref X, ref X2))
            {
                return TriTriCoplanar(vector, ref tr1, ref tr2);
            }
            float A2 = 0f;
            float B2 = 0f;
            float C2 = 0f;
            float X3 = 0f;
            float X4 = 0f;
            if (ComputeIntervals(vV4, vV5, vV6, num2, num3, num4, num5, num6, ref A2, ref B2, ref C2, ref X3, ref X4))
            {
                return TriTriCoplanar(vector, ref tr1, ref tr2);
            }
            float num17 = X * X2;
            float num18 = X3 * X4;
            float num19 = num17 * num18;
            float num20 = A * num19;
            v.x = num20 + B * X2 * num18;
            v.y = num20 + C * X * num18;
            num20 = A2 * num19;
            v2.x = num20 + B2 * num17 * X4;
            v2.y = num20 + C2 * num17 * X3;
            Sort(ref v);
            Sort(ref v2);
            if (!(v.y < v2.x))
            {
                return !(v2.y < v.x);
            }
            return false;
        }
    }
}
