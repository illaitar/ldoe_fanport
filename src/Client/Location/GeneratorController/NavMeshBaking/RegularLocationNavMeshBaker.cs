// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.RegularLocationNavMeshBaker
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Users;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;

namespace Location.GeneratorController.NavMeshBaking
{
    public static class RegularLocationNavMeshBaker
    {
        // PORTED_RVA: 0x55a1cf0
        public static void TryBake(LocationController locationController)
        {
            LocationNavMeshStampRegistry registry = new LocationNavMeshStampRegistry();
            if (registry.RegisterSupportedObjects(locationController) == 0)
            {
                return;
            }

            LocationContainer container = locationController.LocationContainer;
            NavMeshSurface surface = container != null ? container.NavMeshSurface : null;
            if (surface == null)
            {
                return;
            }

            Vector2 locationSize = locationController.Description.GetLocationSizeWithBorders();
            if (locationSize.x <= 0f || locationSize.y <= 0f)
            {
                return;
            }

            Bake(locationController.LocationModel, surface, registry, locationSize);
        }

        // PORTED_RVA: 0x55a25e8
        private static NavMeshBuildSource CreateWalkableQuadSource(Mesh unitQuadMesh, Vector2 locationSize)
        {
            NavMeshBuildSource source = default;
            source.shape = NavMeshBuildSourceShape.Mesh;
            source.sourceObject = unitQuadMesh;
            source.transform = Matrix4x4.TRS(
                new Vector3(locationSize.x * -0.5f, 0f, locationSize.y * -0.5f),
                Quaternion.identity,
                new Vector3(locationSize.x, 1f, locationSize.y));
            source.area = 0;
            return source;
        }

        // PORTED_RVA: 0x55a1e0c
        private static void Bake(LocationModel locationModel, NavMeshSurface surface, LocationNavMeshStampRegistry registry, Vector2 locationSize)
        {
            using (CollectionPool<List<NavMeshBuildSource>, NavMeshBuildSource>.Get(out List<NavMeshBuildSource> sources))
            using (CollectionPool<List<NavMeshBuildSource>, NavMeshBuildSource>.Get(out List<NavMeshBuildSource> stampSources))
            using (CollectionPool<List<Mesh>, Mesh>.Get(out List<Mesh> temporaryMeshes))
            {
                sources.Clear();
                stampSources.Clear();
                temporaryMeshes.Clear();

                Mesh unitQuadMesh = NavMeshBakeAlgorithm.CreateUnitQuadMesh();
                try
                {
                    PrefabNavMeshStampBuildStats stats = PrefabNavMeshStampBuilder.BuildSources(registry, stampSources, temporaryMeshes, unitQuadMesh);
                    if (stats.sourceCount == 0)
                    {
                        Debug.LogError(string.Format("Regular location navmesh bake skipped: registered location objects have no baked stamp data, {0}.", stats));
                        return;
                    }

                    sources.Add(CreateWalkableQuadSource(unitQuadMesh, locationSize));
                    sources.AddRange(stampSources);

                    NavMeshBuildSettings settings = NavMeshBakeAlgorithm.ResolveAgentBuildSettings(surface, NavMeshBakeAlgorithm.DefaultAgentTypeId);
                    Bounds bounds = NavMeshBakeAlgorithm.ComputeBakeBounds(
                        Mathf.CeilToInt(locationSize.x),
                        Mathf.CeilToInt(locationSize.y),
                        1f,
                        new Vector3(-locationSize.x * 0.5f, 0f, -locationSize.y * 0.5f));

                    NavMeshData navMeshData = NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
                    surface.RemoveData();
                    surface.navMeshData = navMeshData;
                    surface.AddData();

                    locationModel.SetDefaultMaxOffsetFromNavmesh(NavMeshBakeAlgorithm.ResolveHeightQuantizationStep(settings) + LocationModel.NavMeshOffsetSafetyMargin);
                }
                finally
                {
                    PrefabNavMeshStampBuilder.DestroyTemporaryMeshes(temporaryMeshes);
                    Object.Destroy(unitQuadMesh);
                }
            }
        }
    }
}
