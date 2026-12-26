// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerObjectsCollection
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Location.Campfires;
using Assets.Core.Game.Battle.Location.Triggers;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.LocationCampfires;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerObjectsCollection : global::System.IDisposable
    {
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Users.LocationObject.ILocationObject, global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController> _mainControllers = new Dictionary<ILocationObject, ILocationObjectViewController>();
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Users.LocationObject.ILocationObject, global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController> _allControllers = new Dictionary<ILocationObject, ILocationObjectViewController>();
        public readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Users.LocationObject.ILocationObject, global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController> LocationDecors = new Dictionary<ILocationObject, LocationDecorController>();
        public readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.LootObjects.LootObjectModel, global::Assets.Core.Game.Battle.Location.Generation.LocationChestController> LocationLoots = new Dictionary<LootObjectModel, LocationChestController>();
        public readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.DragBoxObjects.DragBoxObjectModel, global::Assets.Core.Game.Battle.Location.Generation.DragBoxController> LocationDragBoxes = new Dictionary<DragBoxObjectModel, DragBoxController>();
        public readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.ResourceObjects.ResourceObjectModel, global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController> LocationResources = new Dictionary<ResourceObjectModel, LocationResourceController>();
        public readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Transport.TransportModel, global::Assets.Core.Game.Battle.Transport.GeneralTransportController> LocationTransports = new Dictionary<TransportModel, GeneralTransportController>();
        public readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.LocationCampfires.LocationCampfire, global::Assets.Core.Game.Battle.Location.Campfires.CampfireController> LocationCampfires = new Dictionary<LocationCampfire, CampfireController>();
        public readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Users.LocationObject.ILocationObject, global::Assets.Core.Game.Battle.Location.Triggers.LocationTriggerController> LocationTriggers = new Dictionary<ILocationObject, global::Assets.Core.Game.Battle.Location.Triggers.LocationTriggerController>();
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Users.LocationObject.LocationObjectModel, global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController>> _lyingLocationObjects = new Dictionary<LocationObjectModel, KeyValuePair<GameObject, ILocationObjectController>>();
        private readonly global::ReflectionController _reflectionController;

        // PORTED_RVA: 0x4b5e65c
        // PORTED_RVA: 0x4b5e70c
        public event global::System.Action<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController>> OnLyingAdded;

        // PORTED_RVA: 0x4b5e7bc
        // PORTED_RVA: 0x4b5e86c
        public event global::System.Action<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController>> OnLyingRemoved;

        public global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Models.Users.LocationObject.LocationObjectModel, global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController>>> LyingObjectValuesCollection
        {
            // PORTED_RVA: 0x4b5d5c0
            get => _lyingLocationObjects;
        }

        // PORTED_RVA: 0x4b5d5c8
        public LocationControllerObjectsCollection(global::ReflectionController reflectionController = default)
        {
            _reflectionController = reflectionController;
        }

        // PORTED_RVA: 0x4b597b8
        public void AddToMain(global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController viewController)
        {
            AddToChild(locationObject, viewController);
            _mainControllers.Add(locationObject, viewController);
        }

        // PORTED_RVA: 0x4b5d900
        public void AddToChild(global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController viewController)
        {
            _allControllers.Add(locationObject, viewController);
            if (viewController is Component component && !(viewController is BuilderStructureControllerBase))
            {
                _reflectionController?.RegisterReflectionObjects(component.gameObject);
            }
        }

        // PORTED_RVA: 0x4b5cbec
        public void RemoveFromMain(global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject)
        {
            RemoveFromChild(locationObject);
            _mainControllers.Remove(locationObject);
        }

        // PORTED_RVA: 0x4b5da14
        public void RemoveFromChild(global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject)
        {
            if (_allControllers.TryGetValue(locationObject, out ILocationObjectViewController controller) &&
                controller is Component component)
            {
                _reflectionController?.UnregisterReflectionObjects(component.gameObject);
            }
            _allControllers.Remove(locationObject);
        }

        // PORTED_RVA: 0x672e8fc
        public T GetViewController<T>(global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject) where T : global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController
        {
            return (T)_allControllers[locationObject];
        }

        // PORTED_RVA: 0x672eac4
        public bool TryGetViewController<T>(global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, out T viewController) where T : global::Assets.Core.Models.Users.LocationObject.View.ILocationObjectViewController
        {
            if (_allControllers.TryGetValue(locationObject, out ILocationObjectViewController controller) &&
                controller is T typed)
            {
                viewController = typed;
                return true;
            }

            viewController = default;
            return false;
        }

        // PORTED_RVA: 0x4b5db14
        public void Dispose()
        {
            _mainControllers.Clear();
            _allControllers.Clear();

            foreach (KeyValuePair<ResourceObjectModel, LocationResourceController> pair in LocationResources)
            {
                pair.Value.Dispose();
            }
            LocationResources.Clear();

            foreach (KeyValuePair<LootObjectModel, LocationChestController> pair in LocationLoots)
            {
                pair.Value.Dispose();
            }
            LocationLoots.Clear();

            foreach (KeyValuePair<DragBoxObjectModel, DragBoxController> pair in LocationDragBoxes)
            {
                pair.Value.Dispose();
            }
            LocationDragBoxes.Clear();

            foreach (LocationDecorController decor in LocationDecors.Values)
            {
                decor.Dispose();
            }
            LocationDecors.Clear();

            foreach (KeyValuePair<TransportModel, GeneralTransportController> pair in LocationTransports)
            {
                pair.Value.Dispose();
            }
            LocationTransports.Clear();

            foreach (KeyValuePair<LocationCampfire, CampfireController> pair in LocationCampfires)
            {
                pair.Value.Dispose();
            }
            LocationCampfires.Clear();

            foreach (KeyValuePair<ILocationObject, global::Assets.Core.Game.Battle.Location.Triggers.LocationTriggerController> pair in LocationTriggers)
            {
                pair.Value.Dispose();
            }
            LocationTriggers.Clear();

            foreach (KeyValuePair<LocationObjectModel, KeyValuePair<GameObject, ILocationObjectController>> pair in _lyingLocationObjects)
            {
                pair.Value.Value.Dispose();
                UnityEngine.Object.Destroy(pair.Value.Key);
            }
            _lyingLocationObjects.Clear();

            OnLyingAdded = null;
            OnLyingRemoved = null;
        }

        // PORTED_RVA: 0x4b5b500
        public void AddLyingLocationObject(global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObjectModel, global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController> pair)
        {
            _lyingLocationObjects.Add(locationObjectModel, pair);
            _allControllers.Add(locationObjectModel, pair.Value);
            _reflectionController?.RegisterReflectionObjects(pair.Key);
            OnLyingAdded?.Invoke(pair);
        }

        // PORTED_RVA: 0x4b5b3a0
        public global::System.Collections.Generic.KeyValuePair<global::UnityEngine.GameObject, global::Assets.Core.Models.Users.LocationObject.ILocationObjectController> GetLyingLocationObjectPair(global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObjectModel)
        {
            return _lyingLocationObjects[locationObjectModel];
        }

        // PORTED_RVA: 0x4b5b3f8
        public bool RemoveLyingLocationObject(global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObjectModel)
        {
            if (!_lyingLocationObjects.ContainsKey(locationObjectModel))
            {
                return false;
            }

            KeyValuePair<GameObject, ILocationObjectController> pair = _lyingLocationObjects[locationObjectModel];
            _reflectionController?.UnregisterReflectionObjects(pair.Key);
            _lyingLocationObjects.Remove(locationObjectModel);
            OnLyingRemoved?.Invoke(pair);
            return true;
        }
    }
}
