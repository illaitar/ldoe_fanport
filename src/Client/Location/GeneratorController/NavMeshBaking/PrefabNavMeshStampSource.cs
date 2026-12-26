// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.PrefabNavMeshStampSource
using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Location.GeneratorController.NavMeshBaking
{
    [Serializable]
    public struct PrefabNavMeshStampSource
    {
        [SerializeField]
        private NavMeshBuildSourceShape shape;

        [SerializeField]
        private UnityEngine.Object sourceObject;

        [SerializeField]
        private Vector3 position;

        [SerializeField]
        private Quaternion rotation;

        [SerializeField]
        private Vector3 scale;

        [SerializeField]
        private Vector3 size;

        [SerializeField]
        private int area;

        [SerializeField]
        private Vector3[] meshVertices;

        [SerializeField]
        private int[] meshTriangles;

        // PORTED_RVA: 0x55a0584
        public NavMeshBuildSourceShape Shape
        {
            get => shape;
        }

        // PORTED_RVA: 0x55a058c
        public UnityEngine.Object SourceObject
        {
            get => sourceObject;
        }

        // PORTED_RVA: 0x55a0594
        public Vector3 Position
        {
            get => position;
        }

        // PORTED_RVA: 0x55a05a0
        public Quaternion Rotation
        {
            get => rotation;
        }

        // PORTED_RVA: 0x55a05ac
        public Vector3 Scale
        {
            get => scale;
        }

        // PORTED_RVA: 0x55a05b8
        public Vector3 Size
        {
            get => size;
        }

        // PORTED_RVA: 0x55a05c4
        public int Area
        {
            get => area;
        }

        // PORTED_RVA: 0x55a05cc
        public bool HasMeshData
        {
            get => meshVertices != null && meshVertices.Length != 0 && meshTriangles != null && meshTriangles.Length != 0;
        }

        // PORTED_RVA: 0x55a05fc
        public bool HasUnitQuadMeshData
        {
            get
            {
                if (!HasMeshData || meshTriangles.Length != 6 || meshVertices.Length != 4)
                {
                    return false;
                }
                return meshVertices[0] == Vector3.zero
                    && meshVertices[1] == Vector3.right
                    && meshVertices[2] == Vector3.forward
                    && meshVertices[3] == Vector3.right + Vector3.forward
                    && meshTriangles[0] == 0
                    && meshTriangles[1] == 2
                    && meshTriangles[2] == 1
                    && meshTriangles[3] == 2
                    && meshTriangles[4] == 3
                    && meshTriangles[5] == 1;
            }
        }

        // PORTED_RVA: 0x55a0898
        public int MeshVertexCount
        {
            get => meshVertices != null ? meshVertices.Length : 0;
        }

        // PORTED_RVA: 0x55a08b0
        public int MeshTriangleIndexCount
        {
            get => meshTriangles != null ? meshTriangles.Length : 0;
        }

        // PORTED_RVA: 0x55a08c8
        public PrefabNavMeshStampSource(NavMeshBuildSourceShape shape, UnityEngine.Object sourceObject, Vector3 position, Quaternion rotation, Vector3 scale, Vector3 size, int area)
        {
            this.shape = shape;
            this.sourceObject = sourceObject;
            this.position = position;
            this.rotation = rotation;
            this.scale = scale;
            this.size = size;
            this.area = area;
            meshVertices = Array.Empty<Vector3>();
            meshTriangles = Array.Empty<int>();
        }

        // PORTED_RVA: 0x55a0a94
        public PrefabNavMeshStampSource(NavMeshBuildSourceShape shape, UnityEngine.Object sourceObject, Vector3 position, Quaternion rotation, Vector3 scale, Vector3 size, int area, Vector3[] meshVertices, int[] meshTriangles)
            : this(shape, sourceObject, position, rotation, scale, size, area)
        {
            this.meshVertices = meshVertices ?? Array.Empty<Vector3>();
            this.meshTriangles = meshTriangles ?? Array.Empty<int>();
        }

        // PORTED_RVA: 0x55a0c64
        public bool TryCreateMesh(out Mesh mesh)
        {
            if (!HasMeshData)
            {
                mesh = null;
                return false;
            }

            mesh = new Mesh();
            if (meshVertices.Length > ushort.MaxValue)
            {
                mesh.indexFormat = IndexFormat.UInt32;
            }
            mesh.vertices = meshVertices;
            mesh.triangles = meshTriangles;
            mesh.RecalculateBounds();
            return true;
        }

        // PORTED_RVA: 0x55a0d6c
        public bool ContentEquals(PrefabNavMeshStampSource other)
        {
            return shape == other.shape
                && sourceObject == other.sourceObject
                && position == other.position
                && rotation == other.rotation
                && scale == other.scale
                && size == other.size
                && area == other.area
                && ContentEquals(meshVertices, other.meshVertices)
                && ContentEquals(meshTriangles, other.meshTriangles);
        }

        // PORTED_RVA: 0x55a0f04
        private static bool ContentEquals(Vector3[] left, Vector3[] right)
        {
            if (left == null || left.Length == 0)
            {
                return right == null || right.Length == 0;
            }
            if (right == null || left.Length != right.Length)
            {
                return false;
            }
            for (int i = 0; i < left.Length; i++)
            {
                if (left[i] != right[i])
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x55a0fb0
        private static bool ContentEquals(int[] left, int[] right)
        {
            if (left == null || left.Length == 0)
            {
                return right == null || right.Length == 0;
            }
            if (right == null || left.Length != right.Length)
            {
                return false;
            }
            for (int i = 0; i < left.Length; i++)
            {
                if (left[i] != right[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
