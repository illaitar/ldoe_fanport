// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerBlockedSlots
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Builder.BuilderGridHelpers;
using Assets.Core.Game.Battle.Location.Campfires;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerBlockedSlots : global::System.IDisposable
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController _locationController;
        private readonly global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.FoundationGridHelper _foundationHelper;
        private readonly global::System.Collections.Generic.Dictionary<int, int> _builderBlockedSlots = new Dictionary<int, int>();

        // PORTED_RVA: 0x4b26454
        public LocationControllerBlockedSlots(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _locationController = locationController;
            _foundationHelper = new FoundationGridHelper(_locationController.LocationModel.Description);
        }

        // PORTED_RVA: 0x4b276dc
        public void Init()
        {
            _builderBlockedSlots.Clear();

            foreach (CampfireController campfire in _locationController.ObjectsCollection.LocationCampfires.Values)
            {
                if (campfire.Container.ResourceChecker != null)
                {
                    AddSlot(campfire.Container.ResourceChecker);
                }
            }

            foreach (LocationChestController chest in _locationController.ObjectsCollection.LocationLoots.Values)
            {
                if (chest.Container.ResourceChecker != null)
                {
                    AddSlot(chest.Container.ResourceChecker);
                }
            }

            foreach (LocationDecorController decor in _locationController.ObjectsCollection.LocationDecors.Values)
            {
                foreach (BoxCollider resourceChecker in decor.Container.ResourceCheckers)
                {
                    AddSlot(resourceChecker);
                }
            }

            foreach (LocationResourceController resource in _locationController.ObjectsCollection.LocationResources.Values)
            {
                if (resource.Container.Collider != null && resource.Container.Collider.CompareTag("BuilderObstacle"))
                {
                    AddSlot(resource.Container.Collider);
                }
            }

            foreach (KeyValuePair<LocationObjectModel, KeyValuePair<GameObject, ILocationObjectController>> pair in _locationController.ObjectsCollection.LyingObjectValuesCollection)
            {
                TryAddLyingObject(pair.Value);
            }

            _locationController.ObjectsCollection.OnLyingAdded += OnLyinngAdded;
            _locationController.ObjectsCollection.OnLyingRemoved += OnLyinngRemove;
        }

        // PORTED_RVA: 0x4b282cc
        private void TryAddLyingObject(global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController> locationResourceController)
        {
            Collider[] objectResourceCheckers = locationResourceController.Value.Container.ObjectResourceCheckers;
            if (objectResourceCheckers == null)
            {
                return;
            }

            for (int i = 0; i < objectResourceCheckers.Length; i++)
            {
                Collider collider = objectResourceCheckers[i];
                if (collider != null)
                {
                    AddSlot(collider);
                }
            }
        }

        // PORTED_RVA: 0x4b28488
        private void TryRemoveLyingObject(global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController> locationResourceController)
        {
            Collider[] objectResourceCheckers = locationResourceController.Value.Container.ObjectResourceCheckers;
            if (objectResourceCheckers == null)
            {
                return;
            }

            for (int i = 0; i < objectResourceCheckers.Length; i++)
            {
                Collider collider = objectResourceCheckers[i];
                if (collider != null)
                {
                    RemoveCollider(collider);
                }
            }
        }

        // PORTED_RVA: 0x4b28728
        private void OnLyinngRemove(global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController> obj)
        {
            TryRemoveLyingObject(obj);
        }

        // PORTED_RVA: 0x4b2872c
        private void OnLyinngAdded(global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController> obj)
        {
            TryAddLyingObject(obj);
        }

        // PORTED_RVA: 0x4b281e0
        private void AddSlot(global::UnityEngine.Collider collider, int offset = 0)
        {
            Bounds bounds = collider.bounds;
            BuilderCellCoords min = GetGridCellCoords(bounds.min, offset);
            BuilderCellCoords max = GetGridCellCoords(bounds.max, offset);
            for (int x = min.X; x <= max.X; x++)
            {
                for (int z = min.Z; z <= max.Z; z++)
                {
                    AddSlot(x, z);
                }
            }
        }

        // PORTED_RVA: 0x4b28784
        private void AddSlot(int x, int z)
        {
            int key = Key(x, z);
            if (_builderBlockedSlots.ContainsKey(key))
            {
                _builderBlockedSlots[key] = _builderBlockedSlots[key] + 1;
            }
            else
            {
                _builderBlockedSlots.Add(key, 1);
            }
        }

        // PORTED_RVA: 0x4b2888c
        public void AddSlots(global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController locationResourceController)
        {
            Collider collider = locationResourceController.Container.Collider;
            if (collider != null && collider.CompareTag("BuilderObstacle"))
            {
                AddSlot(collider);
            }
        }

        // PORTED_RVA: 0x4b2894c
        public void RemoveSlots(global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController locationResourceController)
        {
            Collider collider = locationResourceController.Container.Collider;
            if (collider != null && collider.CompareTag("BuilderObstacle"))
            {
                RemoveCollider(collider);
            }
        }

        // PORTED_RVA: 0x4b28640
        private void RemoveCollider(global::UnityEngine.Collider collider)
        {
            Bounds bounds = collider.bounds;
            BuilderCellCoords min = GetGridCellCoords(bounds.min);
            BuilderCellCoords max = GetGridCellCoords(bounds.max);
            for (int x = min.X; x <= max.X; x++)
            {
                for (int z = min.Z; z <= max.Z; z++)
                {
                    RemoveSlot(x, z);
                }
            }
        }

        // PORTED_RVA: 0x4b28a08
        private void RemoveSlot(int x, int z)
        {
            int key = Key(x, z);
            if (!_builderBlockedSlots.ContainsKey(key))
            {
                return;
            }

            _builderBlockedSlots[key] = _builderBlockedSlots[key] - 1;
            if (_builderBlockedSlots[key] <= 0)
            {
                _builderBlockedSlots.Remove(key);
            }
        }

        // PORTED_RVA: 0x4b28b20
        public bool CheckSlot(global::Assets.Core.Game.Battle.Builder.BuilderCellCoords cellCoords)
        {
            return _builderBlockedSlots.ContainsKey(Key(cellCoords.X, cellCoords.Z));
        }

        // PORTED_RVA: 0x4b28730
        private global::Assets.Core.Game.Battle.Builder.BuilderCellCoords GetGridCellCoords(global::UnityEngine.Vector3 position, int itemOffset = 0)
        {
            BuilderCellCoords coords = _foundationHelper.GetGridCellCoords(position);
            return new BuilderCellCoords(coords.X + itemOffset, coords.Z + itemOffset);
        }

        // PORTED_RVA: 0x4b28880
        private int Key(int x, int z)
        {
            return z + x * 1000;
        }

        // PORTED_RVA: 0x4b21a78
        public void Dispose()
        {
            _locationController.ObjectsCollection.OnLyingAdded -= OnLyinngAdded;
            _locationController.ObjectsCollection.OnLyingRemoved -= OnLyinngRemove;
            _builderBlockedSlots.Clear();
        }
    }
}
