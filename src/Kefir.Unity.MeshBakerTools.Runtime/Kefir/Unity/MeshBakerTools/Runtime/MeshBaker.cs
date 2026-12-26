// PORTED_CLASS: Kefir.Unity.MeshBakerTools.Runtime.MeshBaker
using System;
using System.Collections.Generic;
using Kefir.Unity.AtlasPacker.Runtime;
using UnityEngine;

namespace Kefir.Unity.MeshBakerTools.Runtime
{
    public static class MeshBaker
    {
        // PORTED_RVA: 0x8c57b98
        public static void Bake(Vector2Int maxAtlasSize, AtlasCompression atlasCompression, bool destroyInsteadOfDisable, BakeSet bakeSet, GameObject rootGameObject, byte usedUvs)
        {
            if (bakeSet.onlyBakeMeshes)
            {
                BakeMeshOnly(bakeSet, rootGameObject);
            }
            else
            {
                BakeWithAtlases(maxAtlasSize, atlasCompression, bakeSet, rootGameObject);
            }

            if (destroyInsteadOfDisable && Application.isPlaying)
            {
                for (int i = 0; i < bakeSet.rendererSetups.Count; i++)
                {
                    UnityEngine.Object.Destroy(bakeSet.rendererSetups[i].renderer.gameObject);
                }
            }
            else
            {
                for (int i = 0; i < bakeSet.rendererSetups.Count; i++)
                {
                    bakeSet.rendererSetups[i].renderer.gameObject.SetActive(false);
                }
            }
        }

        // PORTED_RVA: 0x8c57d40
        private static void BakeMeshOnly(BakeSet bakeSet, GameObject rootGameObject)
        {
            bakeSet.bakedObject = new GameObject(bakeSet.combinedObjectName);
            bakeSet.bakedObject.transform.position = bakeSet.bakedWorldPosition;

            CombineInstance[] combineInstances = new CombineInstance[bakeSet.rendererSetups.Count];
            Mesh[] temporaryMeshes = new Mesh[bakeSet.rendererSetups.Count];
            Matrix4x4 worldToLocalMatrix = bakeSet.bakedObject.transform.worldToLocalMatrix;

            for (int i = 0; i < bakeSet.rendererSetups.Count; i++)
            {
                Renderer renderer = bakeSet.rendererSetups[i].renderer;
                Mesh mesh = CopyMeshFromRenderer(renderer);
                if (bakeSet.lightmapUv1Shift)
                {
                    Vector4 scaleOffset = Application.isPlaying
                        ? renderer.GetComponent<BakedLightmapData>().m_RendererInfo[0].lightmapOffsetScale
                        : renderer.lightmapScaleOffset;
                    ShiftUv1(ref mesh, renderer, scaleOffset);
                }

                temporaryMeshes[i] = mesh;
                combineInstances[i].mesh = mesh;
                combineInstances[i].transform = worldToLocalMatrix * renderer.transform.localToWorldMatrix;
            }

            Mesh combinedMesh = CombineMeshes(bakeSet.combinedObjectName + "_bakedMesh", combineInstances, temporaryMeshes);
            bakeSet.bakedObject.AddComponent<MeshFilter>().sharedMesh = combinedMesh;
            MeshRenderer meshRenderer = bakeSet.bakedObject.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = bakeSet.rendererSetups[0].renderer.sharedMaterial;
            meshRenderer.shadowCastingMode = bakeSet.shadowCastingMode;
            bakeSet.bakedObject.transform.parent = rootGameObject.transform;
            bakeSet.bakedObject.layer = bakeSet.Layer;

            if (bakeSet.lightmapUv1Shift && Application.isPlaying)
            {
                if (Application.isPlaying)
                {
                    bakeSet.bakedObject.isStatic = true;
                    BakedLightmapData.Create(bakeSet.bakedObject, meshRenderer, bakeSet.rendererSetups[0].renderer.GetComponent<BakedLightmapData>().m_Lightmaps).Init();
                }
                else
                {
                    meshRenderer.lightmapIndex = 0;
                    meshRenderer.lightmapScaleOffset = Vector4.one;
                }
            }
        }

