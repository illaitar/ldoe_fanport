// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.NavMeshBakeAlgorithm
using System;
using System.Collections.Generic;
using Unity.AI.Navigation;
using Unity.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;

namespace Location.GeneratorController.NavMeshBaking
{
    public static class NavMeshBakeAlgorithm
    {
        public const int DefaultAgentTypeId = 0;
        private const int InitialSourcesCapacity = 1024;
        private const int NotWalkableArea = 1;
        private const float BakeBoundsHeight = 100f;
        private static readonly Vector3[] UnitQuadVertices;
        private static readonly int[] UnitQuadTriangles;

        // PORTED_RVA: 0x559fb60
        static NavMeshBakeAlgorithm()
        {
            UnitQuadVertices = new Vector3[]
            {
                Vector3.zero,
                Vector3.right,
                Vector3.forward,
                Vector3.right + Vector3.forward
            };
            UnitQuadTriangles = new int[] { 0, 2, 1, 2, 3, 1 };
        }

        // PORTED_RVA: 0x559c584
        public static Mesh CreateUnitQuadMesh()
        {
            Mesh mesh = new Mesh();
            mesh.vertices = UnitQuadVertices;
            mesh.triangles = UnitQuadTriangles;
            return mesh;
        }

        // PORTED_RVA: 0x559c634
        public static void BuildSources(NativeArray<bool> walkableGrid, int width, int height, float cellScale, Vector3 worldOffset, Mesh unitQuadMesh, List<NavMeshBuildSource> sources, List<bool> visited)
        {
            if (sources.Capacity < InitialSourcesCapacity)
            {
                sources.Capacity = InitialSourcesCapacity;
            }
            EnumerateGreedyRects(walkableGrid, width, height, visited, (x, y, rectWidth, rectHeight) =>
            {
                sources.Add(CreateBuildSource(unitQuadMesh, x, y, rectWidth, rectHeight, cellScale, worldOffset));
            });
        }

        // PORTED_RVA: 0x559c7e4
        public static void BuildCarveSources(NativeArray<bool> carveGrid, int width, int height, float cellScale, Vector3 worldOffset, List<NavMeshBuildSource> sources, List<bool> visited)
        {
            EnumerateGreedyRects(carveGrid, width, height, visited, (x, y, rectWidth, rectHeight) =>
            {
                sources.Add(CreateCarveSource(x, y, rectWidth, rectHeight, cellScale, worldOffset));
            });
        }

        // PORTED_RVA: 0x559e774
        private static void EnumerateGreedyRects(NativeArray<bool> grid, int width, int height, List<bool> visited, Action<int, int, int, int> onRect)
        {
            int length = grid.Length;
            visited.Clear();
            if (visited.Capacity < length)
            {
                visited.Capacity = length;
            }
            for (int i = 0; i < length; i++)
            {
                visited.Add(false);
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int idx = y * width + x;
                    if (visited[idx] || !grid[idx])
                    {
                        continue;
                    }

                    int rectWidth = 1;
                    while (x + rectWidth < width)
                    {
                        int nextIdx = y * width + x + rectWidth;
                        if (visited[nextIdx] || !grid[nextIdx])
                        {
                            break;
                        }
                        rectWidth++;
                    }

                    int rectHeight = 1;
                    bool canExpand = true;
                    while (canExpand && y + rectHeight < height)
                    {
                        int rowOffset = (y + rectHeight) * width;
                        for (int dx = 0; dx < rectWidth; dx++)
                        {
                            int checkIdx = rowOffset + x + dx;
                            if (visited[checkIdx] || !grid[checkIdx])
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            rectHeight++;
                        }
                    }

                    for (int dy = 0; dy < rectHeight; dy++)
                    {
                        int rowOffset = (y + dy) * width;
                        for (int dx = 0; dx < rectWidth; dx++)
                        {
                            visited[rowOffset + x + dx] = true;
                        }
                    }

                    onRect(x, y, rectWidth, rectHeight);
                }
            }
        }

        // PORTED_RVA: 0x559b464
        public static Bounds ComputeBakeBounds(int width, int height, float cellScale, Vector3 worldOffset)
        {
            Vector3 size = new Vector3(width * cellScale, BakeBoundsHeight, height * cellScale);
            Vector3 center = new Vector3(size.x * 0.5f + worldOffset.x, worldOffset.y, size.z * 0.5f + worldOffset.z);
            return new Bounds(center, size);
        }

        // PORTED_RVA: 0x559eb40
        public static void Bake(NavMeshSurface surface, NativeArray<bool> walkableGrid, NativeArray<bool> carveGrid, int width, int height, float cellScale, Vector3 worldOffset, IReadOnlyList<NavMeshBuildSource> additionalSources = default, Mesh unitQuadMesh = default)
        {
            using (CollectionPool<List<bool>, bool>.Get(out List<bool> visited))
            using (CollectionPool<List<NavMeshBuildSource>, NavMeshBuildSource>.Get(out List<NavMeshBuildSource> sources))
            {
                sources.Clear();
                bool createdUnitQuad = unitQuadMesh == null;
                Mesh mesh = createdUnitQuad ? CreateUnitQuadMesh() : unitQuadMesh;
                try
                {
                    AssembleSources(walkableGrid, carveGrid, width, height, cellScale, worldOffset, additionalSources, mesh, sources, visited);
                    NavMeshBuildSettings settings = ResolveAgentBuildSettings(surface, DefaultAgentTypeId);
                    Bounds bounds = ComputeBakeBounds(width, height, cellScale, worldOffset);
                    NavMeshBuilder.UpdateNavMeshData(surface.navMeshData, settings, sources, bounds);
                    RefreshSurfaceData(surface);
                }
                finally
                {
                    if (createdUnitQuad)
                    {
                        SafeDestroy(mesh);
                    }
                }
            }
        }

