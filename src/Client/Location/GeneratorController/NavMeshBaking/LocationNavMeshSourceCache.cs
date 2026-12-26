// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.LocationNavMeshSourceCache
using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;

namespace Location.GeneratorController.NavMeshBaking
{
    public sealed class LocationNavMeshSourceCache : IDisposable
    {
        private readonly List<NavMeshBuildSource> _baseWalkableSources;
        private readonly List<NavMeshBuildSource> _baseCarveSources;
        private readonly List<NavMeshBuildSource> _sources;
        private readonly List<Mesh> _temporaryMeshes;
        private Mesh _unitQuad;

        // PORTED_RVA: 0x559c294
        public bool HasBase
        {
            get => _unitQuad != null;
        }

        // PORTED_RVA: 0x559afa4
        public LocationNavMeshSourceCache()
        {
            _baseWalkableSources = new List<NavMeshBuildSource>();
            _baseCarveSources = new List<NavMeshBuildSource>();
            _sources = new List<NavMeshBuildSource>();
            _temporaryMeshes = new List<Mesh>();
        }

        // PORTED_RVA: 0x559b1e0
        public void BuildBase(NativeArray<bool> walkableGrid, NativeArray<bool> carveGrid, int width, int height, float cellScale, Vector3 worldOffset)
        {
            if (_unitQuad == null)
            {
                _unitQuad = NavMeshBakeAlgorithm.CreateUnitQuadMesh();
            }

            _baseWalkableSources.Clear();
            _baseCarveSources.Clear();

            using (CollectionPool<List<bool>, bool>.Get(out List<bool> visited))
            {
                NavMeshBakeAlgorithm.BuildSources(walkableGrid, width, height, cellScale, worldOffset, _unitQuad, _baseWalkableSources, visited);
                if (carveGrid.IsCreated)
                {
                    NavMeshBakeAlgorithm.BuildCarveSources(carveGrid, width, height, cellScale, worldOffset, _baseCarveSources, visited);
                }
            }
        }

        // PORTED_RVA: 0x559c2f4
        public List<NavMeshBuildSource> Assemble(LocationNavMeshStampRegistry registry)
        {
            _sources.Clear();
            PrefabNavMeshStampBuilder.DestroyTemporaryMeshes(_temporaryMeshes);
            _sources.AddRange(_baseWalkableSources);
            PrefabNavMeshStampBuilder.BuildSources(registry, _sources, _temporaryMeshes, _unitQuad);
            _sources.AddRange(_baseCarveSources);
            return _sources;
        }

        // PORTED_RVA: 0x559c92c
        public void ReleaseTemporaryMeshes()
        {
            PrefabNavMeshStampBuilder.DestroyTemporaryMeshes(_temporaryMeshes);
        }

        // PORTED_RVA: 0x559b6f0
        public void Dispose()
        {
            PrefabNavMeshStampBuilder.DestroyTemporaryMeshes(_temporaryMeshes);
            if (_unitQuad != null)
            {
                NavMeshBakeAlgorithm.SafeDestroy(_unitQuad);
                _unitQuad = null;
            }
            _baseWalkableSources.Clear();
            _baseCarveSources.Clear();
            _sources.Clear();
        }
    }
}