        // PORTED_RVA: 0x8c582c8
        private static void BakeWithAtlases(Vector2Int maxAtlasSize, AtlasCompression atlasCompression, BakeSet bakeSet, GameObject rootGameObject)
        {
            Material material = SetupMaterial(bakeSet);
            List<RendererSetup> uniqueRendererSetups = CollectUniqueRendererSetups(bakeSet.rendererSetups, out int[] uvIndices);
            Rect[] uvs = BakeAtlases(maxAtlasSize, atlasCompression, bakeSet, uniqueRendererSetups, material);

            bakeSet.bakedObject = new GameObject(bakeSet.combinedObjectName);
            bakeSet.bakedObject.transform.position = bakeSet.bakedWorldPosition;

            Mesh combinedMesh = BakeMeshes(bakeSet, uvs, uvIndices);
            bakeSet.bakedObject.AddComponent<MeshFilter>().sharedMesh = combinedMesh;
            MeshRenderer meshRenderer = bakeSet.bakedObject.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = bakeSet.shadowCastingMode;
            if (bakeSet.lightmapUv1Shift)
            {
                meshRenderer.lightmapIndex = bakeSet.lightmapIndex;
                meshRenderer.lightmapScaleOffset = Vector4.one;
            }

            bakeSet.bakedObject.transform.parent = rootGameObject.transform;
            bakeSet.bakedObject.layer = bakeSet.Layer;

            if (bakeSet.lightmapUv1Shift && Application.isPlaying)
            {
                if (Application.isPlaying)
                {
                    bakeSet.bakedObject.isStatic = true;
                    BakedLightmapData.Create(bakeSet.bakedObject, meshRenderer, bakeSet.rendererSetups[0].renderer.GetComponent<BakedLightmapData>().m_Lightmaps).Init();
                }
                else
                {
                    meshRenderer.lightmapIndex = bakeSet.lightmapIndex;
                    meshRenderer.lightmapScaleOffset = Vector4.one;
                }
            }
        }

        // PORTED_RVA: 0x8c5863c
        private static Mesh CopyMeshFromRenderer(Renderer renderer)
        {
            if (renderer is MeshRenderer)
            {
                return UnityEngine.Object.Instantiate(renderer.GetComponent<MeshFilter>().sharedMesh);
            }

            if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
            {
                Mesh mesh = new Mesh();
                skinnedMeshRenderer.BakeMesh(mesh);
                return mesh;
            }

            Debug.LogError("renderer " + renderer.name + " is not MeshRenderer or SkinnedMeshRenderer", renderer);
            return new Mesh();
        }

        // PORTED_RVA: 0x8c58850
        private static void ShiftUv1(ref Mesh mesh, Renderer renderer, Vector4 scaleOffset)
        {
            Vector2[] uv2 = mesh.uv2;
            if (uv2 == null || uv2.Length == 0)
            {
                Debug.LogError("У объекта " + renderer.name + " нет Generated Lightmap (UV1)");
                return;
            }

            for (int i = 0; i < uv2.Length; i++)
            {
                uv2[i] = new Vector2(uv2[i].x * scaleOffset.x + scaleOffset.z, uv2[i].y * scaleOffset.y + scaleOffset.w);
            }

            mesh.uv2 = uv2;
        }

        // PORTED_RVA: 0x8c58998
        private static Mesh CombineMeshes(string meshName, CombineInstance[] meshCombineInstances, Mesh[] temporaryMeshes)
        {
            Mesh mesh = new Mesh();
            mesh.name = meshName;
            mesh.CombineMeshes(meshCombineInstances, true, true);
            for (int i = 0; i < temporaryMeshes.Length; i++)
            {
                DestroyObject(temporaryMeshes[i]);
            }

            return mesh;
        }

        // PORTED_RVA: 0x8c58b8c
        private static Material SetupMaterial(BakeSet bakeSet)
        {
            Material material = new Material(bakeSet.shader);
            material.name = bakeSet.combinedObjectName + "_atlasMaterial";
            foreach (string keyword in bakeSet.enabledKeywords)
            {
                material.EnableKeyword(keyword);
            }

            foreach (FloatProperty prop in bakeSet.floatProperties)
            {
                material.SetFloat(prop.Name, prop.Value);
            }

            foreach (StringProperty prop in bakeSet.stringProperties)
            {
                material.SetOverrideTag(prop.Key, prop.Value);
            }

            material.renderQueue = bakeSet.renderQueue;
            return material;
        }

        // PORTED_RVA: 0x8c58f34
        private static List<RendererSetup> CollectUniqueRendererSetups(List<RendererSetup> rendererSetups, out int[] uvIndices)
        {
            List<RendererSetup> unique = new List<RendererSetup>(rendererSetups.Count);
            Dictionary<RendererSetup, int> lookup = new Dictionary<RendererSetup, int>(rendererSetups.Count);
            uvIndices = new int[rendererSetups.Count];
            for (int i = 0; i < rendererSetups.Count; i++)
            {
                RendererSetup setup = rendererSetups[i];
                if (setup.sameSetupIndex >= 0)
                {
                    setup = rendererSetups[setup.sameSetupIndex];
                }

                if (!lookup.TryGetValue(setup, out int index))
                {
                    index = unique.Count;
                    unique.Add(setup);
                    lookup.Add(setup, index);
                }

                uvIndices[i] = index;
            }

            return unique;
        }

