using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Assets.Core.Any
{
    internal static class RuntimeStaticBatcher
    {
        private const float GlobalMapCellSize = 120f;
        private const float BattleCellSize = 18f;
        private const int MaxBatchVertices = 56000;

        private static readonly ShaderTagId LightModeTagId = new ShaderTagId("LightMode");
        private static readonly ShaderTagId ShadowCasterTagId = new ShaderTagId("ShadowCaster");
        private static readonly Dictionary<Shader, bool> _shaderHasShadowCaster = new Dictionary<Shader, bool>();

        private struct CellKey : IEquatable<CellKey>
        {
            public readonly int CellX;
            public readonly int CellZ;
            public readonly int MaterialId;
            public readonly int Layer;
            public readonly ShadowCastingMode ShadowMode;
            public readonly bool ReceiveShadows;

            public CellKey(int cx, int cz, int matId, int layer, ShadowCastingMode shadowMode, bool receiveShadows)
            {
                CellX = cx;
                CellZ = cz;
                MaterialId = matId;
                Layer = layer;
                ShadowMode = shadowMode;
                ReceiveShadows = receiveShadows;
            }

            public bool Equals(CellKey other)
            {
                return CellX == other.CellX &&
                       CellZ == other.CellZ &&
                       MaterialId == other.MaterialId &&
                       Layer == other.Layer &&
                       ShadowMode == other.ShadowMode &&
                       ReceiveShadows == other.ReceiveShadows;
            }

            public override bool Equals(object obj) => obj is CellKey other && Equals(other);

            public override int GetHashCode()
            {
                unchecked
                {
                    int h = CellX * 73856093;
                    h ^= CellZ * 19349663;
                    h ^= MaterialId * 83492791;
                    h ^= (Layer << 6) | ((int)ShadowMode << 2) | (ReceiveShadows ? 1 : 0);
                    return h;
                }
            }
        }

        public static void OptimizeOverlayCameras(Camera baseCamera)
        {
            UniversalAdditionalCameraData baseData = null;
            if (baseCamera != null &&
                baseCamera.TryGetComponent<UniversalAdditionalCameraData>(out UniversalAdditionalCameraData candidate) &&
                candidate.renderType == CameraRenderType.Base)
            {
                baseData = candidate;
            }
            else
            {
                Camera[] allCams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
                for (int i = 0; i < allCams.Length; i++)
                {
                    Camera c = allCams[i];
                    if (c != null && c.enabled && c.gameObject.activeInHierarchy &&
                        c.TryGetComponent<UniversalAdditionalCameraData>(out UniversalAdditionalCameraData u) &&
                        u.renderType == CameraRenderType.Base && u.cameraStack != null && u.cameraStack.Count > 0)
                    {
                        baseCamera = c;
                        baseData = u;
                        break;
                    }
                }
            }
            if (baseData == null)
            {
                return;
            }
            List<Camera> stack = baseData.cameraStack;
            if (stack == null)
            {
                return;
            }

            Camera uiCam = null;
            Camera uiPointsCam = null;
            Camera iconsCam = null;
            Camera cloudsCam = null;
            for (int i = stack.Count - 1; i >= 0; i--)
            {
                Camera overlay = stack[i];
                if (overlay == null)
                {
                    stack.RemoveAt(i);
                    continue;
                }
                if (overlay.name == "UICamera") uiCam = overlay;
                else if (overlay.name == "UIPointsCamera") uiPointsCam = overlay;
                else if (overlay.name == "IconsCamera") iconsCam = overlay;
                else if (overlay.name == "CloudsCamera") cloudsCam = overlay;
            }

            // Merge identical ortho UIPointsCamera into UICamera on GlobalMap (-1 full URP pass/frame)
            if (uiCam != null && uiPointsCam != null && uiPointsCam.orthographic == uiCam.orthographic)
            {
                Canvas[] canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                for (int i = 0; i < canvases.Length; i++)
                {
                    Canvas c = canvases[i];
                    if (c != null && c.worldCamera == uiPointsCam)
                    {
                        c.worldCamera = uiCam;
                        c.overrideSorting = true;
                        if (c.sortingOrder >= 0) c.sortingOrder = -10;
                    }
                }
                uiCam.cullingMask |= uiPointsCam.cullingMask;
                uiPointsCam.enabled = false;
                stack.Remove(uiPointsCam);
                CameraDrag[] drags = UnityEngine.Object.FindObjectsByType<CameraDrag>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                for (int i = 0; i < drags.Length; i++)
                {
                    if (drags[i] != null && drags[i].PointsCamera == uiPointsCam)
                    {
                        drags[i].PointsCamera = null;
                    }
                }
            }

            // Merge identical perspective CloudsCamera into IconsCamera on GlobalMap (-1 full URP pass/frame)
            if (iconsCam != null && cloudsCam != null &&
                !iconsCam.orthographic && !cloudsCam.orthographic &&
                Mathf.Abs(iconsCam.fieldOfView - cloudsCam.fieldOfView) < 0.01f)
            {
                iconsCam.cullingMask |= cloudsCam.cullingMask;
                cloudsCam.enabled = false;
                stack.Remove(cloudsCam);
            }

            for (int i = 0; i < stack.Count; i++)
            {
                Camera overlay = stack[i];
                if (overlay == null)
                {
                    continue;
                }
                overlay.allowHDR = false;
                overlay.allowMSAA = false;
                if (overlay.TryGetComponent<UniversalAdditionalCameraData>(out UniversalAdditionalCameraData uacd))
                {
                    uacd.renderShadows = false;
                    uacd.renderPostProcessing = false;
                    uacd.requiresDepthOption = CameraOverrideOption.Off;
                    uacd.requiresColorOption = CameraOverrideOption.Off;
                    uacd.antialiasing = AntialiasingMode.None;
                    uacd.stopNaN = false;
                }
            }
        }

        public static void OptimizeUiCanvases()
        {
            UnityEngine.UI.Graphic[] graphics = UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < graphics.Length; i++)
            {
                UnityEngine.UI.Graphic g = graphics[i];
                if (g != null && g.canvasRenderer != null)
                {
                    g.canvasRenderer.cullTransparentMesh = true;
                }
            }
        }

        public static void OptimizeGlobalMapScene(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded)
            {
                return;
            }

            GameObject batchRoot = new GameObject("_RuntimeCombinedGlobalMap");
            SceneManager.MoveGameObjectToScene(batchRoot, scene);

            GameObject[] roots = scene.GetRootGameObjects();
            List<MeshRenderer> buffer = new List<MeshRenderer>(2048);
            Dictionary<CellKey, List<MeshRenderer>> readableCells = new Dictionary<CellKey, List<MeshRenderer>>();
            Dictionary<CellKey, List<MeshRenderer>> nonReadableCells = new Dictionary<CellKey, List<MeshRenderer>>();

            for (int r = 0; r < roots.Length; r++)
            {
                GameObject root = roots[r];
                if (root == null || root == batchRoot)
                {
                    continue;
                }
                buffer.Clear();
                root.GetComponentsInChildren<MeshRenderer>(false, buffer);
                for (int i = 0; i < buffer.Count; i++)
                {
                    MeshRenderer mr = buffer[i];
                    if (mr == null || !mr.enabled || !mr.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    DisableNoOpShadowCasting(mr);

                    if (mr.isPartOfStaticBatch || mr.HasPropertyBlock() || mr.lightmapIndex >= 0)
                    {
                        continue;
                    }

                    Material[] sharedMats = mr.sharedMaterials;
                    if (sharedMats == null || sharedMats.Length != 1 || sharedMats[0] == null || sharedMats[0].shader == null)
                    {
                        continue;
                    }

                    Material mat = sharedMats[0];
                    string shaderName = mat.shader.name;
                    if (shaderName != "LDoE/GlobalMap/Parts" &&
                        shaderName != "LDoE/GlobalMap/SandDecal" &&
                        shaderName != "LDoE/GlobalMap/GroundOverWater" &&
                        shaderName != "LDoE/GlobalMap/Trees" &&
                        shaderName != "LDoE/GlobalMap/ObjectOutline" &&
                        shaderName != "LDoE/GlobalMap/ObjectsWithOutline" &&
                        shaderName != "LDoE/GlobalMap/Objects")
                    {
                        continue;
                    }

                    if (IsDynamicGlobalMapObject(mr.transform))
                    {
                        continue;
                    }

                    MeshFilter mf = mr.GetComponent<MeshFilter>();
                    if (mf == null || mf.sharedMesh == null || mf.sharedMesh.vertexCount == 0)
                    {
                        if (mf != null && (mf.sharedMesh == null || mf.sharedMesh.vertexCount == 0) &&
                            mr.sharedMaterial != null && mr.sharedMaterial.shader != null &&
                            mr.sharedMaterial.shader.name == "LDoE/GlobalMap/Parts")
                        {
                            mr.enabled = false;
                        }
                        continue;
                    }
                    if (mf.sharedMesh.subMeshCount != 1)
                    {
                        continue;
                    }

                    Vector3 pos = mr.bounds.center;
                    int cx = Mathf.FloorToInt(pos.x / GlobalMapCellSize);
                    int cz = Mathf.FloorToInt(pos.z / GlobalMapCellSize);
                    CellKey key = new CellKey(cx, cz, mat.GetInstanceID(), mr.gameObject.layer, mr.shadowCastingMode, mr.receiveShadows);
                    var targetDict = mf.sharedMesh.isReadable ? readableCells : nonReadableCells;
                    if (!targetDict.TryGetValue(key, out List<MeshRenderer> list))
                    {
                        list = new List<MeshRenderer>(32);
                        targetDict[key] = list;
                    }
                    list.Add(mr);
                }
            }

            CombineReadableCells(readableCells, batchRoot);
            StaticBatchNonReadableCells(nonReadableCells, batchRoot);

            // Pause off-screen looping particle systems on GlobalMap so 16+ distant zones don't simulate every frame
            List<ParticleSystem> psBuf = new List<ParticleSystem>(64);
            for (int r = 0; r < roots.Length; r++)
            {
                GameObject root = roots[r];
                if (root == null) continue;
                psBuf.Clear();
                root.GetComponentsInChildren<ParticleSystem>(true, psBuf);
                for (int i = 0; i < psBuf.Count; i++)
                {
                    var main = psBuf[i].main;
                    if (main.loop)
                    {
                        main.cullingMode = ParticleSystemCullingMode.Pause;
                    }
                }
            }
        }

        public static void OptimizeBattleRenderers(Transform locationRoot)
        {
            if (locationRoot == null)
            {
                return;
            }

            List<Renderer> allRenderers = new List<Renderer>(512);
            locationRoot.GetComponentsInChildren<Renderer>(false, allRenderers);
            Dictionary<CellKey, List<MeshRenderer>> readableCells = new Dictionary<CellKey, List<MeshRenderer>>();
            Dictionary<CellKey, List<MeshRenderer>> nonReadableCells = new Dictionary<CellKey, List<MeshRenderer>>();

            for (int i = 0; i < allRenderers.Count; i++)
            {
                Renderer r = allRenderers[i];
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy)
                {
                    continue;
                }

                DisableNoOpShadowCasting(r);

                MeshRenderer mr = r as MeshRenderer;
                if (mr == null || mr.isPartOfStaticBatch || mr.HasPropertyBlock() || mr.lightmapIndex >= 0)
                {
                    continue;
                }

                Material[] sharedMats = mr.sharedMaterials;
                if (sharedMats == null || sharedMats.Length != 1 || sharedMats[0] == null || sharedMats[0].shader == null)
                {
                    continue;
                }

                Material mat = sharedMats[0];
                string shaderName = mat.shader.name;
                bool eligible = shaderName == "LDoE/Unlit/Alpha" ||
                                shaderName == "LDoE/Foliage" ||
                                shaderName == "LDoE/VertexLit" ||
                                (shaderName == "LDoE/Terrain" && !mat.IsKeywordEnabled("REFLECTIONS"));
                if (!eligible)
                {
                    continue;
                }

                if (IsDynamicBattleObject(mr.transform))
                {
                    continue;
                }

                MeshFilter mf = mr.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null || mf.sharedMesh.vertexCount == 0 || mf.sharedMesh.subMeshCount != 1)
                {
                    continue;
                }

                Vector3 pos = mr.bounds.center;
                int cx = Mathf.FloorToInt(pos.x / BattleCellSize);
                int cz = Mathf.FloorToInt(pos.z / BattleCellSize);
                CellKey key = new CellKey(cx, cz, mat.GetInstanceID(), mr.gameObject.layer, mr.shadowCastingMode, mr.receiveShadows);
                var targetDict = mf.sharedMesh.isReadable ? readableCells : nonReadableCells;
                if (!targetDict.TryGetValue(key, out List<MeshRenderer> list))
                {
                    list = new List<MeshRenderer>(16);
                    targetDict[key] = list;
                }
                list.Add(mr);
            }

            if (readableCells.Count > 0 || nonReadableCells.Count > 0)
            {
                GameObject batchRoot = new GameObject("_RuntimeCombinedBattle");
                batchRoot.transform.SetParent(locationRoot, false);
                CombineReadableCells(readableCells, batchRoot);
                StaticBatchNonReadableCells(nonReadableCells, batchRoot);
            }
        }

        private static void CombineReadableCells(Dictionary<CellKey, List<MeshRenderer>> cells, GameObject batchRoot)
        {
            List<CombineInstance> combines = new List<CombineInstance>(128);
            List<MeshRenderer> chunkSources = new List<MeshRenderer>(128);
            int chunkIdx = 0;

            foreach (KeyValuePair<CellKey, List<MeshRenderer>> kv in cells)
            {
                List<MeshRenderer> list = kv.Value;
                if (list.Count < 2)
                {
                    continue;
                }

                CellKey key = kv.Key;
                Material sharedMat = list[0].sharedMaterial;
                combines.Clear();
                chunkSources.Clear();
                int verts = 0;

                for (int i = 0; i < list.Count; i++)
                {
                    MeshRenderer mr = list[i];
                    MeshFilter mf = mr.GetComponent<MeshFilter>();
                    Mesh mesh = mf != null ? mf.sharedMesh : null;
                    if (mesh == null)
                    {
                        continue;
                    }
                    int vc = mesh.vertexCount;
                    if (vc == 0 || vc > MaxBatchVertices)
                    {
                        continue;
                    }

                    if (verts + vc > MaxBatchVertices && combines.Count >= 2)
                    {
                        EmitCombinedChunk(batchRoot, combines, chunkSources, sharedMat, key, chunkIdx++);
                        combines.Clear();
                        chunkSources.Clear();
                        verts = 0;
                    }

                    combines.Add(new CombineInstance
                    {
                        mesh = mesh,
                        transform = batchRoot.transform.worldToLocalMatrix * mr.transform.localToWorldMatrix
                    });
                    chunkSources.Add(mr);
                    verts += vc;
                }

                if (combines.Count >= 2)
                {
                    EmitCombinedChunk(batchRoot, combines, chunkSources, sharedMat, key, chunkIdx++);
                }
            }
        }

        private static void EmitCombinedChunk(
            GameObject batchRoot,
            List<CombineInstance> combines,
            List<MeshRenderer> sources,
            Material material,
            CellKey key,
            int chunkIdx)
        {
            Mesh combinedMesh = new Mesh
            {
                name = $"CombinedChunk_{chunkIdx}",
                indexFormat = IndexFormat.UInt16
            };
            combinedMesh.CombineMeshes(combines.ToArray(), true, true, false);
            combinedMesh.UploadMeshData(true);

            GameObject go = new GameObject($"Chunk_{chunkIdx}");
            go.layer = key.Layer;
            go.transform.SetParent(batchRoot.transform, false);

            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = combinedMesh;

            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = material;
            mr.shadowCastingMode = key.ShadowMode;
            mr.receiveShadows = key.ReceiveShadows;
            mr.lightProbeUsage = LightProbeUsage.Off;
            mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            mr.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;

            for (int i = 0; i < sources.Count; i++)
            {
                sources[i].enabled = false;
            }
        }

        private static void StaticBatchNonReadableCells(Dictionary<CellKey, List<MeshRenderer>> cells, GameObject batchRoot)
        {
            List<GameObject> chunkGos = new List<GameObject>(128);
            foreach (List<MeshRenderer> list in cells.Values)
            {
                if (list.Count < 2)
                {
                    continue;
                }
                chunkGos.Clear();
                int verts = 0;
                for (int i = 0; i < list.Count; i++)
                {
                    MeshRenderer mr = list[i];
                    MeshFilter mf = mr.GetComponent<MeshFilter>();
                    int vc = mf != null && mf.sharedMesh != null ? mf.sharedMesh.vertexCount : 0;
                    if (vc == 0 || vc > MaxBatchVertices)
                    {
                        continue;
                    }
                    if (verts + vc > MaxBatchVertices && chunkGos.Count >= 2)
                    {
                        StaticBatchingUtility.Combine(chunkGos.ToArray(), batchRoot);
                        chunkGos.Clear();
                        verts = 0;
                    }
                    chunkGos.Add(mr.gameObject);
                    verts += vc;
                }
                if (chunkGos.Count >= 2)
                {
                    StaticBatchingUtility.Combine(chunkGos.ToArray(), batchRoot);
                }
            }
        }

        private static void DisableNoOpShadowCasting(Renderer r)
        {
            if (r.shadowCastingMode == ShadowCastingMode.Off)
            {
                return;
            }

            Material[] mats = r.sharedMaterials;
            if (mats == null || mats.Length == 0)
            {
                return;
            }

            for (int i = 0; i < mats.Length; i++)
            {
                Material m = mats[i];
                if (m == null || m.shader == null || ShaderHasShadowCasterPass(m))
                {
                    return;
                }
            }

            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static bool ShaderHasShadowCasterPass(Material material)
        {
            Shader shader = material.shader;
            if (_shaderHasShadowCaster.TryGetValue(shader, out bool has))
            {
                return has;
            }

            has = false;
            int passCount = material.passCount;
            for (int p = 0; p < passCount; p++)
            {
                if (shader.FindPassTagValue(p, LightModeTagId) == ShadowCasterTagId)
                {
                    has = true;
                    break;
                }
            }
            if (!has && material.FindPass("ShadowCaster") >= 0)
            {
                has = true;
            }
            _shaderHasShadowCaster[shader] = has;
            return has;
        }

        private static bool IsDynamicGlobalMapObject(Transform t)
        {
            if (t.GetComponent<Collider>() != null ||
                t.GetComponent<global::Assets.Core.Game.GlobalMap.GlobalMapPoint.ColliderButton>() != null)
            {
                return true;
            }
            for (Transform cur = t; cur != null; cur = cur.parent)
            {
                if (cur.GetComponent<Animator>() != null ||
                    cur.GetComponent<Animation>() != null ||
                    cur.GetComponent<Rigidbody>() != null ||
                    cur.GetComponent<ParticleSystem>() != null ||
                    cur.GetComponent<global::Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapPointContainer>() != null ||
                    cur.GetComponent<global::Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapLocationPointContainer>() != null)
                {
                    return true;
                }
                string n = cur.name;
                if (n.IndexOf("Player", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Cloud", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Fog", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Event", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Siege", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Horde", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsDynamicBattleObject(Transform t)
        {
            if (t.CompareTag("IgnoreMeshCombine"))
            {
                return true;
            }
            for (Transform cur = t; cur != null; cur = cur.parent)
            {
                if (cur.GetComponent<Animator>() != null ||
                    cur.GetComponent<Animation>() != null ||
                    cur.GetComponent<Rigidbody>() != null ||
                    cur.GetComponent<ParticleSystem>() != null ||
                    cur.GetComponent<CombinedMeshRenderer>() != null ||
                    cur.GetComponent<global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController>() != null ||
                    cur.GetComponent<global::Assets.Core.Game.Battle.Location.Generation.LocationResourceContainer>() != null ||
                    cur.GetComponent<global::Assets.Core.Game.Battle.Target.ITargetController>() != null ||
                    cur.GetComponent<global::Assets.Core.Game.Battle.Character.CharacterContainer>() != null)
                {
                    return true;
                }
                string n = cur.name;
                if (n.IndexOf("Builder", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Loot", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Door", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Transport", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Chopper", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    n.IndexOf("Pickup", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
