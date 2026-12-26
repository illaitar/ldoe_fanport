// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerChunk : global::System.IDisposable
    {
        public readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkResource> ChunkResources = new Dictionary<string, LocationControllerChunkResource>();
        public readonly global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkResource> ChunkDecors = new Dictionary<int, LocationControllerChunkResource>();
        // PORTED_RVA: 0x4b28b80
        public global::UnityEngine.Bounds Bounds { get; }
        // PORTED_RVA: 0x4b28b94
        public global::ReflectionController ReflectionController { get; }
        // PORTED_RVA: 0x4b28b9c
        public int X { get; }
        // PORTED_RVA: 0x4b28ba4
        public int Z { get; }
        // PORTED_RVA: 0x4b28bac
        public bool IsBorder { get; }
        // PORTED_RVA: 0x4b28bb4
        public bool IsFrontier { get; }
        // PORTED_RVA: 0x4b28bbc
        public global::UnityEngine.Vector3 Position { get; }
        // PORTED_RVA: 0x4b28bc8
        public global::UnityEngine.GameObject ChunkObject { get; private set; }
        // PORTED_RVA: 0x4b28bd8
        public global::UnityEngine.Transform ChunkTransform { get; private set; }
        // PORTED_RVA: 0x4b28be8
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkTerrain ChunkTerrain { get; private set; }

        // PORTED_RVA: 0x4b229c4
        public LocationControllerChunk(global::Assets.Core.Models.Location.ILocationSizeData sizeData, int x, int z, global::UnityEngine.Transform parent, global::ReflectionController reflectionController = default)
        {
            ReflectionController = reflectionController;
            X = x;
            Z = z;
            IsBorder = x < sizeData.ChunkBorder
                || x >= sizeData.ChunksCountX - sizeData.ChunkBorder
                || z < sizeData.ChunkBorder
                || z >= sizeData.ChunksCountZ - sizeData.ChunkBorder;
            IsFrontier = !IsBorder && (x <= sizeData.ChunkBorder
                || x >= sizeData.ChunksCountX - sizeData.ChunkBorder - 1
                || z <= sizeData.ChunkBorder
                || z >= sizeData.ChunksCountZ - sizeData.ChunkBorder - 1);
            Position = new Vector3(X - sizeData.ChunksCountX / 2f + 0.5f, 0f, Z - sizeData.ChunksCountZ / 2f + 0.5f) * sizeData.ChunkScale;
            Bounds = new Bounds(Position, new Vector3(sizeData.ChunkScale, 3f, sizeData.ChunkScale));
            CreateChunkObject(parent);
        }

        // PORTED_RVA: 0x4b28bf8
        private void CreateChunkObject(global::UnityEngine.Transform parent)
        {
            ChunkObject = new GameObject("Chunk(" + X + "," + Z + ")");
            ChunkTransform = ChunkObject.transform;
            ChunkTransform.SetParent(parent, false);
            ChunkTransform.position = Position;
        }

        // PORTED_RVA: 0x4b28e08
        private void DestroyChunkObject()
        {
            Object.Destroy(ChunkObject);
            ChunkObject = null;
        }

        // PORTED_RVA: 0x4b28e74
        public void CreateChunkTerrain(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer locationContainer, global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::Assets.Core.Models.Location.ILocationGroundData groundData, global::Assets.Core.Models.Location.ILocationSizeData sizeData, global::Assets.Core.Game.Battle.Location.Generation.ILocationGenerator generator, global::UnityEngine.Material groundMaterial, global::UnityEngine.Material grassMaterial, global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.GroundDisplacementObjectDescription> displacements, global::Assets.Core.Models.Location.GrassSettings grassSettings)
        {
            ChunkTerrain = new LocationControllerChunkTerrain(this, locationContainer, noiseData, groundData, sizeData, generator, groundMaterial, grassMaterial, displacements, grassSettings);
        }

        // PORTED_RVA: 0x4b290d4
        private void DestroyChunkTerrain()
        {
            ChunkTerrain?.Dispose();
            ChunkTerrain = null;
        }

        // PORTED_RVA: 0x4b293c0
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkResource GetOrCreateChunkResource(string resourceType, string layerName)
        {
            if (!ChunkResources.TryGetValue(resourceType, out LocationControllerChunkResource chunkResource))
            {
                chunkResource = new LocationControllerChunkResource(this, resourceType, layerName);
                ChunkResources.Add(resourceType, chunkResource);
            }
            return chunkResource;
        }

        // PORTED_RVA: 0x4b246a8
        public void SetLocationObjectsVisible(bool state)
        {
            foreach (KeyValuePair<string, LocationControllerChunkResource> pair in ChunkResources)
            {
                pair.Value.SetVisible(state);
            }
            foreach (KeyValuePair<int, LocationControllerChunkResource> pair in ChunkDecors)
            {
                pair.Value.SetVisible(state);
            }
        }

        // PORTED_RVA: 0x4b295b0
        private void DestroyResourceChunk()
        {
            foreach (LocationControllerChunkResource resource in ChunkResources.Values)
            {
                resource.Dispose();
            }
            ChunkResources.Clear();
        }

        // PORTED_RVA: 0x4b297e4
        private void DestroyDecorChunk()
        {
            foreach (LocationControllerChunkResource decor in ChunkDecors.Values)
            {
                decor.Dispose();
            }
            ChunkDecors.Clear();
        }

        // PORTED_RVA: 0x4b21b84
        public void Dispose()
        {
            DestroyResourceChunk();
            DestroyChunkTerrain();
            DestroyChunkObject();
            DestroyDecorChunk();
        }
    }
}
