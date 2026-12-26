// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.LocationNavMeshStampRebuilder
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Users.LocationObject;
using Unity.AI.Navigation;
using UnityEngine;

namespace Location.GeneratorController.NavMeshBaking
{
    public sealed class LocationNavMeshStampRebuilder : BaseCoreController
    {
        private readonly LocationController _locationController;
        private readonly GeneratorController _generatorController;
        private readonly NavMeshSurface _surface;

        // PORTED_RVA: 0x559cf40
        public LocationNavMeshStampRebuilder(LocationController locationController, GeneratorController generatorController, NavMeshSurface surface)
        {
            _locationController = locationController;
            _generatorController = generatorController;
            _surface = surface;
        }

        // PORTED_RVA: 0x559cfa0
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x559cfa4
        private void Attach()
        {
            _locationController.ObjectsCollection.OnLyingAdded += OnLyingObjectAdded;
            _locationController.ObjectsCollection.OnLyingRemoved += OnLyingObjectRemoved;
        }

        // PORTED_RVA: 0x559d08c
        private void Detach()
        {
            _locationController.ObjectsCollection.OnLyingAdded -= OnLyingObjectAdded;
            _locationController.ObjectsCollection.OnLyingRemoved -= OnLyingObjectRemoved;
        }

        // PORTED_RVA: 0x559d174
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x559d178
        private void OnLyingObjectAdded(KeyValuePair<GameObject, ILocationObjectController> lyingObject)
        {
            if (HasBakedStamp(lyingObject.Key) && _generatorController.NavMeshStampRegistry.RegisterRoot(lyingObject.Key))
            {
                Rebuild();
            }
        }

        // PORTED_RVA: 0x559d1f0
        private static bool HasBakedStamp(GameObject root)
        {
            return root != null && root.TryGetComponent(out PrefabNavMeshBaker baker) && baker.StampData != null && baker.StampData.HasData;
        }

        // PORTED_RVA: 0x559d354
        private void OnLyingObjectRemoved(KeyValuePair<GameObject, ILocationObjectController> lyingObject)
        {
            if (_generatorController.NavMeshStampRegistry.UnregisterRoot(lyingObject.Key))
            {
                Rebuild();
            }
        }

        // PORTED_RVA: 0x559d30c
        private void Rebuild()
        {
            _generatorController.RebuildNavMesh(_surface);
        }
    }
}
