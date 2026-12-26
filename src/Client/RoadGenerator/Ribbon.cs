// PORTED_CLASS: RoadGenerator.Ribbon
using System;
using System.Collections.Generic;
using Location.GeneratorController;
using RoadGenerator.Curves.CurveModels;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace RoadGenerator
{
    [Serializable]
    public class Ribbon
    {
        private struct VertexData
        {
            public Vector3 Position;
            public Vector3 Normal;
            public Color Color;
            public Vector4 TexCoord0;
            public Vector2 TexCoord1;
            public Vector2 TexCoord2;

            // PORTED_RVA: 0x5443070
            public VertexData(Vector3 position, Vector3 normal, Color color, Vector4 texCoord0, Vector2 texCoord1, Vector2 texCoord2)
            {
                Position = new Vector3(position.x, 0f, position.z);
                Normal = normal;
                Color = color;
                TexCoord0 = texCoord0;
                TexCoord1 = texCoord1;
                TexCoord2 = texCoord2;
            }
        }

        public Curve Curve;
        public Mesh Mesh;
        public RibbonParams Parameters;
        private Camera _camera;
        private Vector2Int _visibleRange;
        private Func<Vector3, Vector3, Vector4, Color> _noiseFunction;
        private NativeArray<VertexData> _vertexBuffer;
        private NativeArray<int> _indexBuffer;
        private int _pointsPerProfile;
        private RoadJoint _startJoint;
        private RoadJoint _endJoint;
        private static VertexAttributeDescriptor[] _vertexLayout;

        // PORTED_RVA: 0x54431d8
        static Ribbon()
        {
            _vertexLayout = new VertexAttributeDescriptor[6]
            {
                new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0),
                new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3, 0),
                new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4, 0),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4, 0),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2, 0),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 2, 0)
            };
        }

        public int Density
        {
            // PORTED_RVA: 0x543e454
            get => Curve.Density;
        }

        public float Length
        {
            // PORTED_RVA: 0x543e46c
            get => Curve.Length;
        }

        // PORTED_RVA: 0x543e480
        public Ribbon(Curve curve, Camera camera, Func<Vector3, Vector3, Vector4, Color> noiseFunction, RibbonParams parameters)
        {
            Curve = curve;
            Parameters = parameters;
            _noiseFunction = noiseFunction;
            _camera = camera;
            Mesh = new Mesh();
        }

        // PORTED_RVA: 0x543e54c
        public Ribbon(Curve curve, Camera camera, Func<Vector3, Vector3, Vector4, Color> noiseFunction, RibbonParams parameters, RoadJoint start, RoadJoint end)
        {
            Curve = curve;
            Parameters = parameters;
            _noiseFunction = noiseFunction;
            _camera = camera;
            _startJoint = start;
            _endJoint = end;
            Mesh = new Mesh();
        }

        // PORTED_RVA: 0x543e650
        public void GenerateFullRibbon()
        {
            GenerateClipMesh(Curve.StripPoints());
        }

        // PORTED_RVA: 0x543e730
        public void GenerateFullRibbonWithFixedJoints(RoadJoint start, RoadJoint end)
        {
            _startJoint = start;
            _endJoint = end;
            GenerateClipMeshWithFixedJoints(Curve.StripPoints(), start, end);
        }

        // PORTED_RVA: 0x5440294
        public void GenerateFullRibbonWithFixedJoints()
        {
            GenerateClipMeshWithFixedJoints(Curve.StripPoints(), _startJoint, _endJoint);
        }

        // PORTED_RVA: 0x5440300
        public void Dispose()
        {
            if (Mesh != null)
            {
                GeneratorController.SafeDestroy(Mesh);
                Mesh = null;
            }
        }

        // PORTED_RVA: 0x5440430
        public void GenerateRibbon()
        {
            Plane[] frustumPlanes = GeometryUtility.CalculateFrustumPlanes(_camera);
            Vector2Int vector2Int = FindVisibleRange(frustumPlanes);
            if (vector2Int == _visibleRange)
            {
                return;
            }
            if (vector2Int.x == -1 || vector2Int.y == -1)
            {
                if (Mesh.vertexCount > 0)
                {
                    Mesh.Clear();
                }
                return;
            }
            GenerateClipMeshByRange(Curve.Points, _visibleRange.x, _visibleRange.y);
        }

        // PORTED_RVA: 0x543e688
        private void GenerateClipMesh(List<Vector3> points, int startIndex = 0, int offset = 0)
        {
            if (startIndex < 0 || offset < 0)
            {
                return;
            }
            int num = points.Count - 1;
            if (offset != 0)
            {
                startIndex = Mathf.Clamp(startIndex - offset, 0, num - offset);
                num = Mathf.Min(num, startIndex + offset);
            }
            GenerateClipMeshByRange(points, startIndex, num);
        }

        // PORTED_RVA: 0x543e7cc
        private void GenerateClipMeshWithFixedJoints(List<Vector3> points, RoadJoint start, RoadJoint end)
        {
            float num = Curve.GetDistance(points.Count - 2) * Parameters.WidthCoefficient;
            float num2 = Mathf.RoundToInt(num);
            int num3 = points.Count - 2;
            if (num3 < 1)
            {
                Mesh.Clear();
                return;
            }
            int pointsPerProfile = Parameters.PointsPerProfile;
            _vertexBuffer = new NativeArray<VertexData>(Parameters.VerticesPerProfile * (num3 + 1), Allocator.Temp, NativeArrayOptions.ClearMemory);
            _indexBuffer = new NativeArray<int>(num3 * (pointsPerProfile - 1) * 6, Allocator.Temp, NativeArrayOptions.ClearMemory);
            int t = 0;
            Vector3 up = Vector3.up;
            Vector3[] array = new Vector3[Parameters.VerticesPerProfile];
            Vector3[] array2 = new Vector3[Parameters.VerticesPerProfile];
            Vector3 center = start.Center;
            Vector3 normalized = (points[1] - start.Center).normalized;
            Vector3 normalized2 = (start.LeftJoint - start.Center).normalized;
            Vector3 normalized3 = (start.RightJoint - start.Center).normalized;
            Vector3 sideRight = start.LeftJoint - start.Center;
            Vector3 sideLeft = start.RightJoint - start.Center;
            FillSectionVertices(array, center, center + up * Parameters.Height, normalized2, normalized3, sideRight, sideLeft);
            array[0] = start.LeftJoint;
            array[array.Length - 1] = start.RightJoint;
            Vector3 leftNormal = up;
            Vector3 rightNormal = up;
            if (Parameters.UseNormals)
            {
                rightNormal = -Vector3.Cross(array[0] - array[1], normalized).normalized;
                leftNormal = -Vector3.Cross(normalized, array[array.Length - 1] - array[array.Length - 2]).normalized;
            }
            float num4 = num2 / num;
            float num5 = num4 * (Curve.GetDistance(0) / Parameters.FullWidth);
            Vector2 uvOffset = new Vector2(num5, num5);
            FillVertexBuffer(array, leftNormal, rightNormal, uvOffset, num5, 0);
            Array.Copy(array, array2, Parameters.VerticesPerProfile);
            int num6 = Parameters.VerticesPerProfile;
            for (int i = 1; i < num3; i++)
            {
                Vector3 vector = points[i];
                Vector3 normalized4 = (points[i + 1] - vector).normalized;
                Vector3 normalized5 = Vector3.Cross(up, normalized4).normalized;
                Vector3 left = -normalized5;
                Vector3 sideRight2 = normalized5 * (Parameters.Width + Parameters.RightRoadSideWidth);
                Vector3 sideLeft2 = left * (Parameters.Width + Parameters.LeftRoadSideWidth);
                FillSectionVertices(array, vector, vector + up * Parameters.Height, normalized5, left, sideRight2, sideLeft2);
                if (Parameters.UseNormals)
                {
                    rightNormal = Vector3.Cross(normalized4, array[0] - array[1]).normalized;
                    leftNormal = Vector3.Cross(array[array.Length - 1] - array[array.Length - 2], normalized4).normalized;
                }
                float uvY = num4 * Curve.GetDistance(i) * Parameters.WidthCoefficient;
                uvOffset.x += Vector3.Distance(array[1], array2[1]) * Parameters.WidthCoefficient;
                uvOffset.y += Vector3.Distance(array[array.Length - 2], array2[array.Length - 2]) * Parameters.WidthCoefficient;
                FillVertexBuffer(array, leftNormal, rightNormal, uvOffset, uvY, num6);
                Array.Copy(array, array2, Parameters.VerticesPerProfile);
                int num7 = (i - 1) * Parameters.VerticesPerProfile;
                num6 += Parameters.VerticesPerProfile;
                for (int j = 0; j < Parameters.CentralVertex; j += 2)
                {
                    WriteQuadIndicesSymmetric(num7 + j, num7 + Parameters.VerticesPerProfile - 1 - j, ref t);
                }
            }
            Vector3 vector2 = points[num3];
            Vector3 normalized6 = (end.Center - vector2).normalized;
            Vector3 normalized7 = (end.RightJoint - end.Center).normalized;
            Vector3 normalized8 = (end.LeftJoint - end.Center).normalized;
            Vector3 sideRight3 = end.RightJoint - end.Center;
            Vector3 sideLeft3 = end.LeftJoint - end.Center;
            FillSectionVertices(array, vector2, vector2 + up * Parameters.Height, normalized7, normalized8, sideRight3, sideLeft3);
            array[0] = end.RightJoint;
            array[array.Length - 1] = end.LeftJoint;
            if (Parameters.UseNormals)
            {
                rightNormal = Vector3.Cross(normalized6, array[0] - array[1]).normalized;
                leftNormal = Vector3.Cross(array[array.Length - 1] - array[array.Length - 2], normalized6).normalized;
            }
            float uvY2 = num4 * Curve.GetDistance(num3) * Parameters.WidthCoefficient;
            uvOffset.x += Vector3.Distance(array[1], array2[1]) * Parameters.WidthCoefficient;
            uvOffset.y += Vector3.Distance(array[array.Length - 2], array2[array.Length - 2]) * Parameters.WidthCoefficient;
            FillVertexBuffer(array, leftNormal, rightNormal, uvOffset, uvY2, num6);
            Array.Copy(array, array2, Parameters.VerticesPerProfile);
            int num8 = (num3 - 1) * Parameters.VerticesPerProfile;
            for (int k = 0; k < Parameters.CentralVertex; k += 2)
            {
                WriteQuadIndicesSymmetric(num8 + k, num8 + Parameters.VerticesPerProfile - 1 - k, ref t);
            }
            if (Parameters.ForceEndColoring)
            {
                NativeSlice<VertexData> nativeSlice = new NativeSlice<VertexData>(_vertexBuffer, 0, Parameters.VerticesPerProfile);
                NativeSlice<VertexData> nativeSlice2 = new NativeSlice<VertexData>(_vertexBuffer, _vertexBuffer.Length - Parameters.VerticesPerProfile, Parameters.VerticesPerProfile);
                for (int l = 0; l < Parameters.VerticesPerProfile; l++)
                {
                    Color color = new Color(Parameters.EndVertexColors[l] ? 1f : 0f, 0f, 0f, 1f);
                    VertexData value = nativeSlice[l];
                    value.Color = color;
                    nativeSlice[l] = value;
                    VertexData value2 = nativeSlice2[l];
                    value2.Color = color;
                    nativeSlice2[l] = value2;
                }
            }
            Mesh.Clear();
            Mesh.SetVertexBufferParams(_vertexBuffer.Length, _vertexLayout);
            Mesh.SetVertexBufferData(_vertexBuffer, 0, 0, _vertexBuffer.Length);
            Mesh.SetIndexBufferParams(_indexBuffer.Length, IndexFormat.UInt32);
            Mesh.SetIndexBufferData(_indexBuffer, 0, 0, _indexBuffer.Length);
            Mesh.subMeshCount = 1;
            Mesh.SetSubMesh(0, new SubMeshDescriptor(0, _indexBuffer.Length));
            Mesh.RecalculateBounds();
            _vertexBuffer.Dispose();
            _indexBuffer.Dispose();
        }

        // PORTED_RVA: 0x54405f8
        private void GenerateClipMeshByRange(List<Vector3> points, int startIndex, int endIndex)
        {
            float num = Curve.GetDistance(points.Count - 2) * Parameters.WidthCoefficient;
            float num2 = Mathf.RoundToInt(num);
            int num3 = endIndex - startIndex - ((points.Count - 1 == endIndex) ? 1 : 0);
            if (num3 < 1)
            {
                Mesh.Clear();
                return;
            }
            int pointsPerProfile = Parameters.PointsPerProfile;
            _vertexBuffer = new NativeArray<VertexData>(Parameters.VerticesPerProfile * (num3 + 1), Allocator.Temp, NativeArrayOptions.ClearMemory);
            _indexBuffer = new NativeArray<int>(num3 * (pointsPerProfile - 1) * 6, Allocator.Temp, NativeArrayOptions.ClearMemory);
            int t = 0;
            Vector3 up = Vector3.up;
            Vector3[] array = new Vector3[Parameters.VerticesPerProfile];
            Vector3[] array2 = new Vector3[Parameters.VerticesPerProfile];
            Vector3 vector = points[startIndex];
            Vector3 normalized = (points[startIndex + 1] - vector).normalized;
            Vector3 normalized2 = Vector3.Cross(up, normalized).normalized;
            Vector3 left = -normalized2;
            Vector3 sideRight = normalized2 * (Parameters.Width + Parameters.RightRoadSideWidth);
            Vector3 sideLeft = left * (Parameters.Width + Parameters.LeftRoadSideWidth);
            FillSectionVertices(array, vector, vector + up * Parameters.Height, normalized2, left, sideRight, sideLeft);
            Vector3 leftNormal = up;
            Vector3 rightNormal = up;
            if (Parameters.UseNormals)
            {
                rightNormal = -Vector3.Cross(array[0] - array[1], normalized).normalized;
                leftNormal = -Vector3.Cross(normalized, array[array.Length - 1] - array[array.Length - 2]).normalized;
            }
            float num4 = num2 / num;
            float num5 = num4 * (Curve.GetDistance(startIndex) / Parameters.FullWidth);
            Vector2 uvOffset = new Vector2(num5, num5);
            FillVertexBuffer(array, leftNormal, rightNormal, uvOffset, num5, 0);
            Array.Copy(array, array2, Parameters.VerticesPerProfile);
            int num6 = Parameters.VerticesPerProfile;
            for (int i = 1; i <= num3; i++)
            {
                int index = i + startIndex;
                Vector3 vector2 = points[index];
                Vector3 normalized3 = (points[index + 1] - vector2).normalized;
                Vector3 normalized4 = Vector3.Cross(up, normalized3).normalized;
                Vector3 left2 = -normalized4;
                Vector3 sideRight2 = normalized4 * (Parameters.Width + Parameters.RightRoadSideWidth);
                Vector3 sideLeft2 = left2 * (Parameters.Width + Parameters.LeftRoadSideWidth);
                FillSectionVertices(array, vector2, vector2 + up * Parameters.Height, normalized4, left2, sideRight2, sideLeft2);
                if (Parameters.UseNormals)
                {
                    rightNormal = Vector3.Cross(normalized3, array[0] - array[1]).normalized;
                    leftNormal = Vector3.Cross(array[array.Length - 1] - array[array.Length - 2], normalized3).normalized;
                }
                float uvY = num4 * Curve.GetDistance(index) * Parameters.WidthCoefficient;
                uvOffset.x += Vector3.Distance(array[1], array2[1]) * Parameters.WidthCoefficient;
                uvOffset.y += Vector3.Distance(array[array.Length - 2], array2[array.Length - 2]) * Parameters.WidthCoefficient;
                FillVertexBuffer(array, leftNormal, rightNormal, uvOffset, uvY, num6);
                Array.Copy(array, array2, Parameters.VerticesPerProfile);
                int num7 = (i - 1) * Parameters.VerticesPerProfile;
                num6 += Parameters.VerticesPerProfile;
                for (int j = 0; j < Parameters.CentralVertex; j += 2)
                {
                    WriteQuadIndicesSymmetric(num7 + j, num7 + Parameters.VerticesPerProfile - 1 - j, ref t);
                }
            }
            if (Parameters.ForceEndColoring)
            {
                NativeSlice<VertexData> nativeSlice = new NativeSlice<VertexData>(_vertexBuffer, 0, Parameters.VerticesPerProfile);
                NativeSlice<VertexData> nativeSlice2 = new NativeSlice<VertexData>(_vertexBuffer, _vertexBuffer.Length - Parameters.VerticesPerProfile, Parameters.VerticesPerProfile);
                for (int k = 0; k < Parameters.VerticesPerProfile; k++)
                {
                    Color color = new Color(Parameters.EndVertexColors[k] ? 1f : 0f, 0f, 0f, 1f);
                    VertexData value = nativeSlice[k];
                    value.Color = color;
                    nativeSlice[k] = value;
                    VertexData value2 = nativeSlice2[k];
                    value2.Color = color;
                    nativeSlice2[k] = value2;
                }
            }
            Mesh.Clear();
            Mesh.SetVertexBufferParams(_vertexBuffer.Length, _vertexLayout);
            Mesh.SetVertexBufferData(_vertexBuffer, 0, 0, _vertexBuffer.Length);
            Mesh.SetIndexBufferParams(_indexBuffer.Length, IndexFormat.UInt32);
            Mesh.SetIndexBufferData(_indexBuffer, 0, 0, _indexBuffer.Length);
            Mesh.subMeshCount = 1;
            Mesh.SetSubMesh(0, new SubMeshDescriptor(0, _indexBuffer.Length));
            Mesh.RecalculateBounds();
            _vertexBuffer.Dispose();
            _indexBuffer.Dispose();
        }

        // PORTED_RVA: 0x5442de8
        private float GetCurveLength(List<Vector3> points)
        {
            float num = 0f;
            if (points != null && points.Count > 1)
            {
                for (int i = 1; i < points.Count; i++)
                {
                    num += Vector3.Distance(points[i - 1], points[i]);
                }
            }
            return num;
        }

        // PORTED_RVA: 0x544194c
        private void FillSectionVertices(Vector3[] verts, Vector3 p0, Vector3 pointUp, Vector3 right, Vector3 left, Vector3 sideRight, Vector3 sideLeft)
        {
            verts[0] = p0 + sideRight;
            verts[1] = pointUp + right * Parameters.Width;
            verts[2] = verts[1];
            verts[3] = pointUp + right * (Parameters.Width - Parameters.SideLineDistance);
            verts[4] = verts[3];
            verts[Parameters.CentralVertex - 2] = pointUp + right * Parameters.CenterLineDistance;
            verts[Parameters.CentralVertex - 1] = verts[Parameters.CentralVertex - 2];
            verts[Parameters.CentralVertex] = pointUp;
            verts[Parameters.CentralVertex + 2] = pointUp + left * Parameters.CenterLineDistance;
            verts[Parameters.CentralVertex + 1] = verts[Parameters.CentralVertex + 2];
            verts[verts.Length - 5] = pointUp + left * (Parameters.Width - Parameters.SideLineDistance);
            verts[verts.Length - 4] = verts[verts.Length - 5];
            verts[verts.Length - 3] = pointUp + left * Parameters.Width;
            verts[verts.Length - 2] = verts[verts.Length - 3];
            verts[verts.Length - 1] = p0 + sideLeft;
            for (int i = 0; i < Parameters.LateralEdges; i++)
            {
                float t = (float)(i + 1) / (float)(Parameters.LateralEdges + 1);
                verts[5 + i * 2] = Vector3.Lerp(verts[4], verts[Parameters.CentralVertex - 2], t);
                verts[6 + i * 2] = verts[5 + i * 2];
                verts[verts.Length - 6 - i * 2] = Vector3.Lerp(verts[verts.Length - 5], verts[Parameters.CentralVertex + 2], t);
                verts[verts.Length - 7 - i * 2] = verts[verts.Length - 6 - i * 2];
            }
        }

        // PORTED_RVA: 0x5441e60
        private void FillVertexBuffer(Vector3[] verts, Vector3 leftNormal, Vector3 rightNormal, Vector2 uvOffset, float uvY, int v)
        {
            Span<VertexData> span = _vertexBuffer.AsSpan();
            float[] uV0Offsets = Parameters.UV0Offsets;
            float[] uV1Offsets = Parameters.UV1Offsets;
            int lateralEdges = Parameters.LateralEdges;
            int verticesPerProfile = Parameters.VerticesPerProfile;
            int centralVertex = Parameters.CentralVertex;
            float num = uvOffset.y - uvOffset.x;
            CalculateVertexData(ref span[v], verts[0], rightNormal, new Vector4(uV0Offsets[0], uvY, uV0Offsets[0], uvOffset.x), new Vector2(uV1Offsets[0], uvY));
            float w = uvOffset.x + num * uV0Offsets[1];
            CalculateVertexData(ref span[v + 1], verts[1], rightNormal, new Vector4(uV0Offsets[1], uvY, uV0Offsets[1], w), new Vector2(uV1Offsets[1], uvY));
            CalculateVertexData(ref span[v + 2], verts[2], Vector3.up, new Vector4(uV0Offsets[1], uvY, uV0Offsets[1], w), new Vector2(uV1Offsets[2], uvY));
            float w2 = uvOffset.x + num * uV0Offsets[2];
            CalculateVertexData(ref span[v + 3], verts[3], Vector3.up, new Vector4(uV0Offsets[2], uvY, uV0Offsets[2], w2), new Vector2(uV1Offsets[3], uvY));
            CalculateVertexData(ref span[v + 4], verts[4], Vector3.up, new Vector4(uV0Offsets[2], uvY, uV0Offsets[2], w2), new Vector2(uV1Offsets[0], uvY));
            for (int i = 0; i < lateralEdges; i++)
            {
                float t = (float)(i + 1) / (float)(lateralEdges + 1);
                float num2 = Mathf.LerpUnclamped(uV0Offsets[2], uV0Offsets[3], t);
                float x = Mathf.LerpUnclamped(uV1Offsets[0], uV1Offsets[1], t);
                float w3 = uvOffset.x + num * num2;
                CalculateVertexData(ref span[v + 5 + i], verts[5 + i], Vector3.up, new Vector4(num2, uvY, num2, w3), new Vector2(x, uvY));
                CalculateVertexData(ref span[v + 6 + i], verts[6 + i], Vector3.up, new Vector4(num2, uvY, num2, w3), new Vector2(x, uvY));
            }
            float w4 = uvOffset.x + num * uV0Offsets[3];
            CalculateVertexData(ref span[v + centralVertex - 2], verts[centralVertex - 2], Vector3.up, new Vector4(uV0Offsets[3], uvY, uV0Offsets[3], w4), new Vector2(uV1Offsets[1], uvY));
            CalculateVertexData(ref span[v + centralVertex - 1], verts[centralVertex - 1], Vector3.up, new Vector4(uV0Offsets[3], uvY, uV0Offsets[3], w4), new Vector2(uV1Offsets[4], uvY));
            CalculateVertexData(ref span[v + centralVertex], verts[centralVertex], Vector3.up, new Vector4(uV0Offsets[4], uvY, uV0Offsets[4], (uvOffset.x + uvOffset.y) * 0.5f), new Vector2(uV1Offsets[5], uvY));
            float w5 = uvOffset.x + num * uV0Offsets[5];
            CalculateVertexData(ref span[v + centralVertex + 1], verts[centralVertex + 1], Vector3.up, new Vector4(uV0Offsets[5], uvY, uV0Offsets[5], w5), new Vector2(uV1Offsets[6], uvY));
            CalculateVertexData(ref span[v + centralVertex + 2], verts[centralVertex + 2], Vector3.up, new Vector4(uV0Offsets[5], uvY, uV0Offsets[5], w5), new Vector2(uV1Offsets[0], uvY));
            for (int j = 0; j < lateralEdges; j++)
            {
                float t2 = (float)(j + 1) / (float)(lateralEdges + 1);
                float num3 = Mathf.LerpUnclamped(uV0Offsets[5], uV0Offsets[6], t2);
                float x2 = Mathf.LerpUnclamped(uV1Offsets[0], uV1Offsets[1], t2);
                float w6 = uvOffset.x + num * num3;
                CalculateVertexData(ref span[v + centralVertex + 3], verts[verts.Length - 6 - j], Vector3.up, new Vector4(num3, uvY, num3, w6), new Vector2(x2, uvY));
                CalculateVertexData(ref span[v + centralVertex + 4], verts[verts.Length - 7 - j], Vector3.up, new Vector4(num3, uvY, num3, w6), new Vector2(x2, uvY));
            }
            float w7 = uvOffset.x + num * uV0Offsets[6];
            CalculateVertexData(ref span[v + verticesPerProfile - 5], verts[verts.Length - 5], Vector3.up, new Vector4(uV0Offsets[6], uvY, uV0Offsets[6], w7), new Vector2(uV1Offsets[1], uvY));
            CalculateVertexData(ref span[v + verticesPerProfile - 4], verts[verts.Length - 4], Vector3.up, new Vector4(uV0Offsets[6], uvY, uV0Offsets[6], w7), new Vector2(uV1Offsets[2], uvY));
            float w8 = uvOffset.x + num * uV0Offsets[7];
            CalculateVertexData(ref span[v + verticesPerProfile - 3], verts[verts.Length - 3], Vector3.up, new Vector4(uV0Offsets[7], uvY, uV0Offsets[7], w8), new Vector2(uV1Offsets[3], uvY));
            CalculateVertexData(ref span[v + verticesPerProfile - 2], verts[verts.Length - 2], leftNormal, new Vector4(uV0Offsets[7], uvY, uV0Offsets[7], w8), new Vector2(uV1Offsets[0], uvY));
            CalculateVertexData(ref span[v + verticesPerProfile - 1], verts[verts.Length - 1], leftNormal, new Vector4(uV0Offsets[8], uvY, uV0Offsets[8], uvOffset.y), new Vector2(uV1Offsets[1], uvY));
        }

        // PORTED_RVA: 0x5442ff8
        private void WriteQuadIndices(int baseIndex, ref int t)
        {
            _indexBuffer[t] = baseIndex;
            _indexBuffer[t + 1] = baseIndex + Parameters.VerticesPerProfile;
            _indexBuffer[t + 2] = baseIndex + 1;
            _indexBuffer[t + 3] = baseIndex + 1;
            _indexBuffer[t + 4] = baseIndex + Parameters.VerticesPerProfile;
            _indexBuffer[t + 5] = baseIndex + 1 + Parameters.VerticesPerProfile;
        }

        // PORTED_RVA: 0x5442d00
        private void WriteQuadIndicesSymmetric(int i1, int i2, ref int t)
        {
            _indexBuffer[t] = i1;
            _indexBuffer[t + 1] = i1 + 1;
            _indexBuffer[t + 2] = i1 + Parameters.VerticesPerProfile;
            _indexBuffer[t + 3] = i1 + 1;
            _indexBuffer[t + 4] = i1 + 1 + Parameters.VerticesPerProfile;
            _indexBuffer[t + 5] = i1 + Parameters.VerticesPerProfile;
            _indexBuffer[t + 6] = i2 - 1;
            _indexBuffer[t + 7] = i2;
            _indexBuffer[t + 8] = i2 - 1 + Parameters.VerticesPerProfile;
            _indexBuffer[t + 9] = i2;
            _indexBuffer[t + 10] = i2 + Parameters.VerticesPerProfile;
            _indexBuffer[t + 11] = i2 - 1 + Parameters.VerticesPerProfile;
            t += 12;
        }

        // PORTED_RVA: 0x5442f24
        private void CalculateVertexData(ref VertexData vertexData, Vector3 pos, Vector3 normal, Vector4 uv0, Vector2 uv1)
        {
            Color color = _noiseFunction(pos, Parameters.NoiseScale, Parameters.OverrideScaleValue);
            vertexData.Color = color;
            vertexData.Position = new Vector3(pos.x, 0f, pos.z);
            vertexData.Normal = normal;
            vertexData.TexCoord0 = uv0;
            vertexData.TexCoord1 = uv1;
            vertexData.TexCoord2 = new Vector2(uv0.x, uv0.y);
        }

        // PORTED_RVA: 0x54404cc
        private Vector2Int FindVisibleRange(Plane[] frustumPlanes)
        {
            int num = -1;
            int num2 = -1;
            for (int i = 0; i < Curve.Points.Count; i++)
            {
                if (IsPointVisible(Curve.Points[i], frustumPlanes))
                {
                    if (num == -1)
                    {
                        num = i;
                    }
                    num2 = i;
                }
            }
            int x = (num != -1 && num2 != -1) ? Mathf.Max(0, num - 1) : 0;
            int y = Mathf.Min(Curve.Points.Count - 1, (num != -1 && num2 != -1) ? (num2 + 1) : 0);
            return new Vector2Int(x, y);
        }

        // PORTED_RVA: 0x54430a0
        private bool IsPointVisible(Vector3 point, Plane[] frustumPlanes)
        {
            float num = Mathf.Min(
                frustumPlanes[0].GetDistanceToPoint(point),
                Mathf.Min(
                    frustumPlanes[1].GetDistanceToPoint(point),
                    Mathf.Min(
                        frustumPlanes[2].GetDistanceToPoint(point),
                        Mathf.Min(
                            frustumPlanes[3].GetDistanceToPoint(point),
                            Mathf.Min(
                                frustumPlanes[4].GetDistanceToPoint(point),
                                frustumPlanes[5].GetDistanceToPoint(point))))));
            return num >= -Parameters.FrustrumPadding;
        }
    }
}
