// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.ProceduralHelper
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public static class ProceduralHelper
    {
        public struct GrassInfo
        {
            public global::UnityEngine.Vector3 Position;
            public global::UnityEngine.Quaternion Rotation;
            public global::UnityEngine.Vector3 Scale;
            public global::System.Collections.Generic.List<int> Tiling;
            public bool IsBorder;
            public float OrderX;
            public float OrderZ;
        }

        // PORTED_RVA: 0x4ad8198
        public static global::UnityEngine.Mesh GeneratePlaneMesh(global::UnityEngine.GameObject go, int resX = 2, int resZ = 2, float scaleX = 10f, float scaleZ = 10f)
        {
            Mesh mesh = go.GetComponent<MeshFilter>().mesh;
            mesh.Clear();
            Vector3[] vertices = new Vector3[resX * resZ];
            for (int z = 0; z < resZ; z++)
            {
                float zPos = ((float)z / (resZ - 1) - 0.5f) * scaleZ;
                for (int x = 0; x < resX; x++)
                {
                    float xPos = ((float)x / (resX - 1) - 0.5f) * scaleX;
                    vertices[x + z * resX] = new Vector3(xPos, 0f, zPos);
                }
            }
            Vector3[] normals = new Vector3[vertices.Length];
            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = Vector3.up;
            }
            Vector2[] uv = new Vector2[vertices.Length];
            for (int z = 0; z < resZ; z++)
            {
                for (int x = 0; x < resX; x++)
                {
                    uv[x + z * resX] = new Vector2((float)x / (resX - 1), (float)z / (resZ - 1));
                }
            }
            int nbFaces = (resX - 1) * (resZ - 1);
            int[] triangles = new int[nbFaces * 6];
            int t = 0;
            for (int face = 0; face < nbFaces; face++)
            {
                int i = face % (resX - 1) + face / (resZ - 1) * resX;
                triangles[t++] = i + resX;
                triangles[t++] = i + 1;
                triangles[t++] = i;
                triangles[t++] = i + resX;
                triangles[t++] = i + resX + 1;
                triangles[t++] = i + 1;
            }
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x4ad8598
        public static global::UnityEngine.Mesh GeneratePlaneMesh(global::UnityEngine.GameObject go, int resolution = 2, float scale = 10f)
        {
            Mesh mesh = go.GetComponent<MeshFilter>().mesh;
            mesh.Clear();
            Vector3[] vertices = new Vector3[resolution * resolution];
            for (int z = 0; z < resolution; z++)
            {
                float zPos = ((float)z / (resolution - 1) - 0.5f) * scale;
                for (int x = 0; x < resolution; x++)
                {
                    float xPos = ((float)x / (resolution - 1) - 0.5f) * scale;
                    vertices[x + z * resolution] = new Vector3(xPos, 0f, zPos);
                }
            }
            Vector3[] normals = new Vector3[vertices.Length];
            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = Vector3.up;
            }
            Vector2[] uv = new Vector2[vertices.Length];
            for (int z = 0; z < resolution; z++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    uv[x + z * resolution] = new Vector2((float)x / (resolution - 1), (float)z / (resolution - 1));
                }
            }
            int nbFaces = (resolution - 1) * (resolution - 1);
            int[] triangles = new int[nbFaces * 6];
            int t = 0;
            for (int face = 0; face < nbFaces; face++)
            {
                int i = face % (resolution - 1) + face / (resolution - 1) * resolution;
                triangles[t++] = i + resolution;
                triangles[t++] = i + 1;
                triangles[t++] = i;
                triangles[t++] = i + resolution;
                triangles[t++] = i + resolution + 1;
                triangles[t++] = i + 1;
            }
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x4ad895c
        public static global::UnityEngine.Mesh GeneratePlaneMeshWithOffset(global::UnityEngine.GameObject go, int resolution = 2, float scale = 10f)
        {
            Mesh mesh = go.GetComponent<MeshFilter>().mesh;
            mesh.Clear();
            int res = resolution + 3;
            float totalScale = scale + scale * 2f / resolution;
            Vector3[] vertices = new Vector3[res * res];
            for (int z = 0; z < res; z++)
            {
                float zPos = ((float)z / (res - 1) - 0.5f) * totalScale;
                for (int x = 0; x < res; x++)
                {
                    float xPos = ((float)x / (res - 1) - 0.5f) * totalScale;
                    vertices[x + z * res] = new Vector3(xPos, 0f, zPos);
                }
            }
            Vector2[] uv = new Vector2[vertices.Length];
            for (int z = 0; z < res; z++)
            {
                for (int x = 0; x < res; x++)
                {
                    uv[x + z * res] = new Vector2((float)x / (res - 1), (float)z / (res - 1));
                }
            }
            int nbFaces = (res - 1) * (res - 1);
            int[] triangles = new int[nbFaces * 6];
            int t = 0;
            for (int face = 0; face < nbFaces; face++)
            {
                int i = face % (res - 1) + face / (res - 1) * res;
                triangles[t++] = i + res;
                triangles[t++] = i + 1;
                triangles[t++] = i;
                triangles[t++] = i + res;
                triangles[t++] = i + res + 1;
                triangles[t++] = i + 1;
            }
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x4ad8ca4
        public static global::UnityEngine.Mesh GenerateQuadMesh(global::UnityEngine.GameObject go, global::UnityEngine.Vector3 center = default)
        {
            Mesh mesh = go.GetComponent<MeshFilter>().mesh;
            mesh.Clear();
            mesh.vertices = new Vector3[]
            {
                center + new Vector3(-0.5f, -0.5f, 0f),
                center + new Vector3(0.5f, -0.5f, 0f),
                center + new Vector3(-0.5f, 0.5f, 0f),
                center + new Vector3(0.5f, 0.5f, 0f)
            };
            mesh.triangles = new int[] { 0, 2, 1, 2, 3, 1 };
            mesh.normals = new Vector3[]
            {
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back
            };
            mesh.uv = new Vector2[]
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f)
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x4ad8fb0
        public static global::UnityEngine.Mesh GenerateCircleMesh(float angle, float sectorsPerDegree = 0.25f, float radius = 1.01f)
        {
            Mesh mesh = new Mesh();
            int sectorsCount = Mathf.RoundToInt(angle * sectorsPerDegree);
            int verticesCount = sectorsCount + 2;
            Vector3[] vertices = new Vector3[verticesCount];
            vertices[0] = Vector3.zero;
            float currentAngle = -angle * 0.5f * Mathf.Deg2Rad;
            float step = angle / sectorsCount * Mathf.Deg2Rad;
            for (int i = 1; i < verticesCount; i++)
            {
                vertices[i] = new Vector3(Mathf.Sin(currentAngle) * radius, 0f, Mathf.Cos(currentAngle) * radius);
                currentAngle += step;
            }
            mesh.vertices = vertices;
            int[] triangles = new int[sectorsCount * 3];
            for (int i = 0, v = 2; i < triangles.Length; i += 3, v++)
            {
                triangles[i] = 0;
                triangles[i + 1] = v - 1;
                triangles[i + 2] = v;
            }
            mesh.triangles = triangles;
            Vector3[] normals = new Vector3[verticesCount];
            for (int i = 0; i < verticesCount; i++)
            {
                normals[i] = Vector3.up;
            }
            mesh.normals = normals;
            Vector2[] uv = new Vector2[verticesCount];
            for (int i = 0; i < verticesCount; i++)
            {
                uv[i] = new Vector2(vertices[i].x * 0.5f + 0.5f, vertices[i].z * 0.5f + 0.5f);
            }
            mesh.uv = uv;
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x4ad938c
        public static global::UnityEngine.Mesh GenerateArrowMesh(global::UnityEngine.Vector2 size)
        {
            Mesh mesh = new Mesh();
            mesh.vertices = new Vector3[]
            {
                new Vector3(-size.x * 0.5f, 0f, 0f),
                new Vector3(size.x * 0.5f, 0f, 0f),
                new Vector3(-size.x * 0.5f, 0f, size.y),
                new Vector3(size.x * 0.5f, 0f, size.y)
            };
            mesh.triangles = new int[] { 0, 3, 1, 0, 2, 3 };
            Vector3[] normals = new Vector3[4];
            for (int i = 0; i < 4; i++)
            {
                normals[i] = Vector3.up;
            }
            mesh.normals = normals;
            mesh.uv = new Vector2[]
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f)
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x4ad9628
        public static global::UnityEngine.Mesh GenerateGrassMesh(global::UnityEngine.GameObject go, global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.ProceduralHelper.GrassInfo> grassInfos)
        {
            Mesh mesh = go.GetComponent<MeshFilter>().mesh;
            mesh.Clear();
            Vector3[] vertices = new Vector3[grassInfos.Count * 4];
            int[] triangles = new int[grassInfos.Count * 6];
            Vector3[] normals = new Vector3[grassInfos.Count * 4];
            Vector2[] uv = new Vector2[grassInfos.Count * 4];
            Color32[] colors = new Color32[grassInfos.Count * 4];
            int v = 0;
            int t = 0;
            foreach (GrassInfo grassInfo in grassInfos)
            {
                vertices[v] = grassInfo.Position + grassInfo.Rotation * new Vector3(-grassInfo.Scale.x * 0.5f, 0f, 0f);
                vertices[v + 1] = grassInfo.Position + grassInfo.Rotation * new Vector3(grassInfo.Scale.x * 0.5f, 0f, 0f);
                vertices[v + 2] = grassInfo.Position + grassInfo.Rotation * new Vector3(-grassInfo.Scale.x * 0.5f, grassInfo.Scale.y, 0f);
                vertices[v + 3] = grassInfo.Position + grassInfo.Rotation * new Vector3(grassInfo.Scale.x * 0.5f, grassInfo.Scale.y, 0f);
                triangles[t] = v;
                triangles[t + 1] = v + 2;
                triangles[t + 2] = v + 1;
                triangles[t + 3] = v + 2;
                triangles[t + 4] = v + 3;
                triangles[t + 5] = v + 1;
                normals[v] = Vector3.up;
                normals[v + 1] = Vector3.up;
                normals[v + 2] = Vector3.up;
                normals[v + 3] = Vector3.up;
                int tileX = grassInfo.Tiling[0];
                int tileY = grassInfo.Tiling[1];
                int rx = Random.Range(0, tileX);
                int ry = Random.Range(0, tileY);
                float flip = Random.value;
                float u0 = (float)rx / tileX;
                float v0 = (float)ry / tileY;
                float u1 = u0 + 1f / tileX;
                float v1 = v0 + 1f / tileY;
                if (flip > 0.5f)
                {
                    uv[v] = new Vector2(u0, v0);
                    uv[v + 1] = new Vector2(u1, v0);
                    uv[v + 2] = new Vector2(u0, v1);
                    uv[v + 3] = new Vector2(u1, v1);
                }
                else
                {
                    uv[v] = new Vector2(u1, v0);
                    uv[v + 1] = new Vector2(u0, v0);
                    uv[v + 2] = new Vector2(u1, v1);
                    uv[v + 3] = new Vector2(u0, v1);
                }
                byte alpha = (byte)(grassInfo.IsBorder ? 255 : 0);
                Color32 bottomColor = new Color32(0, 255, 255, alpha);
                Color32 topColor = new Color32(255, 255, 255, alpha);
                colors[v] = bottomColor;
                colors[v + 1] = bottomColor;
                colors[v + 2] = topColor;
                colors[v + 3] = topColor;
                v += 4;
                t += 6;
            }
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.colors32 = colors;
            mesh.RecalculateBounds();
            return mesh;
        }

        // PORTED_RVA: 0x4ad9f90
        public static global::UnityEngine.GameObject CreateEmptyGameObject(global::UnityEngine.Material material = default, string name = "GameObject", string layer = "Default", bool castShadows = false, bool receiveShadows = false)
        {
            return CreateEmptyGameObject(material, name, LayerMask.NameToLayer(layer), castShadows, receiveShadows);
        }

        // PORTED_RVA: 0x4ad9fdc
        public static global::UnityEngine.GameObject CreateEmptyGameObject(global::UnityEngine.Material material, string name, int layer, bool castShadows = false, bool receiveShadows = false)
        {
            GameObject go = new GameObject(name);
            go.layer = layer;
            go.AddComponent<MeshFilter>();
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.receiveShadows = receiveShadows;
            renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.sharedMaterial = material;
            return go;
        }

        // PORTED_RVA: 0x4ada114
        public static void CreateExitCollider(float chunkScale, int chunksCountX, int chunksCountZ, int chunkBorder, out global::UnityEngine.GameObject go, out global::UnityEngine.Mesh mesh)
        {
            float sizeX = (chunksCountX - chunkBorder * 2) * chunkScale + chunkScale * 0.5f;
            float sizeZ = (chunksCountZ - chunkBorder * 2) * chunkScale + chunkScale * 0.5f;
            GenerateColliderMesh(out go, out mesh, sizeX, sizeZ);
        }

        // PORTED_RVA: 0x4ada14c
        private static void GenerateColliderMesh(out global::UnityEngine.GameObject go, out global::UnityEngine.Mesh mesh, float sizeX, float sizeZ, float offset = 0f)
        {
            float minX = -sizeX * 0.5f - offset;
            float maxX = sizeX * 0.5f + offset;
            float minZ = -sizeZ * 0.5f - offset;
            float maxZ = sizeZ * 0.5f + offset;
            Vector3[] vertices = new Vector3[]
            {
                new Vector3(minX, 5f, minZ),
                new Vector3(maxX, 5f, minZ),
                new Vector3(minX, 5f, maxZ),
                new Vector3(maxX, 5f, maxZ),
                new Vector3(minX, 0f, minZ),
                new Vector3(maxX, 0f, minZ),
                new Vector3(minX, 0f, maxZ),
                new Vector3(maxX, 0f, maxZ)
            };
            int[] triangles = new int[]
            {
                0, 4, 1,
                4, 5, 1,
                5, 7, 3,
                5, 3, 1,
                6, 2, 7,
                2, 3, 7,
                0, 2, 6,
                0, 6, 4
            };
            Vector3[] normals = new Vector3[]
            {
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back
            };
            mesh = new Mesh
            {
                vertices = vertices,
                triangles = triangles,
                normals = normals
            };
            mesh.RecalculateBounds();
            go = new GameObject("exit_collider");
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        // PORTED_RVA: 0x4ada674
        public static void CreateExitCollider(float chunkScale, int chunksCountX, int chunksCountZ, int chunkBorder, float leaveBorder, float exitColliderOffset, out global::UnityEngine.GameObject go, out global::UnityEngine.Mesh mesh)
        {
            float sizeX = (chunksCountX - chunkBorder * 2) * chunkScale + leaveBorder * 2f;
            float sizeZ = (chunksCountZ - chunkBorder * 2) * chunkScale + leaveBorder * 2f;
            GenerateColliderMesh(out go, out mesh, sizeX, sizeZ, exitColliderOffset);
        }

        // PORTED_RVA: 0x4ada6a4
        public static global::UnityEngine.Mesh CombineMesh(global::UnityEngine.GameObject combineObject, bool includeInactive)
        {
            Transform combineTransform = combineObject.transform;
            MeshFilter combineMeshFilter = combineObject.GetComponent<MeshFilter>();
            Mesh oldMesh = combineMeshFilter.sharedMesh;
            combineMeshFilter.mesh = null;
            if (oldMesh != null)
            {
                Object.Destroy(oldMesh);
            }
            MeshFilter[] meshFilters = combineObject.GetComponentsInChildren<MeshFilter>(includeInactive);
            int count = 0;
            for (int i = 0; i < meshFilters.Length; i++)
            {
                if (!meshFilters[i].CompareTag("IgnoreMeshCombine") && meshFilters[i].sharedMesh != null)
                {
                    count++;
                }
            }
            CombineInstance[] combineInstances = new CombineInstance[count];
            int index = 0;
            for (int i = 0; i < meshFilters.Length; i++)
            {
                MeshFilter meshFilter = meshFilters[i];
                if (!meshFilter.CompareTag("IgnoreMeshCombine") && meshFilter.sharedMesh != null)
                {
                    CombineInstance combineInstance = default;
                    combineInstance.mesh = meshFilter.sharedMesh;
                    combineInstance.transform = combineTransform.worldToLocalMatrix * meshFilter.transform.localToWorldMatrix;
                    meshFilter.GetComponent<MeshRenderer>().enabled = false;
                    combineInstances[index] = combineInstance;
                    index++;
                }
            }
            Mesh mesh = new Mesh();
            mesh.CombineMeshes(combineInstances);
            combineMeshFilter.mesh = mesh;
            combineObject.GetComponent<MeshRenderer>().enabled = true;
            combineObject.SetActive(true);
            return mesh;
        }
    }
}
