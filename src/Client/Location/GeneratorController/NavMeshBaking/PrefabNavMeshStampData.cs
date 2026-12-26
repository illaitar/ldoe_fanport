// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.PrefabNavMeshStampData
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Location.GeneratorController.NavMeshBaking
{
    [Serializable]
    public sealed class PrefabNavMeshStampData
    {
        private const int StampSourceBytes = 72;
        private const int MeshVertexBytes = 12;
        private const int MeshTriangleIndexBytes = 4;

        [SerializeField]
        private bool hasData;

        [SerializeField]
        private PrefabNavMeshStampSource[] sources = Array.Empty<PrefabNavMeshStampSource>();

        // PORTED_RVA: 0x559d32c
        public bool HasData
        {
            get => hasData && sources != null && sources.Length > 0;
        }

        // PORTED_RVA: 0x55a1024
        public int SourceCount
        {
            get => sources != null ? sources.Length : 0;
        }

        // PORTED_RVA: 0x55a103c
        public int EstimatedRuntimeByteCount
        {
            get => SourceByteCount;
        }

        // PORTED_RVA: 0x55a1040
        private int SourceByteCount
        {
            get
            {
                if (sources == null || sources.Length == 0)
                {
                    return 0;
                }
                int total = 0;
                for (int i = 0; i < sources.Length; i++)
                {
                    total += StampSourceBytes
                        + sources[i].MeshVertexCount * MeshVertexBytes
                        + sources[i].MeshTriangleIndexCount * MeshTriangleIndexBytes;
                }
                return total;
            }
        }

        // PORTED_RVA: 0x559ffdc
        public PrefabNavMeshStampData()
        {
        }

        // PORTED_RVA: 0x55a10a0
        public PrefabNavMeshStampData(PrefabNavMeshStampSource[] sources)
        {
            Set(sources);
        }

        // PORTED_RVA: 0x55a1164
        public void Set(PrefabNavMeshStampSource[] sources)
        {
            this.sources = sources ?? Array.Empty<PrefabNavMeshStampSource>();
            hasData = this.sources != null && this.sources.Length > 0;
        }

        // PORTED_RVA: 0x55a1240
        public void Clear()
        {
            hasData = false;
            sources = Array.Empty<PrefabNavMeshStampSource>();
        }

        // PORTED_RVA: 0x55a12e4
        public bool ContentEquals(PrefabNavMeshStampData other)
        {
            if (other == null)
            {
                return !HasData;
            }
            if (HasData != other.HasData)
            {
                return false;
            }
            int leftCount = sources != null ? sources.Length : 0;
            int rightCount = other.sources != null ? other.sources.Length : 0;
            if (leftCount != rightCount)
            {
                return false;
            }
            if (!HasData)
            {
                return true;
            }
            for (int i = 0; i < sources.Length; i++)
            {
                if (!sources[i].ContentEquals(other.sources[i]))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x55a1444
        public int AddBuildSources(Transform owner, List<NavMeshBuildSource> result, List<Mesh> temporaryMeshes = default, Mesh sharedUnitQuadMesh = default)
        {
            if (!HasData || owner == null || result == null)
            {
                return 0;
            }
            return AddBuildSources(owner.localToWorldMatrix, owner.rotation, owner.lossyScale, result, temporaryMeshes, sharedUnitQuadMesh);
        }

        // PORTED_RVA: 0x55a0374
        public int AddBuildSources(Matrix4x4 ownerLocalToWorld, Quaternion ownerRotation, Vector3 ownerScale, List<NavMeshBuildSource> result, List<Mesh> temporaryMeshes = default, Mesh sharedUnitQuadMesh = default)
        {
            if (!hasData || sources == null || sources.Length == 0 || result == null)
            {
                return 0;
            }
            int initialCount = result.Count;
            for (int i = 0; i < sources.Length; i++)
            {
                AddBuildSource(ownerLocalToWorld, ownerRotation, ownerScale, sources[i], result, temporaryMeshes, sharedUnitQuadMesh);
            }
            return result.Count - initialCount;
        }

        // PORTED_RVA: 0x55a19c4
        private static Vector3 ScaleSize(Vector3 size, Vector3 scale)
        {
            return new Vector3(
                Mathf.Abs(size.x * scale.x),
                Mathf.Abs(size.y * scale.y),
                Mathf.Abs(size.z * scale.z));
        }

        // PORTED_RVA: 0x55a1594
        private static void AddBuildSource(Matrix4x4 ownerLocalToWorld, Quaternion ownerRotation, Vector3 ownerScale, PrefabNavMeshStampSource stampSource, List<NavMeshBuildSource> result, List<Mesh> temporaryMeshes, Mesh sharedUnitQuadMesh)
        {
            if (stampSource.Shape == NavMeshBuildSourceShape.Mesh)
            {
                AddMeshBuildSource(ownerLocalToWorld, stampSource, result, temporaryMeshes, sharedUnitQuadMesh);
                return;
            }

            if (stampSource.Shape == NavMeshBuildSourceShape.Terrain && stampSource.SourceObject == null)
            {
                return;
            }

            Matrix4x4 transform = stampSource.Shape == NavMeshBuildSourceShape.Terrain
                ? ownerLocalToWorld * Matrix4x4.TRS(stampSource.Position, stampSource.Rotation, stampSource.Scale)
                : Matrix4x4.TRS(ownerLocalToWorld.MultiplyPoint3x4(stampSource.Position), ownerRotation * stampSource.Rotation, Vector3.one);

            NavMeshBuildSource source = default;
            source.shape = stampSource.Shape;
            source.sourceObject = stampSource.SourceObject;
            source.transform = transform;
            source.size = ScaleSize(stampSource.Size, ownerScale);
            source.area = stampSource.Area;
            result.Add(source);
        }

        // PORTED_RVA: 0x55a19e0
        private static void AddMeshBuildSource(Matrix4x4 ownerLocalToWorld, PrefabNavMeshStampSource stampSource, List<NavMeshBuildSource> result, List<Mesh> temporaryMeshes, Mesh sharedUnitQuadMesh)
        {
            Mesh mesh;
            if (sharedUnitQuadMesh != null && stampSource.HasUnitQuadMeshData)
            {
                mesh = sharedUnitQuadMesh;
            }
            else if (temporaryMeshes != null && stampSource.TryCreateMesh(out Mesh createdMesh))
            {
                temporaryMeshes.Add(createdMesh);
                mesh = createdMesh;
            }
            else
            {
                mesh = stampSource.SourceObject as Mesh;
            }

            if (mesh == null)
            {
                return;
            }

            NavMeshBuildSource source = default;
            source.shape = NavMeshBuildSourceShape.Mesh;
            source.sourceObject = mesh;
            source.transform = ownerLocalToWorld * Matrix4x4.TRS(stampSource.Position, stampSource.Rotation, stampSource.Scale);
            source.area = stampSource.Area;
            result.Add(source);
        }
    }
}
