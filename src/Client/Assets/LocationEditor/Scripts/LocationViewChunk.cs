// PORTED_CLASS: Assets.LocationEditor.Scripts.LocationViewChunk
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.LocationEditor.Scripts
{
    [Serializable]
    public class LocationViewChunk : IDisposable
    {
        public int X;
        public int Y;
        public bool IsBorder;
        public Vector3 ChunkPosition;
        [Space]
        public GameObject TerrainObject;
        public Transform TerrainTransform;
        public Mesh TerrainMesh;
        public Vector3[] TerrainMeshVertices;
        public Color[] TerrainMeshColors;
        public MeshRenderer TerrainMeshRenderer;
        public MeshFilter TerrainMeshFilter;
        [Space]
        public GameObject GrassObject;
        public Transform GrassTransform;
        public Mesh GrassMesh;
        public MeshRenderer GrassMeshRenderer;
        public MeshFilter GrassMeshFilter;
        public List<int> GrassInfosKeys = new List<int>();
        public List<GrassInfo> GrassInfos = new List<GrassInfo>();
        private const int GrassTileCountX = 2;
        private const int GrassTileCountY = 2;

        // PORTED_RVA: 0x53cf9c8
        public LocationViewChunk(LocationViewController viewController, int x, int y, bool isBorder, Material terrainMaterial, Material grassMaterial)
        {
            X = x;
            Y = y;
            IsBorder = isBorder;
            ChunkPosition = new Vector3((x - viewController.ChunksCountX * 0.5f + 0.5f), 0f, (y - viewController.ChunksCountY * 0.5f + 0.5f)) * viewController.ChunksScale;
            GenerateTerrain(viewController, terrainMaterial);
            GenerateGrass(viewController, grassMaterial);
        }

        // PORTED_RVA: 0x53cfb54
        private void GenerateTerrain(LocationViewController viewController, Material defaultMaterial)
        {
            int res = viewController.ChunksResolution;
            float scale = viewController.ChunksScale;
            TerrainMeshVertices = new Vector3[res * res];
            for (int y = 0; y < res; y++)
            {
                for (int x = 0; x < res; x++)
                {
                    TerrainMeshVertices[x + y * res] = new Vector3(((float)x / (res - 1) - 0.5f) * scale, 0f, ((float)y / (res - 1) - 0.5f) * scale);
                }
            }

            Vector3[] normals = new Vector3[TerrainMeshVertices.Length];
            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = Vector3.up;
            }

            TerrainMeshColors = new Color[TerrainMeshVertices.Length];
            for (int i = 0; i < TerrainMeshColors.Length; i++)
            {
                TerrainMeshColors[i] = new Color(0f, 0f, 0f, IsBorder ? 0f : 1f);
            }

            Vector2[] uv = new Vector2[TerrainMeshVertices.Length];
            for (int y = 0; y < res; y++)
            {
                for (int x = 0; x < res; x++)
                {
                    uv[x + y * res] = new Vector2((float)x / (res - 1), (float)y / (res - 1));
                }
            }

            int quads = (res - 1) * (res - 1);
            int[] triangles = new int[quads * 6];
            for (int i = 0, ti = 0; i < quads; i++, ti += 6)
            {
                int row = i / (res - 1);
                int v = i + row;
                triangles[ti] = v + res;
                triangles[ti + 1] = v + 1;
                triangles[ti + 2] = v;
                triangles[ti + 3] = v + res;
                triangles[ti + 4] = v + res + 1;
                triangles[ti + 5] = v + 1;
            }

            TerrainMesh = new Mesh();
            TerrainMesh.vertices = TerrainMeshVertices;
            TerrainMesh.normals = normals;
            TerrainMesh.colors = TerrainMeshColors;
            TerrainMesh.uv = uv;
            TerrainMesh.triangles = triangles;
            TerrainMesh.RecalculateBounds();

            TerrainObject = new GameObject("Chunk_" + X + "_" + Y);
            TerrainMeshRenderer = TerrainObject.AddComponent<MeshRenderer>();
            TerrainMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            TerrainMeshRenderer.receiveShadows = true;
            TerrainMeshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            TerrainMeshRenderer.lightProbeUsage = LightProbeUsage.Off;
            TerrainMeshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            TerrainMeshRenderer.sharedMaterial = defaultMaterial;
            TerrainMeshFilter = TerrainObject.AddComponent<MeshFilter>();
            TerrainMeshFilter.sharedMesh = TerrainMesh;
            TerrainTransform = TerrainObject.transform;
            TerrainTransform.position = ChunkPosition;
            TerrainTransform.SetParent(viewController.TerrainChunksTransform, true);
            TerrainObject.SetActive(true);
        }

        // PORTED_RVA: 0x53d0498
        public void SaveTerrainMesh(string sceneTerrainChunksFolder, bool saveAssets = false)
        {
        }

        // PORTED_RVA: 0x53d049c
        public void LoadTerrainMesh()
        {
        }

        // PORTED_RVA: 0x53d04a0
        public void ChangeTerrainMaterial(Material material)
        {
            if (TerrainMeshRenderer != null)
            {
                TerrainMeshRenderer.sharedMaterial = material;
            }
        }

        // PORTED_RVA: 0x53d0538
        public void DrawTerrainMesh(int layer, Vector3 brushPosition, float brushRadius, float brushPower, bool erasingMode)
        {
            float layer3Delta = erasingMode ? -brushPower : brushPower;
            for (int i = 0; i < TerrainMeshColors.Length; i++)
            {
                Color color = TerrainMeshColors[i];
                if (Vector3.Distance(TerrainMeshVertices[i] + ChunkPosition, brushPosition) < brushRadius)
                {
                    switch (layer)
                    {
                        case 0:
                            color.r = Mathf.Clamp01(color.r - brushPower);
                            color.g = Mathf.Clamp01(color.g - brushPower);
                            break;
                        case 1:
                            color.r = Mathf.Clamp01(color.r + brushPower);
                            color.g = Mathf.Clamp01(color.g - brushPower);
                            break;
                        case 2:
                            color.r = Mathf.Clamp01(color.r);
                            color.g = Mathf.Clamp01(color.g + brushPower);
                            break;
                        case 3:
                            color.b = Mathf.Clamp01(color.b + layer3Delta);
                            break;
                    }
                    TerrainMeshColors[i] = color;
                }
            }
            TerrainMesh.colors = TerrainMeshColors;
        }

        // PORTED_RVA: 0x53d0804
        public void FillTerrainMesh(int layer, float fillPower)
        {
            for (int i = 0; i < TerrainMeshColors.Length; i++)
            {
                Color color = TerrainMeshColors[i];
                switch (layer)
                {
                    case 0:
                        color.r = Mathf.Clamp01(color.r - fillPower);
                        color.g = Mathf.Clamp01(color.g - fillPower);
                        break;
                    case 1:
                        color.r = Mathf.Clamp01(color.r + fillPower);
                        color.g = Mathf.Clamp01(color.g - fillPower);
                        break;
                    case 2:
                        color.g = Mathf.Clamp01(color.g + fillPower);
                        break;
                    case 3:
                        color.b = Mathf.Clamp01(color.b + fillPower);
                        break;
                }
                TerrainMeshColors[i] = color;
            }
            TerrainMesh.colors = TerrainMeshColors;
        }

        // PORTED_RVA: 0x53d0214
        private void GenerateGrass(LocationViewController viewController, Material defaultMaterial)
        {
            GrassMesh = new Mesh();
            GrassObject = new GameObject("Chunk_" + X + "_" + Y);
            GrassMeshRenderer = GrassObject.AddComponent<MeshRenderer>();
            GrassMeshRenderer.shadowCastingMode = ShadowCastingMode.On;
            GrassMeshRenderer.receiveShadows = true;
            GrassMeshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            GrassMeshRenderer.lightProbeUsage = LightProbeUsage.Off;
            GrassMeshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            GrassMeshRenderer.sharedMaterial = defaultMaterial;
            GrassMeshFilter = GrassObject.AddComponent<MeshFilter>();
            GrassMeshFilter.sharedMesh = GrassMesh;
            GrassTransform = GrassObject.transform;
            GrassTransform.position = ChunkPosition;
            GrassTransform.SetParent(viewController.GrassChunksTransform, true);
        }

        // PORTED_RVA: 0x53d0900
        private void GenerateGrassMesh()
        {
            int count = GrassInfos.Count;
            Vector3[] vertices = new Vector3[count * 4];
            int[] triangles = new int[count * 6];
            Vector3[] normals = new Vector3[count * 4];
            Vector2[] uv = new Vector2[count * 4];
            Color[] colors = new Color[count * 4];
            int ti = 5;
            int vi = 3;
            foreach (GrassInfo info in GrassInfos)
            {
                float halfWidth = info.Scale.x * 0.5f;
                vertices[vi - 3] = info.Position + info.Rotation * new Vector3(-halfWidth, 0f, 0f);
                vertices[vi - 2] = info.Position + info.Rotation * new Vector3(halfWidth, 0f, 0f);
                vertices[vi - 1] = info.Position + info.Rotation * new Vector3(-halfWidth, info.Scale.y, 0f);
                vertices[vi] = info.Position + info.Rotation * new Vector3(halfWidth, info.Scale.y, 0f);

                triangles[ti - 5] = vi - 3;
                triangles[ti - 4] = vi - 1;
                triangles[ti - 3] = vi - 2;
                triangles[ti - 2] = vi - 1;
                triangles[ti - 1] = vi;
                triangles[ti] = vi - 2;

                normals[vi - 3] = Vector3.up;
                normals[vi - 2] = Vector3.up;
                normals[vi - 1] = Vector3.up;
                normals[vi] = Vector3.up;

                uv[vi - 3] = new Vector2(info.TileCoords.x, info.TileCoords.z);
                uv[vi - 2] = new Vector2(info.TileCoords.y, info.TileCoords.z);
                uv[vi - 1] = new Vector2(info.TileCoords.x, info.TileCoords.w);
                uv[vi] = new Vector2(info.TileCoords.y, info.TileCoords.w);

                float alpha = info.IsBorder ? 1f : 0f;
                colors[vi - 3] = new Color(0f, 1f, 1f, alpha);
                colors[vi - 2] = new Color(0f, 1f, 1f, alpha);
                colors[vi - 1] = new Color(1f, 1f, 1f, alpha);
                colors[vi] = new Color(1f, 1f, 1f, alpha);

                ti += 6;
                vi += 4;
            }
            GrassMesh.Clear();
            GrassMesh.vertices = vertices;
            GrassMesh.normals = normals;
            GrassMesh.colors = colors;
            GrassMesh.uv = uv;
            GrassMesh.triangles = triangles;
            GrassMesh.RecalculateBounds();
        }

        // PORTED_RVA: 0x53d1160
        public void SaveGrassMesh(string sceneGrassChunksFolder, bool saveAssets = false)
        {
        }

        // PORTED_RVA: 0x53d1164
        public void LoadGrassMesh()
        {
        }

        // PORTED_RVA: 0x53d1168
        public void ChangeGrassMaterial(Material material)
        {
            if (GrassMeshRenderer != null)
            {
                GrassMeshRenderer.sharedMaterial = material;
            }
        }

        // PORTED_RVA: 0x53d1200
        public void DrawGrassMesh(float chunkScale, int grassGridResolution, Vector2 grassScale, float grassTranslate, Vector3 brushPosition, float brushRadius, float brushPower, bool erasingMode)
        {
            if (grassGridResolution <= 0)
            {
                return;
            }
            bool dirty = false;
            for (int y = 0; y < grassGridResolution; y++)
            {
                float posZ = ((y - grassGridResolution * 0.5f + 0.5f) / grassGridResolution) * chunkScale;
                for (int x = 0; x < grassGridResolution; x++)
                {
                    if (UnityEngine.Random.value <= brushPower)
                    {
                        float posX = ((x - grassGridResolution * 0.5f + 0.5f) / grassGridResolution) * chunkScale;
                        Vector3 localPos = new Vector3(posX, 0f, posZ);
                        if (Vector3.Distance(localPos + ChunkPosition, brushPosition) < brushRadius)
                        {
                            int key = x + y * grassGridResolution;
                            if (!erasingMode)
                            {
                                if (!GrassInfosKeys.Contains(key))
                                {
                                    GrassInfosKeys.Add(key);
                                    GrassInfos.Add(CreateGrassInfo(GrassTileCountX, GrassTileCountY, localPos, grassTranslate, grassScale));
                                    dirty = true;
                                }
                            }
                            else
                            {
                                if (GrassInfosKeys.Contains(key))
                                {
                                    int idx = GrassInfosKeys.IndexOf(key);
                                    GrassInfosKeys.Remove(key);
                                    GrassInfos.RemoveAt(idx);
                                    dirty = true;
                                }
                            }
                        }
                    }
                }
            }
            if (dirty)
            {
                GenerateGrassMesh();
            }
        }

        // PORTED_RVA: 0x53d1778
        public void FillGrassMesh(float chunkScale, int grassGridResolution, Vector2 grassScale, float grassTranslate, bool erasingMode)
        {
            if (erasingMode)
            {
                GrassInfosKeys.Clear();
                GrassInfos.Clear();
                GenerateGrassMesh();
                return;
            }
            if (grassGridResolution <= 0)
            {
                return;
            }
            bool dirty = false;
            for (int y = 0; y < grassGridResolution; y++)
            {
                float posZ = ((y - grassGridResolution * 0.5f + 0.5f) / grassGridResolution) * chunkScale;
                for (int x = 0; x < grassGridResolution; x++)
                {
                    int key = x + y * grassGridResolution;
                    if (!GrassInfosKeys.Contains(key))
                    {
                        float posX = ((x - grassGridResolution * 0.5f + 0.5f) / grassGridResolution) * chunkScale;
                        Vector3 localPos = new Vector3(posX, 0f, posZ);
                        GrassInfosKeys.Add(key);
                        GrassInfos.Add(CreateGrassInfo(GrassTileCountX, GrassTileCountY, localPos, grassTranslate, grassScale));
                        dirty = true;
                    }
                }
            }
            if (dirty)
            {
                GenerateGrassMesh();
            }
        }

        // PORTED_RVA: 0x53d15d4
        private GrassInfo CreateGrassInfo(int grassTileCountX, int grassTileCountY, Vector3 grassChunkPosition, float grassTranslate, Vector2 grassScale)
        {
            float scale = UnityEngine.Random.Range(grassScale.x, grassScale.y);
            Vector2 circle = UnityEngine.Random.insideUnitCircle;
            int tileX = UnityEngine.Random.Range(0, grassTileCountX);
            float uMin = (float)tileX / grassTileCountX;
            int tileY = UnityEngine.Random.Range(0, grassTileCountY);
            float uMax = uMin + 1f / grassTileCountX;
            float u0 = uMin;
            float u1 = uMax;
            if (UnityEngine.Random.value <= 0.5f)
            {
                u0 = uMax;
                u1 = uMin;
            }
            float v0 = (float)tileY / grassTileCountY;
            float v1 = v0 + 1f / grassTileCountY;
            float dist = UnityEngine.Random.value;
            Vector3 offset = new Vector3(circle.x, 0f, circle.y) * (dist * grassTranslate);
            Quaternion rotation = Quaternion.Euler(20f, UnityEngine.Random.Range(30f, 60f), 0f);
            return new GrassInfo
            {
                Position = grassChunkPosition + offset,
                Rotation = rotation,
                Scale = new Vector3(scale, scale, 1f),
                TileCoords = new Vector4(u0, u1, v0, v1),
                IsBorder = IsBorder
            };
        }

        // PORTED_RVA: 0x53d1a48
        public void Dispose()
        {
        }
    }
}
