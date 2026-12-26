// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.PrefabNavMeshStampBuilder
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;

namespace Location.GeneratorController.NavMeshBaking
{
    public static class PrefabNavMeshStampBuilder
    {
        // PORTED_RVA: 0x559c934
        public static PrefabNavMeshStampBuildStats BuildSources(LocationNavMeshStampRegistry registry, List<NavMeshBuildSource> additionalSources, List<Mesh> temporaryMeshes, Mesh sharedUnitQuadMesh = default)
        {
            PrefabNavMeshStampBuildStats stats = default;
            if (additionalSources == null || temporaryMeshes == null)
            {
                return stats;
            }

            using (CollectionPool<List<PrefabNavMeshBaker>, PrefabNavMeshBaker>.Get(out List<PrefabNavMeshBaker> bakers))
            {
                bakers.Clear();
                IReadOnlyList<PlannedPrefabNavMeshStamp> plannedStamps = null;
                if (registry != null)
                {
                    registry.CollectBakers(bakers);
                    plannedStamps = registry.PlannedStamps;
                }

                for (int i = 0; i < bakers.Count; i++)
                {
                    PrefabNavMeshBaker baker = bakers[i];
                    if (baker == null || !baker.isActiveAndEnabled)
                    {
                        continue;
                    }
                    Transform transform = baker.transform;
                    AppendStamp(ref stats, baker.StampData, transform.localToWorldMatrix, transform.rotation, transform.lossyScale, additionalSources, temporaryMeshes, sharedUnitQuadMesh);
                }

                if (plannedStamps != null)
                {
                    for (int i = 0; i < plannedStamps.Count; i++)
                    {
                        PlannedPrefabNavMeshStamp planned = plannedStamps[i];
                        AppendStamp(ref stats, planned.StampData, planned.LocalToWorld, planned.Rotation, planned.Scale, additionalSources, temporaryMeshes, sharedUnitQuadMesh);
                    }
                }
            }

            return stats;
        }

        // PORTED_RVA: 0x55a02d8
        private static void AppendStamp(ref PrefabNavMeshStampBuildStats stats, PrefabNavMeshStampData stampData, Matrix4x4 localToWorld, Quaternion rotation, Vector3 scale, List<NavMeshBuildSource> additionalSources, List<Mesh> temporaryMeshes, Mesh sharedUnitQuadMesh)
        {
            stats.prefabCount++;
            if (stampData == null || !stampData.HasData)
            {
                stats.missingStampCount++;
                return;
            }

            stats.stampCount++;
            stats.sourceCount += stampData.AddBuildSources(localToWorld, rotation, scale, additionalSources, temporaryMeshes, sharedUnitQuadMesh);
        }

        // PORTED_RVA: 0x559cdd0
        public static void DestroyTemporaryMeshes(List<Mesh> meshes)
        {
            if (meshes == null)
            {
                return;
            }
            for (int i = 0; i < meshes.Count; i++)
            {
                Mesh mesh = meshes[i];
                if (mesh != null)
                {
                    SafeDestroy(mesh);
                }
            }
            meshes.Clear();
        }

        // PORTED_RVA: 0x55a04dc
        private static void SafeDestroy(Object obj)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(obj);
            }
            else
            {
                Object.DestroyImmediate(obj);
            }
        }
    }
}