        // PORTED_RVA: 0x8c591b0
        private static Rect[] BakeAtlases(Vector2Int maxAtlasSize, AtlasCompression atlasCompression, BakeSet bakeSet, List<RendererSetup> uniqueRendererSetups, Material material)
        {
            Rect[] uvs = new Rect[uniqueRendererSetups.Count];
            List<Vector2Int> textureSizes = new List<Vector2Int>(uniqueRendererSetups.Count);
            for (int i = 0; i < uniqueRendererSetups.Count; i++)
            {
                textureSizes.Add(uniqueRendererSetups[i].maxTextureSize);
            }

            Vector2Int layoutSize = AtlasPackerExt.CalculateLayout(textureSizes, ref uvs);
            Vector2Int atlasSize = new Vector2Int(
                layoutSize.x < maxAtlasSize.x ? layoutSize.x : maxAtlasSize.x,
                layoutSize.y < maxAtlasSize.y ? layoutSize.y : maxAtlasSize.y);

            foreach (AtlasSetup atlasSetup in bakeSet.atlasSetups)
            {
                Kefir.Unity.AtlasPacker.Runtime.AtlasPacker.Compress compress = atlasCompression switch
                {
                    AtlasCompression.PerAtlasSetup => atlasSetup.compression,
                    AtlasCompression.ForceOn => Kefir.Unity.AtlasPacker.Runtime.AtlasPacker.Compress.Compress,
                    _ => Kefir.Unity.AtlasPacker.Runtime.AtlasPacker.Compress.None,
                };
                Texture2D texture = Kefir.Unity.AtlasPacker.Runtime.AtlasPacker.BakeTextures(atlasSetup.SourceTextures, uvs.AsSpan(), atlasSize, atlasSetup.Format, compress);
                texture.name = "atlas" + atlasSetup.PropertyName;
                material.SetTexture(atlasSetup.PropertyName, texture);
            }

            return uvs;
        }

        // PORTED_RVA: 0x8c59594
        private static Mesh BakeMeshes(BakeSet bakeSet, Rect[] uvs, int[] uvIndices)
        {
            CombineInstance[] combineInstances = new CombineInstance[bakeSet.rendererSetups.Count];
            Mesh[] temporaryMeshes = new Mesh[bakeSet.rendererSetups.Count];
            Matrix4x4 worldToLocalMatrix = bakeSet.bakedObject.transform.worldToLocalMatrix;

            for (int i = 0; i < bakeSet.rendererSetups.Count; i++)
            {
                Renderer renderer = bakeSet.rendererSetups[i].renderer;
                Mesh mesh = CopyMeshFromRenderer(renderer);
                RemapUv(mesh, uvs[uvIndices[i]]);
                if (bakeSet.lightmapUv1Shift)
                {
                    Vector4 scaleOffset = Application.isPlaying
                        ? renderer.GetComponent<BakedLightmapData>().m_RendererInfo[0].lightmapOffsetScale
                        : renderer.lightmapScaleOffset;
                    ShiftUv1(ref mesh, renderer, scaleOffset);
                }

                temporaryMeshes[i] = mesh;
                combineInstances[i].mesh = mesh;
                combineInstances[i].transform = worldToLocalMatrix * renderer.transform.localToWorldMatrix;
            }

            return CombineMeshes(bakeSet.combinedObjectName + "_bakedMesh", combineInstances, temporaryMeshes);
        }

        // PORTED_RVA: 0x8c598d8
        private static void RemapUv(Mesh mesh, Rect rect)
        {
            Vector2[] uv = mesh.uv;
            for (int i = 0; i < uv.Length; i++)
            {
                uv[i] = new Vector2(rect.x + uv[i].x * rect.width, rect.y + uv[i].y * rect.height);
            }

            mesh.uv = uv;
        }

        // PORTED_RVA: 0x8c599c4
        private static void DestroyObject(UnityEngine.Object obj)
        {
            if (!obj)
            {
                return;
            }

            if (Application.isPlaying)
            {
                UnityEngine.Object.Destroy(obj);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(obj);
            }
        }
    }
}
