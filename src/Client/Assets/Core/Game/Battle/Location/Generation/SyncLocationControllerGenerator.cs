// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.SyncLocationControllerGenerator
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Location;
using Assets.Core.Sync.Controllers.Locations;
using LdoeClient.Models.Battle.SyncLocationModel;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class SyncLocationControllerGenerator : global::Assets.Core.Game.Battle.Location.Generation.ILocationGenerator, global::System.IDisposable
    {
        private global::UnityEngine.GameObject _exitColliderObject;
        private global::UnityEngine.Mesh _exitColliderMesh;

        // PORTED_RVA: 0x4adf70c
        // PORTED_RVA: 0x4adf714
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorChunkZones Zones { get; private set; }

        // PORTED_RVA: 0x4adf71c
        // PORTED_RVA: 0x4adf724
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorTerrain Terrain { get; private set; }

        // PORTED_RVA: 0x4ade58c
        public void Generate(global::Assets.Core.Manager.GameManager gameManager, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk[,] chunks, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer locationContainer, global::LdoeClient.Models.Battle.SyncLocationModel.ISyncLocationModel locationModel, global::Assets.Core.Models.Sync.SyncLocationViewDescription locationViewDescription, global::UnityEngine.Transform locationTransform)
        {
            ILocationSizeData sizeData = locationViewDescription;
            ILocationGroundData groundData = locationViewDescription;
            List<Vector4> grasslessZones = locationViewDescription.GrassSettings.GrasslessZones;
            if (locationModel is ProceduralSyncLocationModel proceduralSyncLocationModel)
            {
                sizeData = new ProceduralLocationSizeData(locationViewDescription);
                ProceduralLocationGroundData proceduralGroundData = new ProceduralLocationGroundData(proceduralSyncLocationModel, locationViewDescription);
                groundData = proceduralGroundData;
                grasslessZones = proceduralGroundData.GrasslessZones;
            }
            Zones = new LocationControllerGeneratorChunkZones(sizeData, groundData, grasslessZones);
            Terrain = new LocationControllerGeneratorTerrain(chunks, locationContainer, locationViewDescription, locationViewDescription, locationViewDescription, this, locationViewDescription.GroundMaterialSettings, locationViewDescription.GrassSettings, null, gameManager.LoadManager);
            LocationController.SetShadersGlobals(new Vector2Int(locationViewDescription.ChunksCountX, locationViewDescription.ChunksCountZ), locationViewDescription.ChunkScale, locationViewDescription.ChunkBorder, locationViewDescription.BorderColor);
            CreateExitCollider(locationViewDescription, locationTransform);
        }

        // PORTED_RVA: 0x4adf72c
        private void CreateExitCollider(global::Assets.Core.Models.Location.ILocationSizeData sizeData, global::UnityEngine.Transform locationTransform)
        {
            ProceduralHelper.CreateExitCollider(sizeData.ChunkScale, sizeData.ChunksCountX, sizeData.ChunksCountZ, sizeData.ChunkBorder, out _exitColliderObject, out _exitColliderMesh);
            _exitColliderObject.transform.SetParent(locationTransform);
        }

        // PORTED_RVA: 0x4adf95c
        private void DestroyExitCollider()
        {
            Object.Destroy(_exitColliderMesh);
            _exitColliderMesh = null;
            Object.Destroy(_exitColliderObject);
            _exitColliderObject = null;
        }

        // PORTED_RVA: 0x4adf6c4
        public void Dispose()
        {
            DestroyExitCollider();
            Zones = null;
            Terrain?.Dispose();
            Terrain = null;
        }

        // PORTED_RVA: 0x4ade584
        public SyncLocationControllerGenerator()
        {
        }
    }
}
