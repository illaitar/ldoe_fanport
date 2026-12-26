// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.LocationNavMeshRebuildHandler
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using Unity.AI.Navigation;
using Unity.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace Location.GeneratorController.NavMeshBaking
{
    public sealed class LocationNavMeshRebuildHandler : IDisposable
    {
        private readonly LocationNavMeshStampRegistry _registry;
        private readonly LocationNavMeshSourceCache _sourceCache;
        private readonly SimpleCancellationToken _cancellationToken;
        private IAwaiter<Unit> _rebuildAwaiter;
        private NavMeshData _pendingNavMeshData;
        private Bounds _bounds;
        private bool _pending;

        // PORTED_RVA: 0x559ae38
        private bool IsRunning
        {
            get => _rebuildAwaiter != null && !_rebuildAwaiter.IsCompleted;
        }

        // PORTED_RVA: 0x559aee8
        public LocationNavMeshRebuildHandler(LocationNavMeshStampRegistry registry)
        {
            _registry = registry;
            _sourceCache = new LocationNavMeshSourceCache();
            _cancellationToken = new SimpleCancellationToken();
        }

        // PORTED_RVA: 0x559b0c8
        public void CaptureBaseSurface(NativeArray<bool> walkableGrid, NativeArray<bool> carveGrid, int width, int height, float cellScale, Vector3 worldOffset)
        {
            _sourceCache.BuildBase(walkableGrid, carveGrid, width, height, cellScale, worldOffset);
            _bounds = NavMeshBakeAlgorithm.ComputeBakeBounds(width, height, cellScale, worldOffset);
        }

        // PORTED_RVA: 0x559b4b0
        public void Request(NavMeshSurface surface)
        {
            if (_cancellationToken.IsCancelled)
            {
                return;
            }
            _pending = true;
            if (!IsRunning)
            {
                _rebuildAwaiter = RunAsync(surface, _cancellationToken);
            }
        }

        // PORTED_RVA: 0x559b614
        public void Dispose()
        {
            _cancellationToken.Cancel();
            if (_pendingNavMeshData != null)
            {
                NavMeshBakeAlgorithm.CancelUpdate(_pendingNavMeshData);
            }
            _pending = false;
            if (!IsRunning)
            {
                _sourceCache.Dispose();
            }
        }

        // PORTED_RVA: 0x559b518
        private async IAwaiter<Unit> RunAsync(NavMeshSurface surface, SimpleCancellationToken cancellationToken)
        {
            try
            {
                while (_pending)
                {
                    await MainThreadSynchronizer.WaitForMainThread();
                    if (cancellationToken.IsCancelled)
                    {
                        return Unit.unit;
                    }
                    _pending = false;
                    if (!_sourceCache.HasBase)
                    {
                        return Unit.unit;
                    }

                    try
                    {
                        List<NavMeshBuildSource> sources = _sourceCache.Assemble(_registry);
                        _pendingNavMeshData = surface.navMeshData;
                        AsyncOperation operation = NavMeshBakeAlgorithm.BeginUpdate(_pendingNavMeshData, surface, sources, _bounds);
                        await AsyncExtensions.WaitForConditionAsync(() => operation.isDone);
                        if (!cancellationToken.IsCancelled)
                        {
                            NavMeshBakeAlgorithm.RefreshSurfaceData(surface);
                        }
                    }
                    finally
                    {
                        _pendingNavMeshData = null;
                        _sourceCache.ReleaseTemporaryMeshes();
                    }
                }
                return Unit.unit;
            }
            finally
            {
                if (cancellationToken.IsCancelled)
                {
                    _sourceCache.Dispose();
                }
            }
        }
    }
}
