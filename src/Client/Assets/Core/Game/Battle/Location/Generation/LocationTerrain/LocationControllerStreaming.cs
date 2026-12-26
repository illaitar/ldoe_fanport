// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Models.Location;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class LocationControllerStreaming : global::System.IDisposable
    {
        private enum CellState : byte
        {
            Empty = 0,
            PendingIn = 1,
            Live = 2,
            PendingOut = 3,
        }

        private sealed class ResourcePlacement
        {
            public global::Assets.Core.Models.ResourceObjects.ResourceObjectModel Model;
            public global::Assets.Core.Models.Users.LocationObject.LocationObjectController ObjectController;
            public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk Chunk;
            public global::UnityEngine.GameObject Prefab;
            public global::UnityEngine.Vector3 Position;
            public global::UnityEngine.Quaternion Rotation;
            public global::UnityEngine.Vector3 Scale;
            public float MinimapOrder;
            public string ResourceType;
            public string LayerName;
            public string Group;
            public global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController View;

            // PORTED_RVA: 0x4b6212c
            public ResourcePlacement()
            {
            }
        }

        private sealed class DecorPlacement
        {
            public global::UnityEngine.GameObject Prefab;
            public global::UnityEngine.Vector3 Position;
            public global::UnityEngine.Quaternion Rotation;
            public string Group;
            public global::UnityEngine.GameObject Instance;

            // PORTED_RVA: 0x4b62134
            public DecorPlacement()
            {
            }
        }

        private static readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming> _sceneChangeSubscribers;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController _locationController;
        private readonly int _cellsX;
        private readonly int _cellsZ;
        private readonly float _cellSize;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming.ResourcePlacement>[] _resourceCells;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming.DecorPlacement>[] _decorCells;
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.ResourceObjects.ResourceObjectModel, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming.ResourcePlacement> _resourcePlacements = new Dictionary<ResourceObjectModel, ResourcePlacement>();
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming.CellState[] _cellStates;
        private readonly global::System.Collections.Generic.List<int> _activeCells = new List<int>();
        private readonly global::System.Collections.Generic.Queue<int> _pendingIn = new Queue<int>();
        private readonly global::System.Collections.Generic.Queue<int> _pendingOut = new Queue<int>();
        private readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, global::System.Collections.Generic.Stack<global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController>> _resourcePools = new Dictionary<GameObject, Stack<LocationResourceController>>();
        private readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, global::System.Collections.Generic.Stack<global::UnityEngine.GameObject>> _decorPools = new Dictionary<GameObject, Stack<GameObject>>();
        private global::UnityEngine.Transform _poolRoot;
        private int _minCellX;
        private int _minCellZ;
        private int _maxCellX;
        private int _maxCellZ;
        private bool _hasRect;
        private readonly global::UnityEngine.Vector2[] _footprintQuad = new Vector2[4];
        private readonly global::UnityEngine.Vector2[] _lastScanQuad = new Vector2[4];
        private global::UnityEngine.Vector2 _anchor;
        private global::UnityEngine.Vector2 _lastScanAnchor;
        private bool _hasScan;
        private readonly float _maxViewDistance;
        private readonly float _minimapRadius;
        private readonly float _enterMargin;
        private readonly int _materializeCellsPerFrame;
        private readonly int _releaseCellsPerFrame;
        private static readonly int[] QuadPerimeterOrder;

        // PORTED_RVA: 0x4b62034
        static LocationControllerStreaming()
        {
            _sceneChangeSubscribers = new List<LocationControllerStreaming>();
            QuadPerimeterOrder = new int[] { 0, 1, 3, 2 };
        }

        // PORTED_RVA: 0x4b5e9dc
        public LocationControllerStreaming(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _locationController = locationController;
            _cellsX = locationController.Description.ChunksCountX;
            _cellsZ = locationController.Description.ChunksCountZ;
            _cellSize = locationController.Description.ChunkScale;

            LocationStreamingDescription streaming = locationController.ViewDescription.Streaming;
            _maxViewDistance = streaming.ViewDistance;
            _minimapRadius = streaming.MinimapRadius;
            _enterMargin = streaming.EnterMargin;
            _materializeCellsPerFrame = streaming.MaterializeCellsPerFrame;
            _releaseCellsPerFrame = streaming.ReleaseCellsPerFrame;

            int totalCells = _cellsX * _cellsZ;
            _resourceCells = new List<ResourcePlacement>[totalCells];
            _decorCells = new List<DecorPlacement>[totalCells];
            _cellStates = new CellState[totalCells];

            GameObject poolGo = new GameObject("StreamingPool");
            _poolRoot = poolGo.transform;
            _poolRoot.SetParent(locationController.LocationContainer.LocationTransform, false);
            poolGo.SetActive(false);

            SubscribeToSceneChange();
        }

        // PORTED_RVA: 0x4b5eefc
        public void Dispose()
        {
            foreach (ResourcePlacement placement in _resourcePlacements.Values)
            {
                placement.ObjectController?.Dispose();
            }

            _resourcePlacements.Clear();
            _activeCells.Clear();
            _pendingIn.Clear();
            _pendingOut.Clear();
            _resourcePools.Clear();
            _decorPools.Clear();
            Array.Clear(_resourceCells, 0, _resourceCells.Length);
            Array.Clear(_decorCells, 0, _decorCells.Length);
            UnsubscribeFromSceneChange();

            if (_poolRoot != null)
            {
                Object.Destroy(_poolRoot.gameObject);
            }
            _poolRoot = null;
        }

        // PORTED_RVA: 0x4b5f2f0
        private void OnActiveSceneChanged(global::UnityEngine.SceneManagement.Scene previousScene, global::UnityEngine.SceneManagement.Scene newScene)
        {
            UnsubscribeFromSceneChange();
            if (_poolRoot == null)
            {
            }
        }

        // PORTED_RVA: 0x4b5eda8
        private void SubscribeToSceneChange()
        {
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
            _sceneChangeSubscribers.Add(this);
        }

        // PORTED_RVA: 0x4b5f1f4
        private void UnsubscribeFromSceneChange()
        {
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
            _sceneChangeSubscribers.Remove(this);
        }

        // PORTED_RVA: 0x4b5f358
        [global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            foreach (LocationControllerStreaming subscriber in _sceneChangeSubscribers)
            {
                SceneManager.activeSceneChanged -= subscriber.OnActiveSceneChanged;
            }
            _sceneChangeSubscribers.Clear();
        }

        // PORTED_RVA: 0x4b54234
        public void AddResource(global::Assets.Core.Models.ResourceObjects.ResourceObjectModel model, global::UnityEngine.GameObject prefab, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, global::UnityEngine.Vector3 scale, float minimapOrder, string resourceType, string layerName, string group = default)
        {
            LocationObjectController objectController = new LocationObjectController(model, _locationController.BattleController.BattleContext);
            objectController.Init();

            ResourcePlacement placement = new ResourcePlacement
            {
                Model = model,
                ObjectController = objectController,
                Chunk = chunk,
                Prefab = prefab,
                Position = position,
                Rotation = rotation,
                Scale = scale,
                MinimapOrder = minimapOrder,
                ResourceType = resourceType,
                LayerName = layerName,
                Group = group,
            };

            _resourcePlacements[model] = placement;

            int cellId = CellId(chunk.X, chunk.Z);
            if (_resourceCells[cellId] == null)
            {
                _resourceCells[cellId] = new List<ResourcePlacement>();
            }
            _resourceCells[cellId].Add(placement);

            if (_cellStates[cellId] == CellState.Live)
            {
                MaterializeResource(placement);
            }
        }

        // PORTED_RVA: 0x4b5f82c
        public void AddArtDecor(global::UnityEngine.GameObject prefab, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, string group = default)
        {
            DecorPlacement placement = new DecorPlacement
            {
                Prefab = prefab,
                Position = position,
                Rotation = rotation,
                Group = group,
            };

            int x = CellX(position.x);
            int z = CellZ(position.z);
            int cellId = CellId(x, z);
            if (_decorCells[cellId] == null)
            {
                _decorCells[cellId] = new List<DecorPlacement>();
            }
            _decorCells[cellId].Add(placement);

            if (_cellStates[cellId] == CellState.Live)
            {
                MaterializeDecor(placement);
            }
        }

        // PORTED_RVA: 0x4b53574
        public bool HasResourcePlacement(global::Assets.Core.Models.ResourceObjects.ResourceObjectModel model)
        {
            return _resourcePlacements.ContainsKey(model);
        }

        // PORTED_RVA: 0x4b5fdb4
        public bool RemoveResource(global::Assets.Core.Models.ResourceObjects.ResourceObjectModel model)
        {
            if (!_resourcePlacements.Remove(model, out ResourcePlacement placement))
            {
                return false;
            }

            ReleaseResource(placement);
            placement.ObjectController?.Dispose();
            placement.ObjectController = null;

            int cellId = CellId(placement.Chunk.X, placement.Chunk.Z);
            _resourceCells[cellId]?.Remove(placement);
            return true;
        }

        // PORTED_RVA: 0x4b60034
        public void RemoveGroup(string group)
        {
            if (string.IsNullOrEmpty(group))
            {
                return;
            }

            using (CollectionPool<List<ResourceObjectModel>, ResourceObjectModel>.Get(out List<ResourceObjectModel> toRemove))
            {
                foreach (KeyValuePair<ResourceObjectModel, ResourcePlacement> kv in _resourcePlacements)
                {
                    if (kv.Value.Group == group)
                    {
                        toRemove.Add(kv.Key);
                    }
                }

                foreach (ResourceObjectModel model in toRemove)
                {
                    RemoveResource(model);
                }

                for (int c = 0; c < _decorCells.Length; c++)
                {
                    List<DecorPlacement> list = _decorCells[c];
                    if (list == null)
                    {
                        continue;
                    }

                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        DecorPlacement placement = list[i];
                        if (placement.Group != group)
                        {
                            continue;
                        }

                        ReleaseDecor(placement);
                        list.RemoveAt(i);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4b6065c
        public void Update()
        {
            UpdateStreaming(_materializeCellsPerFrame, _releaseCellsPerFrame);
        }

        // PORTED_RVA: 0x4b6073c
        public void FillImmediate()
        {
            UpdateStreaming(int.MaxValue, int.MaxValue);
        }

        // PORTED_RVA: 0x4b60664
        private void UpdateStreaming(int materializeCellsBudget, int releaseCellsBudget)
        {
            Camera camera = _locationController.BattleController?.CameraSystemController?.LocationCamera;
            if (camera == null)
            {
                return;
            }

            if (UpdateVisibleRect(camera))
            {
                materializeCellsBudget = int.MaxValue;
                releaseCellsBudget = int.MaxValue;
            }

            ProcessQueues(materializeCellsBudget, releaseCellsBudget);
        }

        // PORTED_RVA: 0x4b60748
        private bool UpdateVisibleRect(global::UnityEngine.Camera camera)
        {
            ComputeFootprint(camera, out Vector2 min, out Vector2 max);
            if (!ScanInputsChanged())
            {
                return false;
            }

            int minX = CellX(min.x - _enterMargin);
            int minZ = CellZ(min.y - _enterMargin);
            int maxX = CellX(max.x + _enterMargin);
            int maxZ = CellZ(max.y + _enterMargin);

            bool jumped = _hasRect && (minX > _maxCellX || maxX < _minCellX || minZ > _maxCellZ || maxZ < _minCellZ);

            _minCellX = minX;
            _minCellZ = minZ;
            _maxCellX = maxX;
            _maxCellZ = maxZ;
            _hasRect = true;

            for (int z = minZ; z <= maxZ; z++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (!CellVisible(x, z, _enterMargin))
                    {
                        continue;
                    }

                    int cellId = CellId(x, z);
                    CellState state = _cellStates[cellId];
                    if (state == CellState.PendingOut)
                    {
                        _cellStates[cellId] = CellState.Live;
                    }
                    else if (state == CellState.Empty)
                    {
                        _cellStates[cellId] = CellState.PendingIn;
                        _pendingIn.Enqueue(cellId);
                        _activeCells.Add(cellId);
                    }
                }
            }

            for (int i = _activeCells.Count - 1; i >= 0; i--)
            {
                int cellId = _activeCells[i];
                int z = cellId / _cellsX;
                int x = cellId - z * _cellsX;
                if (!CellVisible(x, z, _enterMargin + _cellSize * 0.5f))
                {
                    CellState state = _cellStates[cellId];
                    if (state == CellState.Live)
                    {
                        _cellStates[cellId] = CellState.PendingOut;
                        _pendingOut.Enqueue(cellId);
                    }
                    else if (state == CellState.PendingIn)
                    {
                        _cellStates[cellId] = CellState.Empty;
                        RemoveActiveCellAt(i);
                    }
                }
            }

            return jumped;
        }

        // PORTED_RVA: 0x4b60fb0
        private bool ScanInputsChanged()
        {
            if (_hasScan)
            {
                float adx = _anchor.x - _lastScanAnchor.x;
                float ady = _anchor.y - _lastScanAnchor.y;
                if (adx * adx + ady * ady <= 0.25f)
                {
                    bool changed = false;
                    for (int i = 0; i < 4; i++)
                    {
                        float dx = _footprintQuad[i].x - _lastScanQuad[i].x;
                        float dy = _footprintQuad[i].y - _lastScanQuad[i].y;
                        if (dx * dx + dy * dy > 0.25f)
                        {
                            changed = true;
                            break;
                        }
                    }

                    if (!changed)
                    {
                        return false;
                    }
                }
            }

            _lastScanAnchor = _anchor;
            for (int i = 0; i < 4; i++)
            {
                _lastScanQuad[i] = _footprintQuad[i];
            }
            _hasScan = true;
            return true;
        }

        // PORTED_RVA: 0x4b610b4
        private bool CellVisible(int x, int z, float expand)
        {
            float centerX = (x - _cellsX * 0.5f + 0.5f) * _cellSize;
            float centerZ = (z - _cellsZ * 0.5f + 0.5f) * _cellSize;
            float halfExtent = _cellSize * 0.5f + expand;
            float minX = centerX - halfExtent;
            float minZ = centerZ - halfExtent;
            float maxX = centerX + halfExtent;
            float maxZ = centerZ + halfExtent;

            float clampedX = Mathf.Clamp(_anchor.x, minX, maxX);
            float clampedZ = Mathf.Clamp(_anchor.y, minZ, maxZ);
            float dx = clampedX - _anchor.x;
            float dz = clampedZ - _anchor.y;
            if (dx * dx + dz * dz <= _minimapRadius * _minimapRadius)
            {
                return true;
            }

            return RectIntersectsQuad(minX, minZ, maxX, maxZ, _footprintQuad);
        }

        // PORTED_RVA: 0x4b61298
        private static bool RectIntersectsQuad(float minX, float minZ, float maxX, float maxZ, global::UnityEngine.Vector2[] quad)
        {
            float qMinX = quad[0].x;
            float qMaxX = quad[0].x;
            float qMinZ = quad[0].y;
            float qMaxZ = quad[0].y;
            for (int i = 1; i < 4; i++)
            {
                Vector2 v = quad[i];
                if (v.x < qMinX) qMinX = v.x;
                if (v.x > qMaxX) qMaxX = v.x;
                if (v.y < qMinZ) qMinZ = v.y;
                if (v.y > qMaxZ) qMaxZ = v.y;
            }

            if (qMaxX < minX || qMinX > maxX || qMaxZ < minZ || qMinZ > maxZ)
            {
                return false;
            }

            float rectCenterX = (minX + maxX) * 0.5f;
            float rectCenterZ = (minZ + maxZ) * 0.5f;
            float rectHalfX = (maxX - minX) * 0.5f;
            float rectHalfZ = (maxZ - minZ) * 0.5f;

            for (int i = 0; i < 4; i++)
            {
                Vector2 a = quad[i];
                Vector2 b = quad[(i + 1) & 3];
                float nx = a.y - b.y;
                float nz = b.x - a.x;

                float rectCenterProj = rectCenterX * nx + rectCenterZ * nz;
                float rectRadius = rectHalfX * Mathf.Abs(nx) + rectHalfZ * Mathf.Abs(nz);

                float qMin = float.MaxValue;
                float qMax = float.MinValue;
                for (int j = 0; j < 4; j++)
                {
                    float p = nx * quad[j].x + nz * quad[j].y;
                    if (p < qMin) qMin = p;
                    if (p > qMax) qMax = p;
                }

                if (rectCenterProj - rectRadius > qMax || rectCenterProj + rectRadius < qMin)
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4b60aa0
        private void ProcessQueues(int materializeCellsBudget, int releaseCellsBudget)
        {
            int released = 0;
            while (released < releaseCellsBudget && _pendingOut.Count > 0)
            {
                int cellId = _pendingOut.Dequeue();
                if (_cellStates[cellId] != CellState.PendingOut)
                {
                    continue;
                }

                ReleaseCell(cellId);
                _cellStates[cellId] = CellState.Empty;
                RemoveActiveCell(cellId);
                released++;
            }

            int materialized = 0;
            while (materialized < materializeCellsBudget && _pendingIn.Count > 0)
            {
                int cellId = _pendingIn.Dequeue();
                if (_cellStates[cellId] != CellState.PendingIn)
                {
                    continue;
                }

                MaterializeCell(cellId);
                _cellStates[cellId] = CellState.Live;
                materialized++;
            }
        }

        // PORTED_RVA: 0x4b61740
        private void MaterializeCell(int cellId)
        {
            List<ResourcePlacement> resources = _resourceCells[cellId];
            if (resources != null)
            {
                foreach (ResourcePlacement placement in resources)
                {
                    if (placement.View == null)
                    {
                        MaterializeResource(placement);
                    }
                }
            }

            List<DecorPlacement> decors = _decorCells[cellId];
            if (decors != null)
            {
                foreach (DecorPlacement placement in decors)
                {
                    if (placement.Instance == null)
                    {
                        MaterializeDecor(placement);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4b61440
        private void ReleaseCell(int cellId)
        {
            List<ResourcePlacement> resources = _resourceCells[cellId];
            if (resources != null)
            {
                foreach (ResourcePlacement placement in resources)
                {
                    ReleaseResource(placement);
                }
            }

            List<DecorPlacement> decors = _decorCells[cellId];
            if (decors != null)
            {
                foreach (DecorPlacement placement in decors)
                {
                    ReleaseDecor(placement);
                }
            }
        }

        // PORTED_RVA: 0x4b5f584
        private void MaterializeResource(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming.ResourcePlacement placement)
        {
            ResourceObjectModel model = placement.Model;
            HashSet<ResourceObjectModel> resourcesDamage = _locationController.ResourcesDamage;
            bool isDamaged = resourcesDamage != null && resourcesDamage.Contains(model);
            if (!isDamaged && model.Amount < 1)
            {
                return;
            }

            LocationResourceController controller = RentResource(placement.Prefab);
            LocationControllerChunkResource chunkResource = placement.Chunk.GetOrCreateChunkResource(placement.ResourceType, placement.LayerName);
            chunkResource.Attach(controller.gameObject);
            controller.SetExternalLocationObjectController(placement.ObjectController);
            controller.Init(_locationController.Manager, _locationController.BattleController, placement.Chunk, model);
            controller.SetPosition(placement.Position, placement.Rotation, placement.Scale);
            _locationController.BlockedSlots?.AddSlots(controller);
            if (isDamaged)
            {
                controller.SetGathered(true, true);
            }

            _locationController.ObjectsCollection.LocationResources.Add(model, controller);
            _locationController.ObjectsCollection.AddToMain(model, controller);
            InitMinimapIcon(controller.Container.MiniMapIconLive, placement.MinimapOrder);
            InitMinimapIcon(controller.Container.MiniMapIconCustom, placement.MinimapOrder);
            InitMinimapIcon(controller.Container.MiniMapIconLoot, placement.MinimapOrder);
            chunkResource.SetMaterial(controller.Container.ResourceMaterial);
            placement.View = controller;
        }

        // PORTED_RVA: 0x4b5fec4
        private void ReleaseResource(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming.ResourcePlacement placement)
        {
            LocationResourceController view = placement.View;
            if (view == null)
            {
                return;
            }

            placement.View = null;
            if (!view.IsGathered)
            {
                _locationController.BlockedSlots?.RemoveSlots(view);
            }

            _locationController.ObjectsCollection.LocationResources.Remove(placement.Model);
            _locationController.ObjectsCollection.RemoveFromMain(placement.Model);
            if (view.Deinit())
            {
                ReturnResource(placement.Prefab, view);
            }
            else
            {
                Object.Destroy(view.gameObject);
            }
        }

        // PORTED_RVA: 0x4b61a40
        private global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController RentResource(global::UnityEngine.GameObject prefab)
        {
            if (_resourcePools.TryGetValue(prefab, out Stack<LocationResourceController> pool) && pool.Count > 0)
            {
                return pool.Pop();
            }

            return Object.Instantiate(prefab).GetComponent<LocationResourceController>();
        }

        // PORTED_RVA: 0x4b61c0c
        private void ReturnResource(global::UnityEngine.GameObject prefab, global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController controller)
        {
            controller.transform.SetParent(_poolRoot, false);
            if (!_resourcePools.TryGetValue(prefab, out Stack<LocationResourceController> pool))
            {
                pool = new Stack<LocationResourceController>();
                _resourcePools[prefab] = pool;
            }
            pool.Push(controller);
        }

        // PORTED_RVA: 0x4b5fcf0
        private void MaterializeDecor(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming.DecorPlacement placement)
        {
            GameObject instance = RentDecor(placement.Prefab);
            instance.transform.SetParent(_locationController.LocationContainer.LocationTransform, false);
            instance.transform.SetPositionAndRotation(placement.Position, placement.Rotation);
            placement.Instance = instance;
            _locationController.LocationContainer.ReflectionController?.RegisterReflectionObjects(instance);
        }

        // PORTED_RVA: 0x4b61d38
        private global::UnityEngine.GameObject RentDecor(global::UnityEngine.GameObject prefab)
        {
            if (_decorPools.TryGetValue(prefab, out Stack<GameObject> pool) && pool.Count > 0)
            {
                return pool.Pop();
            }

            return Object.Instantiate(prefab);
        }

        // PORTED_RVA: 0x4b6058c
        private void ReleaseDecor(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming.DecorPlacement placement)
        {
            GameObject instance = placement.Instance;
            if (instance == null)
            {
                return;
            }

            placement.Instance = null;
            _locationController.LocationContainer.ReflectionController?.UnregisterReflectionObjects(instance);
            ReturnDecor(placement.Prefab, instance);
        }

        // PORTED_RVA: 0x4b61e2c
        private void ReturnDecor(global::UnityEngine.GameObject prefab, global::UnityEngine.GameObject instance)
        {
            instance.transform.SetParent(_poolRoot, false);
            if (!_decorPools.TryGetValue(prefab, out Stack<GameObject> pool))
            {
                pool = new Stack<GameObject>();
                _decorPools[prefab] = pool;
            }
            pool.Push(instance);
        }

        // PORTED_RVA: 0x4b61b54
        private static void InitMinimapIcon(global::UnityEngine.GameObject iconObject, float minimapOrder)
        {
            if (iconObject == null)
            {
                return;
            }

            if (iconObject.TryGetComponent(out MinimapIconController iconController))
            {
                iconController.AddDepth = minimapOrder;
                iconController.Init();
            }
        }

        // PORTED_RVA: 0x4b6169c
        private void RemoveActiveCell(int cellId)
        {
            for (int i = _activeCells.Count - 1; i >= 0; i--)
            {
                if (_activeCells[i] == cellId)
                {
                    RemoveActiveCellAt(i);
                    return;
                }
            }
        }

        // PORTED_RVA: 0x4b611d0
        private void RemoveActiveCellAt(int index)
        {
            int lastIndex = _activeCells.Count - 1;
            _activeCells[index] = _activeCells[lastIndex];
            _activeCells.RemoveAt(lastIndex);
        }

        // PORTED_RVA: 0x4b60c34
        private void ComputeFootprint(global::UnityEngine.Camera camera, out global::UnityEngine.Vector2 min, out global::UnityEngine.Vector2 max)
        {
            Transform camTransform = camera.transform;
            Vector3 pos = camTransform.position;
            Vector3 forward = camTransform.forward;
            Vector3 right = camTransform.right;
            Vector3 up = camTransform.up;

            float halfHeight = camera.orthographic
                ? camera.orthographicSize
                : Mathf.Tan(camera.fieldOfView * Mathf.Deg2Rad * 0.5f);
            float halfWidth = halfHeight * camera.aspect;

            _anchor = ProjectToGround(pos, forward, new Vector2(pos.x, pos.z));
            min = _anchor - Vector2.one * _minimapRadius;
            max = _anchor + Vector2.one * _minimapRadius;

            for (int i = 0; i < 4; i++)
            {
                float sx = (i & 1) == 0 ? -halfWidth : halfWidth;
                float sy = (i & 2) == 0 ? -halfHeight : halfHeight;

                Vector3 rayOrigin;
                Vector3 rayDir;
                if (camera.orthographic)
                {
                    rayOrigin = pos + right * sx + up * sy;
                    rayDir = forward;
                }
                else
                {
                    rayOrigin = pos;
                    rayDir = forward + right * sx + up * sy;
                }

                Vector2 hit = ProjectToGround(rayOrigin, rayDir, _anchor);
                Vector2 delta = hit - _anchor;
                float sqrDist = delta.x * delta.x + delta.y * delta.y;
                if (sqrDist > _maxViewDistance * _maxViewDistance)
                {
                    float scale = _maxViewDistance / Mathf.Sqrt(sqrDist);
                    hit = new Vector2(_anchor.x + delta.x * scale, _anchor.y + delta.y * scale);
                }

                _footprintQuad[QuadPerimeterOrder[i]] = hit;
                if (hit.x < min.x) min.x = hit.x;
                if (hit.y < min.y) min.y = hit.y;
                if (hit.x > max.x) max.x = hit.x;
                if (hit.y > max.y) max.y = hit.y;
            }
        }

        // PORTED_RVA: 0x4b61f58
        private global::UnityEngine.Vector2 ProjectToGround(global::UnityEngine.Vector3 origin, global::UnityEngine.Vector3 direction, global::UnityEngine.Vector2 fallbackAnchor)
        {
            if (direction.y < -0.0001f)
            {
                float t = origin.y / -direction.y;
                return new Vector2(origin.x + direction.x * t, origin.z + direction.z * t);
            }

            float horizLen = Mathf.Sqrt(direction.x * direction.x + direction.z * direction.z);
            if (horizLen < 0.0001f)
            {
                return fallbackAnchor;
            }

            float scale = _maxViewDistance / horizLen;
            return new Vector2(fallbackAnchor.x + direction.x * scale, fallbackAnchor.y + direction.z * scale);
        }

        // PORTED_RVA: 0x4b5fac4
        private int CellX(float worldX)
        {
            int x = Mathf.RoundToInt(worldX / _cellSize + _cellsX * 0.5f - 0.5f);
            return Mathf.Clamp(x, 0, _cellsX - 1);
        }

        // PORTED_RVA: 0x4b5fbdc
        private int CellZ(float worldZ)
        {
            int z = Mathf.RoundToInt(worldZ / _cellSize + _cellsZ * 0.5f - 0.5f);
            return Mathf.Clamp(z, 0, _cellsZ - 1);
        }

        // PORTED_RVA: 0x4b5f578
        private int CellId(int x, int z)
        {
            return x + _cellsX * z;
        }
    }
}
