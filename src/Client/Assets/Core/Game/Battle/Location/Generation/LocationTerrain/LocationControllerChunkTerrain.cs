// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkTerrain
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerChunkTerrain : global::System.IDisposable
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk _chunk;
        private global::UnityEngine.GameObject _groundObject;
        private global::UnityEngine.Mesh _groundMesh;
        private global::UnityEngine.GameObject _grassObject;
        private global::UnityEngine.Mesh _grassMesh;
        private global::UnityEngine.GameObject _swampReedObject;
        private global::UnityEngine.Mesh _swampReedMesh;
        private global::UnityEngine.GameObject _groundMeshColliderObject;

        // PORTED_RVA: 0x4b28f44
        public LocationControllerChunkTerrain(
            global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk,
            global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer locationContainer,
            global::Assets.Core.Models.Location.ILocationNoiseData noiseData,
            global::Assets.Core.Models.Location.ILocationGroundData groundData,
            global::Assets.Core.Models.Location.ILocationSizeData sizeData,
            global::Assets.Core.Game.Battle.Location.Generation.ILocationGenerator generator,
            global::UnityEngine.Material groundMaterial,
            global::UnityEngine.Material grassMaterial,
            global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.GroundDisplacementObjectDescription> displacements,
            global::Assets.Core.Models.Location.GrassSettings grassSettings)
        {
            _chunk = chunk;
            GenerateGround(noiseData, groundData, sizeData, groundMaterial, displacements);
            if (grassSettings.GenerateTerrainGrass)
            {
                GenerateGrass(noiseData, groundData, sizeData, generator, grassMaterial, displacements, grassSettings);
            }
            if (groundData.GroundType == LocationGroundType.LegacySwamp)
            {
                GenerateSwampReed(locationContainer, noiseData, sizeData);
            }
        }

        // PORTED_RVA: 0x4b290fc
        public void Dispose()
        {
            if (_groundMeshColliderObject != null)
            {
                UnityEngine.Object.Destroy(_groundMeshColliderObject);
            }
            _groundMeshColliderObject = null;

            if (_groundMesh != null)
            {
                UnityEngine.Object.Destroy(_groundMesh);
            }
            _groundMesh = null;

            if (_groundObject != null)
            {
                UnityEngine.Object.Destroy(_groundObject);
            }
            _groundObject = null;

            if (_grassMesh != null)
            {
                UnityEngine.Object.Destroy(_grassMesh);
            }
            _grassMesh = null;

            if (_grassObject != null)
            {
                UnityEngine.Object.Destroy(_grassObject);
            }
            _grassObject = null;

            if (_swampReedMesh != null)
            {
                UnityEngine.Object.Destroy(_swampReedMesh);
            }
            _swampReedMesh = null;

            if (_swampReedObject != null)
            {
                UnityEngine.Object.Destroy(_swampReedObject);
            }
            _swampReedObject = null;
        }

        // PORTED_RVA: 0x4b29bfc
        private void GenerateGround(global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::Assets.Core.Models.Location.ILocationGroundData groundData, global::Assets.Core.Models.Location.ILocationSizeData sizeData, global::UnityEngine.Material groundMaterial, global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.GroundDisplacementObjectDescription> displacements)
        {
            _groundObject = ProceduralHelper.CreateEmptyGameObject(groundMaterial, "Ground", "ShadowCasterDynamic", false, true);
            Transform groundTransform = _groundObject.transform;
            groundTransform.SetParent(_chunk.ChunkTransform, false);

            if (groundData.GroundType == LocationGroundType.Plane || groundData.GroundType == LocationGroundType.Prefab)
            {
                _groundMesh = ProceduralHelper.GeneratePlaneMesh(_groundObject, sizeData.ChunkRes, sizeData.ChunkScale);
            }
            else
            {
                _groundMesh = ProceduralHelper.GeneratePlaneMeshWithOffset(_groundObject, sizeData.ChunkRes, sizeData.ChunkScale);
            }

            ColorizeGround(noiseData, _groundObject, groundTransform, _chunk.IsBorder);

            if (groundData.GroundType == LocationGroundType.Snow)
            {
                ElevateGroundSnow(noiseData, groundTransform);
                if (displacements != null)
                {
                    DisplaceSnowByObjects(displacements);
                }
                OverlapChunkBorders(sizeData, _groundObject);
            }

            if (groundData.GroundType == LocationGroundType.LegacySwamp)
            {
                ElevateGroundSwamp(noiseData, groundTransform);
                OverlapChunkBorders(sizeData, _groundObject);
                GenerateGroundMeshCollider();
            }
        }

        // PORTED_RVA: 0x4b2bd54
        private void DisplaceSnowByObjects(global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.GroundDisplacementObjectDescription> displacements)
        {
            Vector3[] vertices = _groundMesh.vertices;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 vertex = vertices[i];
                Vector3 worldPos = _chunk.ChunkTransform.position + vertex;
                foreach (GroundDisplacementObjectDescription displacement in displacements)
                {
                    float coeff = displacement.GetDisplaceCoeff(worldPos);
                    vertices[i].y = Mathf.Lerp(vertex.y, 0f, coeff);
                }
            }
            _groundMesh.vertices = vertices;
            _groundMesh.RecalculateNormals();
        }

        // PORTED_RVA: 0x4b2b36c
        public void ColorizeGround(global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::UnityEngine.GameObject chunkObject, global::UnityEngine.Transform chunkTransform, bool isBorder)
        {
            Vector3[] vertices = _groundMesh.vertices;
            Color32[] colors = new Color32[vertices.Length];
            byte alpha = isBorder ? (byte)0 : byte.MaxValue;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 worldPos = chunkTransform.position + vertices[i];
                Vector3 noise = LocationControllerGeneratorNoise.GetRiggedBillowValue(
                    worldPos,
                    noiseData.NoiseShiftA,
                    noiseData.NoiseScaleA,
                    noiseData.NoiseShiftB,
                    noiseData.NoiseScaleB,
                    noiseData.NoiseShiftC,
                    noiseData.NoiseScaleC,
                    noiseData.NoiseRgbIntensity);

                byte r = (byte)(Mathf.Clamp01(noise.x * (1f - noise.y)) * 255f);
                byte g = (byte)(Mathf.Clamp01(noise.y) * 255f);
                byte b = (byte)(Mathf.Clamp01(noise.z) * 255f);
                colors[i] = new Color32(r, g, b, alpha);
            }
            _groundMesh.colors32 = colors;
        }

        // PORTED_RVA: 0x4b2b8a8
        private void ElevateGroundSnow(global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::UnityEngine.Transform chunkTransform)
        {
            Vector3[] vertices = _groundMesh.vertices;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 worldPos = chunkTransform.position + vertices[i];
                Vector3 noise = LocationControllerGeneratorNoise.GetRiggedBillowValue(
                    worldPos,
                    noiseData.NoiseShiftA,
                    noiseData.NoiseScaleA,
                    noiseData.NoiseShiftB,
                    noiseData.NoiseScaleB,
                    noiseData.NoiseShiftC,
                    noiseData.NoiseScaleC,
                    noiseData.NoiseRgbIntensity);

                float t = Mathf.Clamp01(noise.x * (1f - noise.y) * 2f - 0.75f);
                vertices[i].y = Mathf.Lerp(0f, 0.5f, t);
            }
            _groundMesh.vertices = vertices;
            _groundMesh.RecalculateNormals();
        }

        // PORTED_RVA: 0x4b2c478
        private void ElevateGroundSwamp(global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::UnityEngine.Transform chunkTransform)
        {
            Vector3[] vertices = _groundMesh.vertices;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 worldPos = chunkTransform.position + vertices[i];
                Vector3 noise = LocationControllerGeneratorNoise.GetRiggedBillowValueSwamp(
                    worldPos,
                    noiseData.NoiseShiftA,
                    noiseData.NoiseScaleA,
                    noiseData.NoiseShiftB,
                    noiseData.NoiseScaleB,
                    noiseData.NoiseShiftC,
                    noiseData.NoiseScaleC);

                float t = Mathf.Clamp01(noise.z);
                vertices[i].y = Mathf.Lerp(-0.5f, 0.05f, t) + 0.1f;
            }
            _groundMesh.vertices = vertices;
            _groundMesh.RecalculateNormals();
        }

        // PORTED_RVA: 0x4b2bfcc
        private void OverlapChunkBorders(global::Assets.Core.Models.Location.ILocationSizeData sizeData, global::UnityEngine.GameObject chunkObject)
        {
            Vector3[] oldVertices = _groundMesh.vertices;
            Vector3[] oldNormals = _groundMesh.normals;
            Vector2[] oldUv = _groundMesh.uv;
            Color32[] oldColors = _groundMesh.colors32;

            int res = sizeData.ChunkRes;
            int newCount = (res + 1) * (res + 1);
            Vector3[] newVertices = new Vector3[newCount];
            Vector3[] newNormals = new Vector3[newCount];
            Vector2[] newUv = new Vector2[newCount];
            Color32[] newColors = new Color32[newCount];

            int stride = res + 3;
            int dst = 0;
            for (int z = 0; z < stride; z++)
            {
                for (int x = 0; x < stride; x++)
                {
                    if (z != 0 && x != 0 && z != res + 2 && x != res + 2)
                    {
                        int src = z * stride + x;
                        newVertices[dst] = oldVertices[src];
                        newNormals[dst] = oldNormals[src];
                        newUv[dst] = oldUv[src];
                        newColors[dst] = oldColors[src];
                        dst++;
                    }
                }
            }

            int[] triangles = new int[res * res * 6];
            int triIdx = 0;
            int vertIdx = 0;
            for (int z = 0; z < res; z++)
            {
                for (int x = 0; x < res; x++)
                {
                    triangles[triIdx] = vertIdx;
                    triangles[triIdx + 2] = vertIdx + 1;
                    triangles[triIdx + 3] = vertIdx + 1;
                    triangles[triIdx + 1] = vertIdx + res + 1;
                    triangles[triIdx + 4] = vertIdx + res + 1;
                    triangles[triIdx + 5] = vertIdx + res + 2;
                    triIdx += 6;
                    vertIdx++;
                }
                vertIdx++;
            }

            _groundMesh.Clear();
            _groundMesh.vertices = newVertices;
            _groundMesh.normals = newNormals;
            _groundMesh.uv = newUv;
            _groundMesh.colors32 = newColors;
            _groundMesh.triangles = triangles;
            chunkObject.GetComponent<MeshFilter>().sharedMesh = _groundMesh;
        }

        // PORTED_RVA: 0x4b2c8bc
        private void GenerateGroundMeshCollider()
        {
            _groundMeshColliderObject = new GameObject("GroundMeshCollider");
            _groundMeshColliderObject.layer = LayerMask.NameToLayer("Ground");
            _groundMeshColliderObject.transform.SetParent(_chunk.ChunkTransform, false);
            _groundMeshColliderObject.AddComponent<MeshCollider>().sharedMesh = _groundMesh;
        }

        // PORTED_RVA: 0x4b2a07c
        public void GenerateGrass(global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::Assets.Core.Models.Location.ILocationGroundData groundData, global::Assets.Core.Models.Location.ILocationSizeData sizeData, global::Assets.Core.Game.Battle.Location.Generation.ILocationGenerator generator, global::UnityEngine.Material grassMaterial, global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.GroundDisplacementObjectDescription> displacements, global::Assets.Core.Models.Location.GrassSettings grassSettings)
        {
            int resolution = grassSettings.GrassGridResolution;
            List<ProceduralHelper.GrassInfo> grassInfos = new List<ProceduralHelper.GrassInfo>(resolution * resolution);
            _grassObject = ProceduralHelper.CreateEmptyGameObject(grassMaterial, "Grass", "ShadowCasterDynamic", false, true);
            _grassObject.transform.SetParent(_chunk.ChunkTransform, false);

            for (int z = 0; z < grassSettings.GrassGridResolution; z++)
            {
                for (int x = 0; x < grassSettings.GrassGridResolution; x++)
                {
                    float chunkScale = sizeData.ChunkScale;
                    int gridRes = grassSettings.GrassGridResolution;
                    Vector3 localPos = new Vector3(
                        (x - gridRes / 2f + 0.5f) / gridRes,
                        0f,
                        (z - gridRes / 2f + 0.5f) / gridRes) * chunkScale;
                    Vector3 worldPos = _chunk.Position + localPos;

                    if (generator.Zones.GrasslessZonesContains(worldPos) || ContainsDisplaceZone(displacements, worldPos))
                    {
                        continue;
                    }

                    Vector2 noise = LocationControllerGeneratorNoise.GetRiggedBillowValue(
                        worldPos,
                        noiseData.NoiseShiftA,
                        noiseData.NoiseScaleA,
                        noiseData.NoiseShiftB,
                        noiseData.NoiseScaleB);

                    float valueA = noise.x;
                    float y = localPos.y;
                    if (groundData.GroundType == LocationGroundType.Snow)
                    {
                        y = ElevateGrassVertexSnow(noise.x, noise.y);
                    }
                    if (groundData.GroundType == LocationGroundType.LegacySwamp)
                    {
                        y = ElevateGrassVertexSwamp(worldPos, noiseData);
                        valueA *= y < 0f ? 0f : 1f;
                    }

                    if (UnityEngine.Random.value * valueA > 1f - grassSettings.GrassDensity)
                    {
                        Vector3 translate = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f) * Vector3.forward * UnityEngine.Random.value * grassSettings.GrassTranslate;
                        Vector3 pos = new Vector3(localPos.x + translate.x, y + translate.y, localPos.z + translate.z);
                        float scaleFactor = UnityEngine.Random.Range(grassSettings.GrassScale.x, grassSettings.GrassScale.y);
                        float scaledValue = valueA * scaleFactor;
                        Quaternion rot = Quaternion.Euler(20f, UnityEngine.Random.Range(30f, 60f), 0f);
                        grassInfos.Add(new ProceduralHelper.GrassInfo
                        {
                            Position = pos,
                            Rotation = rot,
                            Scale = new Vector3(scaledValue, scaledValue, valueA),
                            Tiling = grassSettings.GrassAtlasTiling,
                            IsBorder = _chunk.IsBorder,
                            OrderX = pos.x,
                            OrderZ = pos.z
                        });
                    }
                }
            }

            grassInfos.Sort(LocationControllerStatic.GrassInfosSortOrder);
            _grassMesh = ProceduralHelper.GenerateGrassMesh(_grassObject, grassInfos);
        }

        // PORTED_RVA: 0x4b2c9d8
        private bool ContainsDisplaceZone(global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.GroundDisplacementObjectDescription> displacements, global::UnityEngine.Vector3 position)
        {
            if (displacements == null)
            {
                return false;
            }

            foreach (GroundDisplacementObjectDescription displacement in displacements)
            {
                if (displacement.GetDisplaceCoeff(position) > 0.1f)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4b23f18
        public void FlexGrass(global::UnityEngine.Rect flexZone, bool flex, float heightModifier = 0.15f)
        {
            Vector2 chunkPosition = new Vector2(_chunk.Position.x, _chunk.Position.z);
            Vector3[] vertices = _grassMesh.vertices;
            float deltaY = flex ? -5f : 5f;
            for (int i = 0; i < vertices.Length; i += 4)
            {
                if (CheckVertexInZone(flexZone, chunkPosition, vertices[i + 2]) ||
                    CheckVertexInZone(flexZone, chunkPosition, vertices[i + 3]))
                {
                    vertices[i].y += deltaY;
                    vertices[i + 1].y += deltaY;
                    vertices[i + 2].y += deltaY;
                    vertices[i + 3].y += deltaY;
                }
            }
            _grassMesh.vertices = vertices;
        }

        // PORTED_RVA: 0x4b241d8
        public void EnableGrass(bool state)
        {
            if (_grassObject != null)
            {
                _grassObject.SetSafeActive(state);
            }
        }

        // PORTED_RVA: 0x4b2a9d0
        private void GenerateSwampReed(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer locationContainer, global::Assets.Core.Models.Location.ILocationNoiseData noiseData, global::Assets.Core.Models.Location.ILocationSizeData sizeData)
        {
            _swampReedObject = ProceduralHelper.CreateEmptyGameObject(locationContainer.SwampReedMaterial, "SwampReed", "ShadowCasterDynamic", false, false);
            Transform reedTransform = _swampReedObject.transform;
            reedTransform.SetParent(_chunk.ChunkTransform, false);

            for (int z = 0; z < 20; z++)
            {
                for (int x = 0; x < 20; x++)
                {
                    float chunkScale = sizeData.ChunkScale;
                    Vector3 localPos = new Vector3((x - 10f + 0.5f) / 20f, 0f, (z - 10f + 0.5f) / 20f) * chunkScale;
                    Vector3 worldPos = _chunk.Position + localPos;

                    Vector3 noise = LocationControllerGeneratorNoise.GetRiggedBillowValueSwamp(
                        worldPos,
                        noiseData.NoiseShiftA,
                        noiseData.NoiseScaleA,
                        noiseData.NoiseShiftB,
                        noiseData.NoiseScaleB,
                        noiseData.NoiseShiftC,
                        noiseData.NoiseScaleC);

                    float v = Mathf.Clamp01(noise.z);
                    if (v <= 0.95f && v >= 0.8f && v * UnityEngine.Random.value > 0.5f)
                    {
                        Vector3 scale = Vector3.one * UnityEngine.Random.Range(0.5f, 1f);
                        Vector3 offset = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f) * Vector3.forward * UnityEngine.Random.value * UnityEngine.Random.Range(0, 1);
                        Quaternion rot = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
                        GameObject reed = UnityEngine.Object.Instantiate(locationContainer.SwampReed);
                        reed.transform.SetParent(reedTransform);
                        reed.transform.position = new Vector3(localPos.x, Mathf.Lerp(-0.5f, 0.05f, v), localPos.z) + _chunk.Position + offset;
                        reed.transform.rotation = rot;
                        reed.transform.localScale = scale;
                    }
                }
            }

            reedTransform.SetParent(null, false);
            _swampReedMesh = ProceduralHelper.CombineMesh(_swampReedObject, false);
            Color32[] colors = new Color32[_swampReedMesh.vertices.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = new Color32(0, 0, 0, _chunk.IsBorder ? (byte)0 : byte.MaxValue);
            }
            _swampReedMesh.colors32 = colors;
            reedTransform.SetParent(_chunk.ChunkTransform, false);
            _swampReedObject.GetComponent<MeshRenderer>().enabled = true;
            for (int i = reedTransform.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(reedTransform.GetChild(i).gameObject);
            }
        }

        // PORTED_RVA: 0x4b2cb3c
        private float ElevateGrassVertexSnow(float noiseValueA, float noiseValueB)
        {
            float t = Mathf.Clamp01((1f - noiseValueB) * noiseValueA * 2f - 0.75f);
            return Mathf.Lerp(0f, 0.1f, t);
        }

        // PORTED_RVA: 0x4b2cb84
        private float ElevateGrassVertexSwamp(global::UnityEngine.Vector3 noisePosition, global::Assets.Core.Models.Location.ILocationNoiseData noiseData)
        {
            Vector3 noise = LocationControllerGeneratorNoise.GetRiggedBillowValueSwamp(
                noisePosition,
                noiseData.NoiseShiftA,
                noiseData.NoiseScaleA,
                noiseData.NoiseShiftB,
                noiseData.NoiseScaleB,
                noiseData.NoiseShiftC,
                noiseData.NoiseScaleC);

            float t = Mathf.Clamp01(noise.z);
            return Mathf.Lerp(-0.5f, 0.05f, t) + 0.1f;
        }

        // PORTED_RVA: 0x4b2ceec
        private bool CheckVertexInZone(global::UnityEngine.Rect flexZone, global::UnityEngine.Vector2 chunkPosition, global::UnityEngine.Vector3 vertex)
        {
            return flexZone.Contains(new Vector2(chunkPosition.x + vertex.x, chunkPosition.y + vertex.z));
        }
    }
}
