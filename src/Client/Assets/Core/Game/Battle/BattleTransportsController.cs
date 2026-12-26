using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.Addressable;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Location.Roads;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Battle
{
    public class BattleTransportsController
    {
        private readonly Dictionary<TransportModel, GeneralTransportController> _transportControllers;
        private readonly BattleContext _battleContext;
        private readonly LocationController _locationController;
        private readonly GameManager _manager;
        private readonly BattleController _battleController;
        private readonly List<TransportModel> _playerTransports;
        private readonly IndexedTransportModels _locationTransportModels;
        private readonly Arguments _args;
        public List<Vector3> DebugPositions = new List<Vector3>();

        public BattleTransportsController(
            GameManager manager,
            BattleController battleController,
            Dictionary<TransportModel, GeneralTransportController> transportControllers,
            LocationController locationController)
        {
            _battleController = battleController;
            _manager = manager;
            _locationController = locationController;
            _battleContext = _battleController.BattleContext;
            _transportControllers = transportControllers;
            _playerTransports = new List<TransportModel>(2);
            _locationTransportModels = _battleController.Location.LocationTransports;
            _args = new Arguments();
            _args.AddEntity("player", _manager.Player);
            _args.Set<IEntity>("location", _locationController.LocationModel);
        }

        public void Init(PlayerAndTransportPositionCalculator.Data positionsData)
        {
            DebugPositions.Clear();
            string preservedCurrent = _manager.Player.Transport.Current;
            foreach (KeyValuePair<string, PlayerAndTransportPositionCalculator.Data.TransportPositionData> item in positionsData.TransportData)
            {
                PlayerAndTransportPositionCalculator.Data.TransportPositionData data = item.Value;
                TransportModel playerTransport = _manager.Player.Transport.Get<TransportModel>(data.Id);
                CreatePlayerTransport(playerTransport, data.Position, data.Rotation, data.Arrived);
            }

            SetCurrentFromArrivedTransport(positionsData, preservedCurrent);
            LdoePlayerPrefs.SetInt("drive_transport", 0);

            _locationTransportModels.Removed += TransportRemoved;
            _locationTransportModels.Added += TransportAdded;
            foreach (TransportModel transport in _locationTransportModels.Values)
            {
                transport.OnPaintChanged += TransportPaintChanged;
            }

            if (_battleController.IsHome)
            {
                _manager.Player.Transport.ResetRide();
            }
        }

        public IEnumerator PrewarmPlayerTransportRuntimeShaders(CameraPrewarmShaders prewarmShaders)
        {
            if (prewarmShaders == null || _playerTransports.Count == 0)
            {
                yield break;
            }

            List<GameObject> prefabs = new List<GameObject>();
            HashSet<string> addedAddressables = new HashSet<string>();
            HashSet<string> otherAddressablesToRelease = new HashSet<string>();
            HashSet<string> sfxAddressablesToRelease = new HashSet<string>();
            HashSet<string> locationSurfaceIds = new HashSet<string>();
            CollectLocationSurfaceIds(locationSurfaceIds);

            BundleLoader otherLoader = _manager.LoadManager.GetLoader(LoaderType.Other);
            BundleLoader sfxLoader = _manager.LoadManager.GetLoader(LoaderType.Sfx);
            foreach (TransportModel transport in _playerTransports)
            {
                CollectDynamicTransportPrefab(transport, otherLoader, addedAddressables, otherAddressablesToRelease, prefabs);
                CollectTransportMotionSfxPrefabs(transport, locationSurfaceIds, sfxLoader, addedAddressables, sfxAddressablesToRelease, prefabs);
            }

            if (prefabs.Count == 0)
            {
                yield break;
            }

            try
            {
                yield return prewarmShaders.StartPrewarmByPrefabs(prefabs);
            }
            finally
            {
                ReleasePrewarmAddressables(otherLoader, otherAddressablesToRelease);
                ReleasePrewarmAddressables(sfxLoader, sfxAddressablesToRelease);
            }
        }

        private void SetCurrentFromArrivedTransport(PlayerAndTransportPositionCalculator.Data positionsData, string preservedCurrent)
        {
            _manager.Player.Transport.ClearCurrent();
            PlayerAndTransportPositionCalculator.Data.TransportPositionData preservedData = null;
            if (!string.IsNullOrEmpty(preservedCurrent))
            {
                positionsData.TransportData.TryGetValue(preservedCurrent, out preservedData);
                if (preservedData != null && preservedData.Arrived)
                {
                    SetCurrentById(preservedCurrent);
                    return;
                }
            }

            PlayerAndTransportPositionCalculator.Data.TransportPositionData arrivedData =
                positionsData.TransportData.Values.FirstOrDefault(data => data.Arrived);
            if (arrivedData != null)
            {
                SetCurrentById(arrivedData.Id);
            }
            else if (preservedData != null)
            {
                SetCurrentById(preservedCurrent);
            }

            void SetCurrentById(string id)
            {
                _manager.Player.Transport.SetCurrent(_manager.Player.Transport.Get<TransportModel>(id));
            }
        }

        public void CreatePlayerTransport(TransportModel playerTransport, Vector3 valuePosition, Vector3 valueRotation, bool arrived)
        {
            InstantiateTransport(playerTransport, valuePosition, valueRotation, arrived);
            _playerTransports.Add(playerTransport);
            playerTransport.OnPaintChanged += TransportPaintChanged;
        }

        private void InstantiateTransport(TransportModel transport, Vector3 position, Vector3 rotation, bool arrived)
        {
            _manager.Player.Transport.ClearCurrent();
            string addressable = _manager.References.TransportViews[transport.TransportDescription.Id]
                .PaintPatternViews[transport.PaintPattern].StaticPrefabAddressables;
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(addressable);
            GameObject instance = UnityEngine.Object.Instantiate(
                prefab,
                position,
                Quaternion.Euler(rotation),
                _battleController.LocationController.LocationContainer.LocationTransform);
            StaticTransportContainer container = instance.GetComponent<StaticTransportContainer>();
            GeneralTransportController controller = FactoryManager.Factory.Build<GeneralTransportController>(
                transport.TransportType,
                new object[] { container });
            controller.Init(_battleController, container, transport, true);
            _transportControllers.Add(transport, controller);
            transport.IsSpawnedOnLocation = true;
            _manager.Player.Transport.SetCurrent(transport);
            if (arrived)
            {
                Character.CharacterController playerController = _battleController.LocationCharactersController.Characters[_battleController.Character];
                controller.StaticTransport.AnimationController.AnimateIncoming(playerController);
            }
        }

        public void CreatePlayerTransportInPosition(string transportId, Vector3 position, Vector3 rotation)
        {
            TransportModel transport = _manager.Player.Transport.Get<TransportModel>(transportId);
            if (transport.TransportDescription.AvailableRequirement.Check(_manager.Player, _args))
            {
                CreatePlayerTransport(transport, position, rotation, false);
            }
        }

        public void ResetPlayerTransportsPosition(PlayerAndTransportPositionCalculator.Data positionsData)
        {
            foreach (KeyValuePair<string, PlayerAndTransportPositionCalculator.Data.TransportPositionData> item in positionsData.TransportData)
            {
                PlayerAndTransportPositionCalculator.Data.TransportPositionData data = item.Value;
                TransportModel transport = _manager.Player.Transport.Get<TransportModel>(data.Id);
                if (_transportControllers.TryGetValue(transport, out GeneralTransportController controller) &&
                    controller.DynamicTransportContainer == null)
                {
                    controller.StaticTransport.SetPositionAndRotation(data.Position, data.Rotation);
                }
            }
        }

        public GeneralTransportController GetTransportController(TransportModel model)
        {
            return _transportControllers[model];
        }

        private void TransportPaintChanged(TransportModel model, string oldPaint, string newPaint)
        {
            GeneralTransportController controller = _transportControllers[model];
            if (controller.TransportModel.Driver == _battleContext.Player.Character)
            {
                return;
            }

            PaintPatternViews paintPatternViews = _battleContext.References.TransportViews[model.TransportDescription.Id].PaintPatternViews;
            if (paintPatternViews[oldPaint].StaticPrefabAddressables == paintPatternViews[newPaint].StaticPrefabAddressables)
            {
                return;
            }

            GameObject oldGo = controller.StaticTransport.CachedGo;
            Vector3 position = controller.StaticTransport.CachedTransform.position;
            Quaternion rotation = controller.StaticTransport.CachedTransform.rotation;
            controller.Dispose();
            _transportControllers.Remove(model);
            UnityEngine.Object.Destroy(oldGo);

            string addressable = _manager.References.TransportViews[model.TransportDescription.Id]
                .PaintPatternViews[model.PaintPattern].StaticPrefabAddressables;
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(addressable);
            GameObject instance = UnityEngine.Object.Instantiate(
                prefab,
                position,
                rotation,
                _locationController.LocationContainer.LocationTransform);
            StaticTransportContainer container = instance.GetComponent<StaticTransportContainer>();
            GeneralTransportController newController = FactoryManager.Factory.Build<GeneralTransportController>(model.TransportType);
            newController.Init(_battleController, container, model, true);
            _transportControllers.Add(model, newController);
        }

        private void TransportAdded(IndexedCollection<TransportModel, TransportModelsContext> collection, TransportModel transportModel)
        {
            transportModel.OnPaintChanged += TransportPaintChanged;
        }

        private void TransportRemoved(IndexedCollection<TransportModel, TransportModelsContext> collection, TransportModel item)
        {
            item.OnPaintChanged -= TransportPaintChanged;
        }

        private void CollectLocationSurfaceIds(HashSet<string> surfaceIds)
        {
            if (!(_battleController.LocationModelView.ViewDescription.RoadsDescription is SurfaceRoadsDescription surfaceRoadsDescription))
            {
                return;
            }

            foreach (KeyValuePair<byte, string> kv in surfaceRoadsDescription.SurfaceCodeToId)
            {
                surfaceIds.Add(kv.Value);
            }

            if (surfaceRoadsDescription.SurfaceCodeToId.TryGetValue((byte)surfaceRoadsDescription.DefaultSurfaceCode, out string defaultSurfaceId))
            {
                surfaceIds.Add(defaultSurfaceId);
            }
        }

        private void CollectDynamicTransportPrefab(
            TransportModel transport,
            BundleLoader loader,
            HashSet<string> addedAddressables,
            HashSet<string> addressablesToRelease,
            List<GameObject> prefabs)
        {
            string addressable = _manager.References.TransportViews[transport.TransportDescription.Id]
                .PaintPatternViews[transport.PaintPattern].DynamicPrefabAddressables;
            TryAddAddressablePrefab(loader, addressable, addedAddressables, addressablesToRelease, prefabs);
        }

        private void CollectTransportMotionSfxPrefabs(
            TransportModel transport,
            HashSet<string> locationSurfaceIds,
            BundleLoader loader,
            HashSet<string> addedAddressables,
            HashSet<string> addressablesToRelease,
            List<GameObject> prefabs)
        {
            HashSet<string> surfaceIds = new HashSet<string>(locationSurfaceIds);
            if (transport.SurfaceDescription != null)
            {
                surfaceIds.Add(transport.SurfaceDescription.Id);
            }

            foreach (string surfaceId in surfaceIds)
            {
                if (_manager.References.SurfaceDescriptions.TryGetValue(surfaceId, out SurfaceDescription surfaceDescription) &&
                    surfaceDescription.TransportMotionSfxs.TryGetValue(transport.Id, out TransportMotionSfxDescription motionSfx))
                {
                    foreach (TransportSfxPoolItemDescription item in motionSfx.SfxPool.Values)
                    {
                        TryAddAddressablePrefab(loader, item.Addressable, addedAddressables, addressablesToRelease, prefabs);
                    }
                }
            }
        }

        private static void TryAddAddressablePrefab(
            BundleLoader loader,
            string addressable,
            HashSet<string> addedAddressables,
            HashSet<string> addressablesToRelease,
            List<GameObject> prefabs)
        {
            if (string.IsNullOrEmpty(addressable) || !addedAddressables.Add(addressable))
            {
                return;
            }

            GameObject prefab = loader.Get<GameObject>(addressable);
            if (prefab != null)
            {
                addressablesToRelease.Add(addressable);
                prefabs.Add(prefab);
            }
        }

        private static void ReleasePrewarmAddressables(BundleLoader loader, HashSet<string> addressablesToRelease)
        {
            foreach (string addressable in addressablesToRelease)
            {
                loader.ReleaseAsset(addressable, false);
            }
        }

        public void Dispose()
        {
            foreach (TransportModel transport in _locationTransportModels.Values)
            {
                transport.OnPaintChanged -= TransportPaintChanged;
            }

            foreach (TransportModel transport in _playerTransports)
            {
                transport.OnPaintChanged -= TransportPaintChanged;
                transport.IsSpawnedOnLocation = false;
            }

            _locationTransportModels.Removed -= TransportRemoved;
            _locationTransportModels.Added -= TransportAdded;
        }
    }
}
