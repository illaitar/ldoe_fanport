// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationWaterGeneratorController
using System.Collections.Generic;
using Assets.Core.Models.Location;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationWaterGeneratorController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk[,] _chunks;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer _locationContainer;
        private readonly global::Assets.Core.Models.Location.ILocationNoiseData _noiseData;
        private readonly global::Assets.Core.Models.Location.ILocationGroundData _groundData;
        private readonly global::Assets.Core.Models.Location.ILocationSizeData _sizeData;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorNoise _generatorNoise;
        private global::UnityEngine.GameObject _waterContainer;
        private readonly global::System.Collections.Generic.List<global::UnityEngine.GameObject> _waterObjects = new List<GameObject>();
        private readonly global::System.Collections.Generic.List<global::UnityEngine.Mesh> _waterMeshes = new List<Mesh>();

        // PORTED_RVA: 0x4b637a4
        public LocationWaterGeneratorController(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk[,] chunks, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer locationContainer, global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::Assets.Core.Models.Location.ILocationGroundData groundData, global::Assets.Core.Models.Location.ILocationSizeData sizeData)
        {
            _chunks = chunks;
            _locationContainer = locationContainer;
            _noiseData = noiseData;
            _groundData = groundData;
            _sizeData = sizeData;
        }

        // PORTED_RVA: 0x4b638f4
        protected override void OnActivate()
        {
            if (_groundData.GroundType == LocationGroundType.LegacySwamp)
            {
                GenerateWaterSwamp(_chunks, _locationContainer, _noiseData, _sizeData);
            }
        }

        // PORTED_RVA: 0x4b63d94
        protected override void OnDeactivate()
        {
            foreach (Mesh mesh in _waterMeshes)
            {
                Object.Destroy(mesh);
            }
            _waterMeshes.Clear();
            foreach (GameObject waterObject in _waterObjects)
            {
                Object.Destroy(waterObject);
            }
            _waterObjects.Clear();
            Object.Destroy(_waterContainer);
            _waterContainer = null;
        }

        // PORTED_RVA: 0x4b639c0
        private void GenerateWaterSwamp(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk[,] chunks, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer locationContainer, global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::Assets.Core.Models.Location.ILocationSizeData sizeData)
        {
            _waterContainer = new GameObject("WaterContainer");
            Transform containerTransform = _waterContainer.transform;
            containerTransform.transform.SetParent(locationContainer.LocationTransform);
            foreach (LocationControllerChunk chunk in chunks)
            {
                GameObject waterChunk = ProceduralHelper.CreateEmptyGameObject(locationContainer.SwampWaterMaterial, "WaterChunk", "Default", false, false);
                waterChunk.layer = 30;
                waterChunk.transform.SetParent(containerTransform);
                waterChunk.transform.localPosition = chunk.Position;
                float chunkScale = sizeData.ChunkScale;
                Mesh mesh = ProceduralHelper.GeneratePlaneMesh(waterChunk, 10, 10, chunkScale, chunkScale);
                ColorizeWaterSwamp(noiseData, mesh, chunk.Position, chunk.IsBorder);
                _waterObjects.Add(waterChunk);
                _waterMeshes.Add(mesh);
            }
        }

        // PORTED_RVA: 0x4b6409c
        private void ColorizeWaterSwamp(global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::UnityEngine.Mesh waterMesh, global::UnityEngine.Vector3 position, bool isBorder)
        {
            Vector3[] vertices = waterMesh.vertices;
            Color32[] colors = new Color32[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 noise = LocationControllerGeneratorNoise.GetRiggedBillowValueSwamp(
                    position + vertices[i],
                    noiseData.NoiseShiftA,
                    noiseData.NoiseScaleA,
                    noiseData.NoiseShiftB,
                    noiseData.NoiseScaleB,
                    noiseData.NoiseShiftC,
                    noiseData.NoiseScaleC);
                float g = Mathf.Clamp01(noise.y);
                float r = Mathf.Clamp01(Mathf.Clamp01(noise.z) * (1f - g));
                colors[i] = new Color32((byte)(r * 255f), (byte)(g * 255f), 0, isBorder ? (byte)0 : byte.MaxValue);
            }
            waterMesh.colors32 = colors;
        }
    }
}
