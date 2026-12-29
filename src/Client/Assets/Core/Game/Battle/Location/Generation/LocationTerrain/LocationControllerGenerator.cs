// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGenerator
using System;
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Visual;
using Framework.Legacy.Core.Awaiter;
using Location.GeneratorController.NavMeshBaking;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class LocationControllerGenerator : global::Assets.Core.Game.Battle.Location.Generation.ILocationGenerator, global::System.IDisposable
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController _locationController;
        private global::UnityEngine.GameObject _exitColliderObject;
        private global::UnityEngine.Mesh _exitColliderMesh;

        // PORTED_RVA: 0x4b4aba8
        // PORTED_RVA: 0x4b4abb0
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorDamage Damage { get; private set; }

        // PORTED_RVA: 0x4b4abb8
        // PORTED_RVA: 0x4b4abc0
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorChunkZones Zones { get; private set; }

        // PORTED_RVA: 0x4b4abc8
        // PORTED_RVA: 0x4b4abd0
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorTerrain Terrain { get; private set; }

        // PORTED_RVA: 0x4b4abd8
        // PORTED_RVA: 0x4b4abe0
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorEntrance Entrance { get; private set; }

        // PORTED_RVA: 0x4b4abe8
        // PORTED_RVA: 0x4b4abf0
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorUsableObjects UsableObjects { get; private set; }

        // PORTED_RVA: 0x4b4abf8
        // PORTED_RVA: 0x4b4ac00
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorTransport Transport { get; private set; }

        // PORTED_RVA: 0x4b4ac08
        // PORTED_RVA: 0x4b4ac10
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlots ObjectSlots { get; private set; }

        // PORTED_RVA: 0x4b4ac18
        // PORTED_RVA: 0x4b4ac20
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorResources Resources { get; private set; }

        // PORTED_RVA: 0x4b4ac28
        // PORTED_RVA: 0x4b4ac30
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorTriggerViewObjects TriggerViewObjects { get; private set; }

        // PORTED_RVA: 0x4b4ac38
        public global::UnityEngine.GameObject ExitColliderObject => _exitColliderObject;

        // PORTED_RVA: 0x4b4ac40
        public LocationControllerGenerator(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _locationController = locationController;
        }

        // PORTED_RVA: 0x4b4ac70
        // PORTED_RVA: 0x4b4d838
        // PORTED_RVA: 0x4b4df68
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> Generate()
        {
            GenerateCommonObjects(_locationController);
            if (_locationController.Description.PointsOfInterests == null)
            {
                Resources.GenerateResources(_locationController);
                RegularLocationNavMeshBaker.TryBake(_locationController);
            }
            else
            {
                await GeneratePointOfInterestObjects(_locationController);
            }

            SetSeason(_locationController);
            ObjectSlots?.ReleaseTemporaryData();
            return Unit.unit;
        }

        // PORTED_RVA: 0x4b4ad38
        // PORTED_RVA: 0x4b4bb2c
        // PORTED_RVA: 0x4b4c9d0
        private void GenerateCommonObjects(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            UnityEngine.Random.InitState(locationController.LocationModel.Seed);
            Damage = new LocationControllerGeneratorDamage(locationController);
            GroundSettingsDescription groundSettings = locationController.LocationModel.GetActiveGroundSettings();
            Zones = new LocationControllerGeneratorChunkZones(
                locationController.Description,
                locationController.ViewDescription,
                groundSettings.GrassSettings.GrasslessZones);
            Terrain = new LocationControllerGeneratorTerrain(
                locationController.Chunks,
                locationController.LocationContainer,
                locationController.LocationModel,
                locationController.ViewDescription,
                locationController.Description,
                locationController.Generator,
                groundSettings.MaterialSettings,
                groundSettings.GrassSettings,
                GetDisplaceObjects(),
                locationController.Manager.LoadManager);
            Entrance = new LocationControllerGeneratorEntrance(locationController);
            UsableObjects = new LocationControllerGeneratorUsableObjects(locationController);
            Transport = new LocationControllerGeneratorTransport(locationController);
            ObjectSlots = new LocationControllerGeneratorObjectSlots(locationController);
            Resources = new LocationControllerGeneratorResources(locationController, ObjectSlots);
            TriggerViewObjects = new LocationControllerGeneratorTriggerViewObjects(locationController);
            CreateExitCollider();

            List<GroundDisplacementObjectDescription> GetDisplaceObjects()
            {
                IReadOnlyDictionary<string, DisplaceObjectConfig> displaceObjects = locationController.LocationModel.Description.DisplaceObjects;
                if (displaceObjects == null || displaceObjects.Count == 0)
                {
                    return null;
                }

                List<GroundDisplacementObjectDescription> result = new List<GroundDisplacementObjectDescription>();
                foreach (LocationObjectModel locationObject in locationController.LocationModel.LocationObjects)
                {
                    if (displaceObjects.TryGetValue(locationObject.Id, out DisplaceObjectConfig config))
                    {
                        Vector3 position = locationObject.GetProperty<Vector3Property>("position").Value;
                        result.Add(new GroundDisplacementObjectDescription(config.Radius, config.Strength, position));
                    }
                }
                return result;
            }

            void CreateExitCollider()
            {
                LocationDescription description = locationController.Description;
                ProceduralHelper.CreateExitCollider(
                    description.ChunkScale,
                    description.ChunksCountX,
                    description.ChunksCountZ,
                    description.ChunkBorder,
                    description.LeaveBorder + 0.7f,
                    description.ExitColliderOffset,
                    out _exitColliderObject,
                    out _exitColliderMesh);
                _exitColliderObject.transform.SetParent(locationController.LocationContainer.LocationTransform);
                if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                    && locationController.Manager.Player.GlobalMapMovement.CurrentLevel == 0)
                {
                    MeshCollider exitMc = _exitColliderObject.GetComponent<MeshCollider>();
                    if (exitMc != null)
                    {
                        exitMc.enabled = false;
                    }
                    _exitColliderObject.SetActive(false);
                }
            }
        }

        // PORTED_RVA: 0x4b4ca58
        private static global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> GeneratePointOfInterestObjects(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            return locationController.LocationModel.Context.Player.LocationGeneratorMediator.Init(locationController);
        }

        // PORTED_RVA: 0x4b4ca9c
        private static void SetSeason(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            EntityContext context = locationController.LocationModel.Context;
            string seasonId = locationController.ViewDescription.SeasonId.GetLabel(context.Player, context.Arguments);
            SeasonLocationStateStorage.SetSeasonState(seasonId);
        }

        // PORTED_RVA: 0x4b4cbc0
        // PORTED_RVA: 0x4b4ccf4
        public void Dispose()
        {
            DestroyExitCollider();
            SeasonLocationStateStorage.ClearSeasonId();
            _locationController.LocationModel.Context.Player.LocationGeneratorMediator.Dispose();
            Zones = null;
            Terrain?.Dispose();
            Terrain = null;
            UsableObjects?.Dispose();
            UsableObjects = null;
            Transport?.Dispose();
            Transport = null;
            ObjectSlots = null;
            Entrance = null;
            TriggerViewObjects = null;

            void DestroyExitCollider()
            {
                UnityEngine.Object.Destroy(_exitColliderMesh);
                _exitColliderMesh = null;
                UnityEngine.Object.Destroy(_exitColliderObject);
                _exitColliderObject = null;
            }
        }

        // PORTED_RVA: 0x4b4d5cc
        public void DrawGizmos()
        {
            Entrance?.DrawZonesGizmos();
            Zones?.DrawZonesGizmos();
        }
    }
}
