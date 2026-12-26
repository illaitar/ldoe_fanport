// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomBorderMeshGenerator
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomBorderMeshGenerator
    {
        private const int _pointsInCorner = 4;
        private readonly Vector3 _leftUpShift;
        private readonly Vector3 _rightUpShift;
        private readonly Vector3 _leftDownShift;
        private readonly Vector3 _rightDownShift;

        // PORTED_RVA: 0x5eb4cb0
        public RoomBorderMeshGenerator(float lineWidth)
        {
            float half = lineWidth * 0.5f;
            _leftUpShift = new Vector3(-half, 0f, half);
            _rightUpShift = new Vector3(half, 0f, half);
            _leftDownShift = new Vector3(-half, 0f, -half);
            _rightDownShift = new Vector3(half, 0f, -half);
        }

        // PORTED_RVA: 0x5eb4d04
        public Mesh GenerateMesh(RoomBorderLine border)
        {
            int cornersCount = border.CornersCount;
            var vertices = new Vector3[cornersCount * 4];
            var uvs = new Vector2[cornersCount * 4];
            var triangles = new int[cornersCount * 12];

            int vertexStart = 0;
            int triangleStart = -6;
            for (int i = 0; i < border.CornersCount; i++)
            {
                int trianglesIndex = Math.Max(triangleStart, 0);
                AddVertices(vertices, vertexStart, border.Corners[i]);
                AddUVsForRect(uvs, vertexStart, border.CornersDirection[i], border.IsCornerConcaveDownward[i]);
                AddTrianglesForCorner(triangles, trianglesIndex, vertexStart, border.CornersDirection[i]);
                AddTrianglesForConnectCorners(triangles, i, border.Corners);
                vertexStart += 4;
                triangleStart += 12;
            }

            var mesh = new Mesh();
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            return mesh;
        }

        // PORTED_RVA: 0x5eb4fa0
        private void AddVertices(Vector3[] vertices, int vertexStart, Vector3 corner)
        {
            vertices[vertexStart] = corner + _leftUpShift;
            vertices[vertexStart + 1] = corner + _rightUpShift;
            vertices[vertexStart + 2] = corner + _leftDownShift;
            vertices[vertexStart + 3] = corner + _rightDownShift;
        }

        // PORTED_RVA: 0x5eb5078
        private void AddUVsForRect(Vector2[] uvs, int rectStart, CornerDirection cornerDirection, bool isConcaveDownward)
        {
            switch (cornerDirection)
            {
                case CornerDirection.LeftUp:
                    if (isConcaveDownward)
                    {
                        uvs[rectStart] = Vector2.zero;
                        uvs[rectStart + 3] = Vector2.one;
                        uvs[rectStart + 2] = Vector2.one;
                        uvs[rectStart + 1] = Vector2.one;
                    }
                    else
                    {
                        uvs[rectStart + 3] = Vector2.one;
                        uvs[rectStart + 2] = Vector2.zero;
                        uvs[rectStart + 1] = Vector2.zero;
                        uvs[rectStart] = Vector2.zero;
                    }
                    break;
                case CornerDirection.RightUp:
                    if (isConcaveDownward)
                    {
                        uvs[rectStart + 1] = Vector2.zero;
                        uvs[rectStart + 3] = Vector2.one;
                        uvs[rectStart + 2] = Vector2.one;
                        uvs[rectStart] = Vector2.one;
                    }
                    else
                    {
                        uvs[rectStart + 2] = Vector2.one;
                        uvs[rectStart + 3] = Vector2.zero;
                        uvs[rectStart + 1] = Vector2.zero;
                        uvs[rectStart] = Vector2.zero;
                    }
                    break;
                case CornerDirection.LeftDown:
                    if (isConcaveDownward)
                    {
                        uvs[rectStart + 2] = Vector2.zero;
                        uvs[rectStart + 3] = Vector2.one;
                        uvs[rectStart + 1] = Vector2.one;
                        uvs[rectStart] = Vector2.one;
                    }
                    else
                    {
                        uvs[rectStart + 1] = Vector2.one;
                        uvs[rectStart + 3] = Vector2.zero;
                        uvs[rectStart + 2] = Vector2.zero;
                        uvs[rectStart] = Vector2.zero;
                    }
                    break;
                case CornerDirection.RightDown:
                    if (isConcaveDownward)
                    {
                        uvs[rectStart + 3] = Vector2.zero;
                        uvs[rectStart + 2] = Vector2.one;
                        uvs[rectStart + 1] = Vector2.one;
                        uvs[rectStart] = Vector2.one;
                    }
                    else
                    {
                        uvs[rectStart] = Vector2.one;
                        uvs[rectStart + 3] = Vector2.zero;
                        uvs[rectStart + 2] = Vector2.zero;
                        uvs[rectStart + 1] = Vector2.zero;
                    }
                    break;
            }
        }

        // PORTED_RVA: 0x5eb55ac
        private void AddTrianglesForCorner(int[] triangles, int trianglesIndex, int verticesIndex, CornerDirection cornerDirection)
        {
            if (cornerDirection == CornerDirection.RightDown || cornerDirection == CornerDirection.LeftUp)
            {
                triangles[trianglesIndex] = verticesIndex;
                triangles[trianglesIndex + 1] = verticesIndex + 1;
                triangles[trianglesIndex + 2] = verticesIndex + 3;
                triangles[trianglesIndex + 3] = verticesIndex;
                triangles[trianglesIndex + 4] = verticesIndex + 3;
                triangles[trianglesIndex + 5] = verticesIndex + 2;
            }
            else
            {
                triangles[trianglesIndex] = verticesIndex;
                triangles[trianglesIndex + 1] = verticesIndex + 1;
                triangles[trianglesIndex + 2] = verticesIndex + 2;
                triangles[trianglesIndex + 3] = verticesIndex + 2;
                triangles[trianglesIndex + 4] = verticesIndex + 1;
                triangles[trianglesIndex + 5] = verticesIndex + 3;
            }
        }

        // PORTED_RVA: 0x5eb56dc
        private void AddTrianglesForConnectCorners(int[] triangles, int finishCornerIndex, List<Vector3> corners)
        {
            int startCornerIndex;
            int trianglesIndex;
            int finishVerticesIndex;
            if (finishCornerIndex < 1)
            {
                startCornerIndex = corners.Count - 1;
                trianglesIndex = corners.Count * 12 - 6;
                finishVerticesIndex = 0;
                if (finishCornerIndex != 0)
                {
                    startCornerIndex = finishCornerIndex - 1;
                    trianglesIndex = finishCornerIndex * 12;
                    finishVerticesIndex = finishCornerIndex * 4;
                }
            }
            else
            {
                startCornerIndex = finishCornerIndex - 1;
                finishVerticesIndex = finishCornerIndex * 4;
                trianglesIndex = finishCornerIndex * 12;
            }

            int startVerticesIndex = startCornerIndex * 4;

            if (corners[finishCornerIndex].x - corners[startCornerIndex].x > 0.01)
            {
                triangles[trianglesIndex] = finishVerticesIndex;
                triangles[trianglesIndex + 1] = startVerticesIndex + 3;
                triangles[trianglesIndex + 2] = startVerticesIndex + 1;
                triangles[trianglesIndex + 3] = finishVerticesIndex;
                triangles[trianglesIndex + 4] = finishVerticesIndex + 2;
                triangles[trianglesIndex + 5] = startVerticesIndex + 3;
            }
            else if (corners[startCornerIndex].x - corners[finishCornerIndex].x > 0.01)
            {
                triangles[trianglesIndex] = finishVerticesIndex + 1;
                triangles[trianglesIndex + 1] = startVerticesIndex;
                triangles[trianglesIndex + 2] = finishVerticesIndex + 3;
                triangles[trianglesIndex + 3] = finishVerticesIndex + 3;
                triangles[trianglesIndex + 4] = startVerticesIndex;
                triangles[trianglesIndex + 5] = startVerticesIndex + 2;
            }
            else if (corners[finishCornerIndex].z - corners[startCornerIndex].z > 0.01)
            {
                triangles[trianglesIndex] = finishVerticesIndex + 2;
                triangles[trianglesIndex + 1] = startVerticesIndex + 1;
                triangles[trianglesIndex + 2] = startVerticesIndex;
                triangles[trianglesIndex + 3] = finishVerticesIndex + 2;
                triangles[trianglesIndex + 4] = finishVerticesIndex + 3;
                triangles[trianglesIndex + 5] = startVerticesIndex + 1;
            }
            else
            {
                triangles[trianglesIndex] = finishVerticesIndex;
                triangles[trianglesIndex + 1] = startVerticesIndex + 2;
                triangles[trianglesIndex + 2] = finishVerticesIndex + 1;
                triangles[trianglesIndex + 3] = finishVerticesIndex + 1;
                triangles[trianglesIndex + 4] = startVerticesIndex + 2;
                triangles[trianglesIndex + 5] = startVerticesIndex + 3;
            }
        }
    }
}
