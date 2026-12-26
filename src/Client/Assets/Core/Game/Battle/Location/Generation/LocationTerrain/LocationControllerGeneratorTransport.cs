// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorTransport
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Transport;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class LocationControllerGeneratorTransport
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController _locationController;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x4b4c588
        public LocationControllerGeneratorTransport(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _locationController = locationController;
            _manager = locationController.Manager;
            _arguments = new Arguments();
            _arguments.AddEntity("player", _manager.Player);
            _arguments.AddEntity("location", _locationController.LocationModel);
            GenerateChopper(_locationController);
            _locationController.LocationModel.LocationTransports.Added += OnTransportAdded;
            _locationController.LocationModel.LocationTransports.Removed += OnTransportRemoved;
        }

        // PORTED_RVA: 0x4b565c4
        private void OnTransportAdded(global::Assets.Core.Models.SerializableModels.IndexedCollection<global::Assets.Core.Models.Transport.TransportModel, global::Assets.Core.Models.Transport.TransportModelsContext> collection, global::Assets.Core.Models.Transport.TransportModel item)
        {
            CreateTransport(item);
        }

        // PORTED_RVA: 0x4b568c0
        private void OnTransportRemoved(global::Assets.Core.Models.SerializableModels.IndexedCollection<global::Assets.Core.Models.Transport.TransportModel, global::Assets.Core.Models.Transport.TransportModelsContext> collection, global::Assets.Core.Models.Transport.TransportModel item)
        {
            Dictionary<TransportModel, GeneralTransportController> transports = _locationController.ObjectsCollection.LocationTransports;
            GeneralTransportController controller = transports[item];
            GameObject rootGo = controller.StaticTransportContainer.RootGo;
            controller.Dispose();
            transports.Remove(item);
            Object.Destroy(rootGo);
        }

        // PORTED_RVA: 0x4b56048
        private void GenerateChopper(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            foreach (TransportModel transport in locationController.LocationModel.LocationTransports)
            {
                (LocationTransportDescription spawnDescription, string pointOfInterestId) = GetSpawnDescription(transport);
                if (spawnDescription != null)
                {
                    if (!spawnDescription.SpawnRequirement.Check(_manager.Player, _arguments))
                    {
                        break;
                    }
                    Vector3 position = locationController.LocationModel.AdjustPositionRelativeToPointOfInterest(spawnDescription.Position, pointOfInterestId, true);
                    float rotation = locationController.LocationModel.AdjustRotationRelativeToPointOfInterest(spawnDescription.Rotation, pointOfInterestId);
                    transport.SetPosition(position);
                    transport.SetRotation(new Vector3(0f, rotation, 0f));
                    string createReward = spawnDescription.CreateReward;
                    if (!string.IsNullOrEmpty(createReward))
                    {
                        _manager.References.Rewards[createReward].Reward.Award(transport);
                    }
                }
                CreateTransport(transport);
            }
        }

        // PORTED_RVA: 0x4b565cc
        private void CreateTransport(global::Assets.Core.Models.Transport.TransportModel locationTransport)
        {
            SetOnGround(locationTransport, locationTransport.Position);
            string prefabName = _manager.References.TransportViews[locationTransport.TransportDescription.Id].PaintPatternViews[locationTransport.PaintPattern].StaticPrefabAddressables;
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).GetLoadedOrGet<GameObject>(prefabName);
            Vector3 position = _locationController.TryPutOnTheGround(locationTransport.Position);
            Quaternion rotation = locationTransport.Rotation;
            GameObject instance = Object.Instantiate(prefab, position, rotation, _locationController.LocationContainer.LocationTransform);
            StaticTransportContainer container = instance.GetComponent<StaticTransportContainer>();
            GeneralTransportController controller = FactoryManager.Factory.Build<GeneralTransportController>(locationTransport.TransportType);
            controller.Init(_locationController.BattleController, container, locationTransport, false);
            _locationController.ObjectsCollection.LocationTransports.Add(locationTransport, controller);
        }

        // PORTED_RVA: 0x4b569a0
        private global::System.ValueTuple<global::Assets.Core.Models.Transport.LocationTransportDescription, string> GetSpawnDescription(global::Assets.Core.Models.Transport.TransportModel transport)
        {
            if (transport.SpawnDescription.HasValue)
            {
                return transport.SpawnDescription.Value;
            }
            return _locationController.LocationModel.TransportsToSpawn.GetValueOrDefault(transport.Id);
        }

        // PORTED_RVA: 0x4b56a34
        private static void SetOnGround(global::Assets.Core.Models.Transport.TransportModel locationTransport, global::UnityEngine.Vector3 position)
        {
            float y = 0f;
            if (Physics.Raycast(position + Vector3.up, Vector3.down, out RaycastHit hit, 2f, 1 << LayerMask.NameToLayer("Ground")))
            {
                y = hit.point.y;
            }
            locationTransport.SetPosition(new Vector3(position.x, y, position.z));
        }

        // PORTED_RVA: 0x4b4d4ac
        public void Dispose()
        {
            _locationController.LocationModel.LocationTransports.Added -= OnTransportAdded;
            _locationController.LocationModel.LocationTransports.Removed -= OnTransportRemoved;
        }
    }
}
