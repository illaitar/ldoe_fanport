// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorResources
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.ResourceObjects.Views;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class LocationControllerGeneratorResources
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController _locationController;
        private readonly global::Assets.Core.Manager.LoadManager _loadManager;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlots _objectSlots;
        private readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, global::UnityEngine.Bounds> _prefabBounds = new Dictionary<GameObject, Bounds>();

        // PORTED_RVA: 0x4b4c8dc
        public LocationControllerGeneratorResources(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlots objectSlots)
        {
            _locationController = locationController;
            _loadManager = locationController.Manager.LoadManager;
            _objectSlots = objectSlots;
        }

        // PORTED_RVA: 0x4b4dc40
        // PORTED_RVA: 0x4b520dc
        public void GenerateResources(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            foreach (KeyValuePair<string, ResourceObjectView> pair in locationController.Manager.References.ResourceObjectViews)
            {
                string resourceType = pair.Key;
                ResourceObjectView resourceView = pair.Value;
                if (!locationController.LocationModel.ResourceObjects.ContainsKey(resourceType))
                {
                    continue;
                }

                List<Vector4> places = GetLocationScenarioPlaces(locationController, resourceType);
                GenerateResources(locationController, resourceType, resourceView, places);
                CollectionPool<List<Vector4>, Vector4>.Release(places);
            }

            RemoveUnplacedResources(locationController);

            static List<Vector4> GetLocationScenarioPlaces(LocationController lc, string resType)
            {
                List<Vector4> result = CollectionPool<List<Vector4>, Vector4>.Get();
                foreach ((LocationSpawnScenario scenario, string pointOfInterestId) in lc.LocationModel.ActiveScenarios.Values)
                {
                    if (!scenario.ResourceObjects.TryGetValue(resType, out SimpleObjectGenerateDescription desc))
                    {
                        continue;
                    }

                    double amount = desc.Amount.Generate(lc.Manager.Player);
                    for (int i = 0; i < amount && i < desc.Places.Count; i++)
                    {
                        LocationObjectPlaceDescription place = desc.Places[i];
                        Vector3 adjustedPos = lc.LocationModel.AdjustPositionRelativeToPointOfInterest(place.Place, pointOfInterestId, true);
                        float adjustedRot = lc.LocationModel.AdjustRotationRelativeToPointOfInterest(place.Place.y, pointOfInterestId);
                        result.Add(new Vector4(adjustedPos.x, adjustedRot, adjustedPos.z, place.Height));
                    }
                }

                if (lc.ViewDescription.ResourceObjectsPlaces.TryGetValue(resType, out List<Vector4> viewPlaces))
                {
                    result.AddRange(viewPlaces);
                }

                return result;
            }
        }

        // PORTED_RVA: 0x4b52e60
        public void GenerateResources(global::System.Collections.Generic.IReadOnlyList<global::System.ValueTuple<global::Assets.Core.Models.ResourceObjects.ResourceObjectModel, global::UnityEngine.Vector4, float>> resources)
        {
            foreach ((ResourceObjectModel resourceModel, Vector4 place, float height) in resources)
            {
                ResourceObjectView view = _locationController.Manager.References.ResourceObjectViews[resourceModel.Id];
                TryGenerateResourceInPlace(_locationController, resourceModel.Id, view, place, resourceModel, height);
            }

            RemoveUnplacedResources(_locationController);
        }

        // PORTED_RVA: 0x4b5296c
        private static void RemoveUnplacedResources(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            using (CollectionPool<List<ResourceObjectModel>, ResourceObjectModel>.Get(out List<ResourceObjectModel> unplaced))
            {
                foreach (ResourceObjectModel resource in locationController.LocationModel.ResourceObjects)
                {
                    if (!locationController.Streaming.HasResourcePlacement(resource))
                    {
                        unplaced.Add(resource);
                    }
                }

                foreach (ResourceObjectModel resource in unplaced)
                {
                    resource.Amount = 0;
                }
            }
        }

        // PORTED_RVA: 0x4b535cc
        public void RestoreResources()
        {
            using (CollectionPool<List<(ResourceObjectModel, Vector4, float)>, (ResourceObjectModel, Vector4, float)>.Get(out List<(ResourceObjectModel, Vector4, float)> resources))
            {
                foreach (ResourceObjectModel resource in _locationController.LocationModel.ResourceObjects)
                {
                    Vector4 place = new Vector4(resource.Position.x, resource.Rotation, resource.Position.z, 0f);
                    resources.Add((resource, place, resource.Height));
                }

                GenerateResources(resources);
            }
        }

        // PORTED_RVA: 0x4b5258c
        private void GenerateResources(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, string resourceType, global::Assets.Core.Models.ResourceObjects.Views.ResourceObjectView resourceView, global::System.Collections.Generic.List<global::UnityEngine.Vector4> places)
        {
            Vector2 scaleRange = resourceView.Scale;
            List<string> addressables = resourceView.Addressables;
            string customSceneLayerName = resourceView.CustomSceneLayerName;
            Vector2 rotationRange = resourceView.Rotation;
            Vector2 translateRange = resourceView.Translate;

            Queue<ResourceObjectModel> queue = new Queue<ResourceObjectModel>(locationController.LocationModel.ResourceObjects[resourceType]);
            GenerateResourcesInPlaces(locationController, resourceType, ref queue, places, resourceView);

            int remainingCount = queue.Count;
            if (remainingCount <= 0)
            {
                return;
            }

            _objectSlots.SortResourceSlotsBySetZone(resourceView.SetZoneA);
            _objectSlots.SetRandomDefaultResourceSlot();

            for (int i = 0; i < remainingCount; i++)
            {
                LocationControllerGeneratorObjectSlot slot = _objectSlots.GetRandomResourcesSlot();
                Vector3 dir = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f) * Vector3.forward;
                float dist = UnityEngine.Random.Range(translateRange.x, translateRange.y);
                Vector3 position = locationController.TryPutOnTheGround(slot.Chunk.Position + slot.Position + dir * dist);
                Quaternion rotation = Quaternion.Euler(0f, UnityEngine.Random.Range(rotationRange.x, rotationRange.y), 0f);
                Vector3 scale = Vector3.one * UnityEngine.Random.Range(scaleRange.x, scaleRange.y);
                string prefab = addressables[UnityEngine.Random.Range(0, addressables.Count)];
                ResourceObjectModel model = GetResource(
                    queue,
                    locationController.ViewDescription.GroundType == LocationGroundType.LegacySwamp,
                    position.y < 0f);
                InstantiateResource(
                    locationController,
                    model,
                    slot.Chunk,
                    prefab,
                    position,
                    rotation,
                    scale,
                    slot.Order,
                    resourceType,
                    customSceneLayerName);
            }
        }

        // PORTED_RVA: 0x4b53a60
        private void GenerateResourcesInPlaces(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, string resourceType, ref global::System.Collections.Generic.Queue<global::Assets.Core.Models.ResourceObjects.ResourceObjectModel> resources, global::System.Collections.Generic.List<global::UnityEngine.Vector4> places, global::Assets.Core.Models.ResourceObjects.Views.ResourceObjectView resourceView)
        {
            foreach (Vector4 place in places)
            {
                if (resources.Count < 1)
                {
                    break;
                }

                ResourceObjectModel model = GetResource(
                    resources,
                    locationController.ViewDescription.GroundType == LocationGroundType.LegacySwamp,
                    false);
                TryGenerateResourceInPlace(locationController, resourceType, resourceView, place, model);
            }
        }

        // PORTED_RVA: 0x4b531d4
        private void TryGenerateResourceInPlace(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, string resourceType, global::Assets.Core.Models.ResourceObjects.Views.ResourceObjectView resourceView, global::UnityEngine.Vector4 place, global::Assets.Core.Models.ResourceObjects.ResourceObjectModel resourceModel, float height = 0f)
        {
            string customSceneLayerName = resourceView.CustomSceneLayerName;
            Vector2 scaleRange = resourceView.Scale;
            List<string> addressables = resourceView.Addressables;

            LocationControllerChunk chunk = locationController.GetChunk(new Vector2(place.x, place.z));
            if (chunk == null)
            {
                return;
            }

            Quaternion rotation = Quaternion.Euler(0f, place.y, 0f);
            float scaleValue = place.w;
            if (Mathf.Approximately(0f, scaleValue))
            {
                scaleValue = UnityEngine.Random.Range(scaleRange.x, scaleRange.y);
            }
            Vector3 scale = Vector3.one * scaleValue;
            string prefab = addressables[UnityEngine.Random.Range(0, addressables.Count)];

            float chunkScale = locationController.Description.ChunkScale;
            int gridRes = _objectSlots.ObjectsGridResolution;
            float orderX = Mathf.CeilToInt((place.x - chunk.Position.x + chunkScale * -0.5f) / chunkScale * gridRes);
            float orderZ = Mathf.CeilToInt((place.z - chunk.Position.z + chunkScale * -0.5f) / chunkScale * gridRes);
            float minimapOrder = orderX + gridRes * (chunk.X - 1) + (orderZ + (chunk.Z - 1) * gridRes);

            InstantiateResource(
                locationController,
                resourceModel,
                chunk,
                prefab,
                new Vector3(place.x, height, place.z),
                rotation,
                scale,
                minimapOrder,
                resourceType,
                customSceneLayerName);
        }

        // PORTED_RVA: 0x4b53f20
        private void InstantiateResource(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Models.ResourceObjects.ResourceObjectModel resourceModel, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk, string instancePrefab, global::UnityEngine.Vector3 instancePosition, global::UnityEngine.Quaternion instanceRotation, global::UnityEngine.Vector3 instanceScale, float instanceMinimapOrder, string resourceType, string resourceLayer)
        {
            if (resourceModel == null || resourceModel.Amount < 1)
            {
                return;
            }

            GameObject prefab = _loadManager.GetLoader(LoaderType.Other).GetLoadedOrGet<GameObject>(instancePrefab);
            resourceModel.SetPosition(instancePosition, instanceRotation.eulerAngles.y);
            resourceModel.SetBounds(GetPlacementBounds(prefab, instancePosition));
            locationController.Streaming.AddResource(
                resourceModel,
                prefab,
                chunk,
                instancePosition,
                instanceRotation,
                instanceScale,
                instanceMinimapOrder,
                resourceType,
                resourceLayer);

            if (locationController.ResourcesDamage.Contains(resourceModel))
            {
                resourceModel.Amount = 0;
            }
        }

        // PORTED_RVA: 0x4b54100
        private global::UnityEngine.Bounds GetPlacementBounds(global::UnityEngine.GameObject prefab, global::UnityEngine.Vector3 instancePosition)
        {
            if (!_prefabBounds.TryGetValue(prefab, out Bounds localBounds))
            {
                localBounds = CalculatePrefabColliderBounds(prefab);
                _prefabBounds[prefab] = localBounds;
            }

            return new Bounds(instancePosition + localBounds.center, localBounds.size);
        }

        // PORTED_RVA: 0x4b545bc
        private static global::UnityEngine.Bounds CalculatePrefabColliderBounds(global::UnityEngine.GameObject prefab)
        {
            LocationResourceContainer container = prefab.GetComponent<LocationResourceContainer>();
            Collider collider = null;
            if (container != null)
            {
                collider = container.ColliderDistance != null ? container.ColliderDistance : container.Collider;
            }

            if (collider == null)
            {
                return new Bounds(Vector3.zero, Vector3.one);
            }

            Vector3 localCenter;
            Vector3 localSize;
            if (collider is BoxCollider boxCollider)
            {
                localCenter = boxCollider.center;
                localSize = boxCollider.size;
            }
            else if (collider is SphereCollider sphereCollider)
            {
                localCenter = sphereCollider.center;
                localSize = Vector3.one * (sphereCollider.radius * 2f);
            }
            else if (collider is CapsuleCollider capsuleCollider)
            {
                localCenter = capsuleCollider.center;
                float diameter = capsuleCollider.radius * 2f;
                float maxExtent = Mathf.Max(capsuleCollider.height, diameter);
                localSize = capsuleCollider.direction switch
                {
                    0 => new Vector3(maxExtent, diameter, diameter),
                    2 => new Vector3(diameter, diameter, maxExtent),
                    _ => new Vector3(diameter, maxExtent, diameter)
                };
            }
            else
            {
                return new Bounds(Vector3.zero, Vector3.one);
            }

            Matrix4x4 matrix = Matrix4x4.identity;
            for (Transform t = collider.transform; t != null && t != prefab.transform; t = t.parent)
            {
                matrix = Matrix4x4.TRS(t.localPosition, t.localRotation, t.localScale) * matrix;
            }

            Vector3 halfSize = localSize * 0.5f;
            Vector3 worldExtents = new Vector3(
                halfSize.x * Mathf.Abs(matrix.m00) + halfSize.y * Mathf.Abs(matrix.m01) + halfSize.z * Mathf.Abs(matrix.m02),
                halfSize.x * Mathf.Abs(matrix.m10) + halfSize.y * Mathf.Abs(matrix.m11) + halfSize.z * Mathf.Abs(matrix.m12),
                halfSize.x * Mathf.Abs(matrix.m20) + halfSize.y * Mathf.Abs(matrix.m21) + halfSize.z * Mathf.Abs(matrix.m22));
            Vector3 worldCenter = matrix.MultiplyPoint3x4(localCenter);
            return new Bounds(worldCenter, worldExtents * 2f);
        }

        // PORTED_RVA: 0x4b53c44
        private static global::Assets.Core.Models.ResourceObjects.ResourceObjectModel GetResource(global::System.Collections.Generic.Queue<global::Assets.Core.Models.ResourceObjects.ResourceObjectModel> resources, bool isSwamped, bool underZero)
        {
            if (!isSwamped || !underZero)
            {
                return resources.Dequeue();
            }

            using (CollectionPool<List<ResourceObjectModel>, ResourceObjectModel>.Get(out List<ResourceObjectModel> skipped))
            {
                ResourceObjectModel result = null;
                while (resources.Count > 0)
                {
                    ResourceObjectModel candidate = resources.Dequeue();
                    if (candidate.Description.PutOnWater)
                    {
                        result = candidate;
                        break;
                    }
                    skipped.Add(candidate);
                }

                for (int i = skipped.Count - 1; i >= 0; i--)
                {
                    resources.Enqueue(skipped[i]);
                }

                return result;
            }
        }
    }
}