        // PORTED_RVA: 0x559c3a0
        public static AsyncOperation BeginUpdate(NavMeshData navMeshData, NavMeshSurface surface, List<NavMeshBuildSource> sources, Bounds bounds)
        {
            NavMeshBuildSettings settings = ResolveAgentBuildSettings(surface, DefaultAgentTypeId);
            return NavMeshBuilder.UpdateNavMeshDataAsync(navMeshData, settings, sources, bounds);
        }

        // PORTED_RVA: 0x559b6e8
        public static void CancelUpdate(NavMeshData navMeshData)
        {
            NavMeshBuilder.Cancel(navMeshData);
        }

        // PORTED_RVA: 0x559f320
        public static NavMeshData BuildNavMeshData(NativeArray<bool> walkableGrid, NativeArray<bool> carveGrid, int width, int height, float cellScale, Vector3 worldOffset, NavMeshBuildSettings settings, IReadOnlyList<NavMeshBuildSource> additionalSources = default, Mesh unitQuadMesh = default)
        {
            using (CollectionPool<List<bool>, bool>.Get(out List<bool> visited))
            using (CollectionPool<List<NavMeshBuildSource>, NavMeshBuildSource>.Get(out List<NavMeshBuildSource> sources))
            {
                sources.Clear();
                bool createdUnitQuad = unitQuadMesh == null;
                Mesh mesh = createdUnitQuad ? CreateUnitQuadMesh() : unitQuadMesh;
                try
                {
                    AssembleSources(walkableGrid, carveGrid, width, height, cellScale, worldOffset, additionalSources, mesh, sources, visited);
                    Bounds bounds = ComputeBakeBounds(width, height, cellScale, worldOffset);
                    return NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
                }
                finally
                {
                    if (createdUnitQuad)
                    {
                        SafeDestroy(mesh);
                    }
                }
            }
        }

        // PORTED_RVA: 0x559efc0
        private static void AssembleSources(NativeArray<bool> walkableGrid, NativeArray<bool> carveGrid, int width, int height, float cellScale, Vector3 worldOffset, IReadOnlyList<NavMeshBuildSource> additionalSources, Mesh unitQuad, List<NavMeshBuildSource> sources, List<bool> visited)
        {
            BuildSources(walkableGrid, width, height, cellScale, worldOffset, unitQuad, sources, visited);
            if (additionalSources != null)
            {
                for (int i = 0; i < additionalSources.Count; i++)
                {
                    sources.Add(additionalSources[i]);
                }
            }
            if (carveGrid.IsCreated)
            {
                BuildCarveSources(carveGrid, width, height, cellScale, worldOffset, sources, visited);
            }
        }

        // PORTED_RVA: 0x559f28c
        public static NavMeshBuildSettings ResolveAgentBuildSettings(NavMeshSurface surface, int defaultAgentTypeId = 0)
        {
            int agentTypeId = surface != null ? surface.agentTypeID : defaultAgentTypeId;
            NavMeshBuildSettings settings = NavMesh.GetSettingsByID(agentTypeId);
            if (settings.agentTypeID == -1)
            {
                settings = NavMesh.GetSettingsByIndex(0);
            }
            return settings;
        }

        // PORTED_RVA: 0x559f820
        public static float ResolveAgentRadius(int defaultAgentTypeId = 0)
        {
            return Mathf.Max(0f, ResolveAgentBuildSettings(null, defaultAgentTypeId).agentRadius);
        }

        // PORTED_RVA: 0x559f8ac
        public static float ResolveHeightQuantizationStep(NavMeshBuildSettings settings)
        {
            float voxelSize = settings.overrideVoxelSize ? settings.voxelSize : settings.agentRadius / 3f;
            return voxelSize * 0.5f;
        }

        // PORTED_RVA: 0x559f8f4
        private static NavMeshBuildSource CreateBuildSource(Mesh unitQuadMesh, int x, int y, int width, int height, float scale, Vector3 offset)
        {
            NavMeshBuildSource source = default;
            source.shape = NavMeshBuildSourceShape.Mesh;
            source.sourceObject = unitQuadMesh;
            source.transform = Matrix4x4.TRS(
                new Vector3(x * scale + offset.x, offset.y, y * scale + offset.z),
                Quaternion.identity,
                new Vector3(width * scale, 1f, height * scale));
            source.area = 0;
            return source;
        }

        // PORTED_RVA: 0x559fa5c
        private static NavMeshBuildSource CreateCarveSource(int x, int y, int width, int height, float scale, Vector3 offset)
        {
            NavMeshBuildSource source = default;
            source.shape = NavMeshBuildSourceShape.ModifierBox;
            source.area = NotWalkableArea;
            source.transform = Matrix4x4.Translate(new Vector3(
                (x + width * 0.5f) * scale + offset.x,
                offset.y,
                (y + height * 0.5f) * scale + offset.z));
            source.size = new Vector3(width * scale, BakeBoundsHeight, height * scale);
            return source;
        }

        // PORTED_RVA: 0x559ce98
        public static void SafeDestroy(UnityEngine.Object obj)
        {
            if (Application.isPlaying)
            {
                UnityEngine.Object.Destroy(obj);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(obj);
            }
        }

        // PORTED_RVA: 0x559c468
        public static void RefreshSurfaceData(NavMeshSurface surface)
        {
            if (surface == null || !surface.isActiveAndEnabled || surface.navMeshData == null)
            {
                return;
            }
            surface.RemoveData();
            surface.AddData();
        }
    }
}
