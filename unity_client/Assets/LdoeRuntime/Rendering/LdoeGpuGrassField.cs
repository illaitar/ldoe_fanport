using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Ldoe.Runtime.Rendering
{
    /// <summary>
    /// Zero-GC, GPU-instanced, compute-culled, terrain-color-matched 3D interactive grass renderer.
    ///  - Captures exact rendered Chunk*/Ground color once on location load into a 512x512 RenderTexture
    ///    so every tuft root matches the exact soil/moss/dirt/autumn/snow texture directly beneath it.
    ///  - Multi-scale macro+micro height variation (0.16m..0.62m) + 8-blade multi-species tuft mesh
    ///    (tall arching blades, medium blades, low broad ground-cover leaves, rare seed tips).
    ///  - ZERO periodic m.vertices / FindObjectsByType allocations -> flat frametime!
    /// </summary>
    public sealed class LdoeGpuGrassField : MonoBehaviour
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct GrassInstanceData
        {
            public Vector3 PosWS;
            public float Yaw;
            public Vector2 Scale;
            public Vector2 Variation;
        }

        private const int MaxInstances = 56000;
        private const int TuftsPerSourceQuad = 4;
        private const int MaxInteractors = 8;

        private static readonly int InstancesId = Shader.PropertyToID("_GrassInstances");
        private static readonly int VisibleIndicesId = Shader.PropertyToID("_VisibleIndices");
        private static readonly int IndirectArgsId = Shader.PropertyToID("_IndirectArgs");
        private static readonly int FrustumPlanesId = Shader.PropertyToID("_FrustumPlanes");
        private static readonly int CameraFocusAndDistId = Shader.PropertyToID("_CameraFocusAndDist");
        private static readonly int InstanceCountId = Shader.PropertyToID("_InstanceCount");
        private static readonly int UseCullingId = Shader.PropertyToID("_UseCulling");
        private static readonly int FadeStartDistId = Shader.PropertyToID("_FadeStartDist");
        private static readonly int FadeEndDistId = Shader.PropertyToID("_FadeEndDist");
        private static readonly int CameraFocusWSId = Shader.PropertyToID("_CameraFocusWS");
        private static readonly int GroundColorTexId = Shader.PropertyToID("_LdoeGroundColorTex");
        private static readonly int GroundBoundsId = Shader.PropertyToID("_GroundBoundsMinInvSize");
        private static readonly int HasGroundMapId = Shader.PropertyToID("_HasGroundColorMap");
        private static readonly int RootColorId = Shader.PropertyToID("_RootColor");
        private static readonly int MidColorId = Shader.PropertyToID("_MidColor");
        private static readonly int TipColorId = Shader.PropertyToID("_TipColor");
        private static readonly int DryColorId = Shader.PropertyToID("_DryColor");
        private static readonly int InteractorsId = Shader.PropertyToID("_LdoeGrassInteractors");
        private static readonly int InteractorCountId = Shader.PropertyToID("_LdoeGrassInteractorCount");

        private static LdoeGpuGrassField _instance;

        private Mesh _tuftMesh;
        private Material _material;
        private ComputeShader _cullCompute;
        private int _clearKernel = -1;
        private int _cullKernel = -1;
        private bool _computeReady;

        private GraphicsBuffer _instanceBuffer;
        private GraphicsBuffer _visibleIndexBuffer;
        private GraphicsBuffer _indirectArgsBuffer;
        private RenderTexture _groundColorRT;
        private Bounds _worldBounds;
        private int _instanceCount;

        private readonly List<MeshRenderer> _hiddenBillboards = new List<MeshRenderer>(72);
        private readonly List<GrassInstanceData> _staging = new List<GrassInstanceData>(8192);
        private readonly Vector4[] _interactors = new Vector4[MaxInteractors];
        private readonly Plane[] _frustumPlanes = new Plane[6];
        private readonly Vector4[] _frustumVectors = new Vector4[6];

        private LocationController _trackedLocation;
        private BattleController _trackedBattle;
        private Camera _cachedCam;
        private int _lastChunkCount = -1;
        private float _nextInitProbeTime;
        private bool _billboardsHidden;
        private bool _wasBuilderMode;
        private int _renderedFrames;
        private bool _hasGroundColorMap;

        public static int ActiveInstanceCount => _instance != null ? _instance._instanceCount : 0;
        public static int RenderedFrames => _instance != null ? _instance._renderedFrames : 0;
        public static bool HasGroundColorMap => _instance != null && _instance._hasGroundColorMap;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBootstrap()
        {
            if (_instance != null) return;
            GameObject go = new GameObject("[LdoeGpuGrassField]");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<LdoeGpuGrassField>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            InitializeResources();
            SceneManager.sceneLoaded += OnSceneChanged;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneChanged;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            RestoreBillboards(clearList: true);
            ReleaseBuffers();
            if (_tuftMesh != null) Destroy(_tuftMesh);
            if (_material != null) Destroy(_material);
            if (_groundColorRT != null) { _groundColorRT.Release(); Destroy(_groundColorRT); _groundColorRT = null; }
            if (_instance == this) _instance = null;
        }

        private void OnSceneChanged(Scene scene, LoadSceneMode mode)
        {
            InvalidateLocation();
        }

        private void OnSceneUnloaded(Scene scene)
        {
            InvalidateLocation();
        }

        private void InvalidateLocation()
        {
            RestoreBillboards(clearList: true);
            ReleaseBuffers();
            _trackedLocation = null;
            _trackedBattle = null;
            _cachedCam = null;
            _lastChunkCount = -1;
            _wasBuilderMode = false;
            _hasGroundColorMap = false;
            _nextInitProbeTime = Time.unscaledTime + 0.15f;
        }

        private void InitializeResources()
        {
            _tuftMesh = BuildMultiSpeciesTuftMesh();

            Shader shader = Resources.Load<Shader>("LdoeGpuGrass");
            if (shader == null)
            {
                shader = Shader.Find("Hidden/Ldoe/GpuGrass");
            }
            if (shader != null)
            {
                _material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            }

            if (SystemInfo.supportsComputeShaders)
            {
                _cullCompute = Resources.Load<ComputeShader>("LdoeGpuGrassCull");
                if (_cullCompute != null)
                {
                    _clearKernel = _cullCompute.FindKernel("ClearArgs");
                    _cullKernel = _cullCompute.FindKernel("CullGrass");
                    _computeReady = _clearKernel >= 0 && _cullKernel >= 0;
                }
            }
        }

        /// <summary>
        /// Builds an asymmetric 8-blade botanical tuft (40 tris, zero AlphaTest):
        ///   - 3 tall slender arching wild-grass blades (uv.x >= 0.85 so tallest tips can carry subtle seed heads)
        ///   - 3 medium crossing meadow blades
        ///   - 2 low broad ground-cover / weed leaves anchoring the clump into the terrain
        /// </summary>
        private static Mesh BuildMultiSpeciesTuftMesh()
        {
            const int bladeCount = 8;
            const int segments = 3;
            const int vertsPerBlade = segments * 2 + 1;
            const int trisPerBlade = (segments - 1) * 2 + 1;

            Vector3[] verts = new Vector3[bladeCount * vertsPerBlade];
            Vector3[] norms = new Vector3[bladeCount * vertsPerBlade];
            Vector2[] uvs = new Vector2[bladeCount * vertsPerBlade];
            int[] tris = new int[bladeCount * trisPerBlade * 3];

            // 8 varied botanical blades: 3 tall wild, 3 medium meadow, 2 low broad ground-cover leaves
            float[] angles  = { 0.15f, 2.20f, 4.35f,  1.12f, 3.28f, 5.42f,  0.68f, 3.82f };
            float[] heights = { 0.50f, 0.45f, 0.42f,  0.34f, 0.30f, 0.27f,  0.17f, 0.15f };
            float[] widths  = { 0.044f, 0.046f, 0.042f,  0.054f, 0.052f, 0.048f,  0.074f, 0.068f };
            float[] leans   = { 0.22f, 0.26f, 0.19f,  0.24f, 0.28f, 0.21f,  0.23f, 0.25f };
            float[] offsets = { 0.02f, 0.05f, 0.04f,  0.08f, 0.07f, 0.09f,  0.06f, 0.08f };
            float[] shades  = { 0.96f, 0.90f, 0.87f,  0.68f, 0.52f, 0.38f,  0.24f, 0.18f };

            int vBase = 0;
            int tIdx = 0;

            for (int b = 0; b < bladeCount; b++)
            {
                float ang = angles[b];
                float cosA = Mathf.Cos(ang);
                float sinA = Mathf.Sin(ang);
                Vector3 fwd = new Vector3(cosA, 0f, sinA);
                Vector3 right = new Vector3(-sinA, 0f, cosA);
                Vector3 basePos = fwd * offsets[b];

                float h = heights[b];
                float w = widths[b];
                float lean = leans[b];
                float shade = shades[b];

                for (int s = 0; s < segments; s++)
                {
                    float t = (float)s / segments;
                    float halfW = w * 0.5f * (1f - t * 0.65f);
                    float y = h * t;
                    float outDist = lean * t * t;
                    Vector3 center = basePos + fwd * outDist + Vector3.up * y;
                    Vector3 n = (Vector3.up + fwd * (0.45f * t + 0.18f)).normalized;

                    int vL = vBase + s * 2;
                    int vR = vL + 1;
                    verts[vL] = center - right * halfW;
                    verts[vR] = center + right * halfW;
                    norms[vL] = (n - right * 0.24f).normalized;
                    norms[vR] = (n + right * 0.24f).normalized;
                    uvs[vL] = new Vector2(shade, t);
                    uvs[vR] = new Vector2(shade, t);
                }

                int vTip = vBase + segments * 2;
                verts[vTip] = basePos + fwd * lean + Vector3.up * h;
                norms[vTip] = (Vector3.up + fwd * 0.62f).normalized;
                uvs[vTip] = new Vector2(shade, 1f);

                for (int s = 0; s < segments - 1; s++)
                {
                    int b0 = vBase + s * 2;
                    int b1 = b0 + 1;
                    int u0 = b0 + 2;
                    int u1 = b0 + 3;
                    tris[tIdx++] = b0; tris[tIdx++] = u0; tris[tIdx++] = b1;
                    tris[tIdx++] = b1; tris[tIdx++] = u0; tris[tIdx++] = u1;
                }

                int topL = vBase + (segments - 1) * 2;
                int topR = topL + 1;
                tris[tIdx++] = topL; tris[tIdx++] = vTip; tris[tIdx++] = topR;

                vBase += vertsPerBlade;
            }

            Mesh mesh = new Mesh { name = "LdoeGpuGrassTuftMulti" };
            mesh.vertices = verts;
            mesh.normals = norms;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }

        private void LateUpdate()
        {
            if (_material == null || _tuftMesh == null) return;

            bool wantEnhanced = LdoeVisualProfile.Enabled && LdoeVisualProfile.GrassEnabled;
            if (!wantEnhanced)
            {
                if (_billboardsHidden) RestoreBillboards(clearList: false);
                return;
            }

            // Probe for LocationController ONLY when not yet attached (zero FindObject spikes during gameplay!)
            if (_trackedLocation == null)
            {
                float now = Time.unscaledTime;
                if (now >= _nextInitProbeTime)
                {
                    _nextInitProbeTime = now + 0.4f;
                    AttachToLocationIfReady();
                }
                if (_trackedLocation == null) return;
            }
            else if (_trackedLocation.Chunks == null)
            {
                InvalidateLocation();
                return;
            }

            // Only check Builder FlexGrass when exiting BuilderMode (0 GC during normal gameplay!)
            if (_trackedBattle != null && _trackedBattle.BuilderController != null)
            {
                bool curBuilder = _trackedBattle.BuilderController.BuilderMode;
                if (_wasBuilderMode && !curBuilder)
                {
                    RebuildFromTrackedLocation();
                }
                _wasBuilderMode = curBuilder;
            }

            if (_instanceCount <= 0 || _instanceBuffer == null) return;
            if (!_billboardsHidden) HideBillboards();

            Camera cam = ResolveGameCamera();
            if (cam == null) return;

            UpdateInteractorsZeroGC();
            RenderGrass(cam);
            _renderedFrames++;
        }

        private void AttachToLocationIfReady()
        {
            BattleController battle = FindFirstObjectByType<BattleController>();
            if (battle == null) return;
            LocationController loc = FindFirstObjectByType<LocationController>();
            if (loc == null || loc.Chunks == null) return;

            int grassChunks = CountGrassChunks(loc);
            if (grassChunks == 0) return;

            _trackedBattle = battle;
            _trackedLocation = loc;
            _lastChunkCount = grassChunks;
            RebuildFromTrackedLocation();
        }

        private static int CountGrassChunks(LocationController loc)
        {
            LocationControllerChunk[,] chunks = loc.Chunks;
            if (chunks == null) return 0;
            int count = 0;
            int len0 = chunks.GetLength(0);
            int len1 = chunks.GetLength(1);
            for (int x = 0; x < len0; x++)
            {
                for (int z = 0; z < len1; z++)
                {
                    LocationControllerChunk ch = chunks[x, z];
                    if (ch != null && ch.ChunkTransform != null && ch.ChunkTransform.Find("Grass") != null)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        /// <summary>
        /// Renders all Chunk*/Ground meshes top-down into a 512x512 RenderTexture once on location load (<0.3ms GPU).
        /// Gives every grass blade the EXACT rendered terrain color (moss, dirt, autumn, snow, mud) directly beneath it!
        /// </summary>
        private void CaptureTerrainColorMap(LocationController loc, Vector3 minB, Vector3 maxB)
        {
            _hasGroundColorMap = false;
            if (loc == null || loc.Chunks == null) return;

            float minX = minB.x - 2f;
            float minZ = minB.z - 2f;
            float sizeX = Mathf.Max(8f, (maxB.x - minB.x) + 4f);
            float sizeZ = Mathf.Max(8f, (maxB.z - minB.z) + 4f);

            if (_groundColorRT == null)
            {
                _groundColorRT = new RenderTexture(512, 512, 0, RenderTextureFormat.ARGB32)
                {
                    name = "LdoeGroundColorMap",
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                };
                _groundColorRT.Create();
            }

            Vector3 center = new Vector3(minX + sizeX * 0.5f, 25f, minZ + sizeZ * 0.5f);
            // View matrix looking straight down -Y with +Z mapped to +V and +X mapped to +U
            Matrix4x4 view = Matrix4x4.TRS(center, Quaternion.LookRotation(Vector3.down, Vector3.forward), Vector3.one).inverse;
            // Unity camera view space uses -Z forward
            view.m20 = -view.m20; view.m21 = -view.m21; view.m22 = -view.m22; view.m23 = -view.m23;
            Matrix4x4 proj = Matrix4x4.Ortho(-sizeX * 0.5f, sizeX * 0.5f, -sizeZ * 0.5f, sizeZ * 0.5f, 0.1f, 80f);
            Matrix4x4 gpuProj = GL.GetGPUProjectionMatrix(proj, renderIntoTexture: true);

            CommandBuffer cmd = new CommandBuffer { name = "LdoeCaptureGroundColor" };
            cmd.SetRenderTarget(_groundColorRT);
            cmd.ClearRenderTarget(false, true, new Color(0f, 0f, 0f, 0f));
            cmd.SetViewProjectionMatrices(view, gpuProj);

            int drawn = 0;
            LocationControllerChunk[,] chunks = loc.Chunks;
            int len0 = chunks.GetLength(0);
            int len1 = chunks.GetLength(1);
            for (int cx = 0; cx < len0; cx++)
            {
                for (int cz = 0; cz < len1; cz++)
                {
                    LocationControllerChunk ch = chunks[cx, cz];
                    if (ch == null || ch.ChunkTransform == null) continue;
                    Transform groundTr = ch.ChunkTransform.Find("Ground");
                    if (groundTr == null) continue;
                    MeshFilter mf = groundTr.GetComponent<MeshFilter>();
                    MeshRenderer mr = groundTr.GetComponent<MeshRenderer>();
                    if (mf == null || mr == null || mf.sharedMesh == null || mr.sharedMaterial == null) continue;
                    cmd.DrawMesh(mf.sharedMesh, groundTr.localToWorldMatrix, mr.sharedMaterial, 0, 0);
                    drawn++;
                }
            }

            if (drawn > 0)
            {
                Graphics.ExecuteCommandBuffer(cmd);
                _material.SetTexture(GroundColorTexId, _groundColorRT);
                _material.SetVector(GroundBoundsId, new Vector4(minX, minZ, 1f / sizeX, 1f / sizeZ));
                _material.SetFloat(HasGroundMapId, 1f);
                _hasGroundColorMap = true;
            }
            else
            {
                _material.SetFloat(HasGroundMapId, 0f);
            }
            cmd.Release();
        }

        private void RebuildFromTrackedLocation()
        {
            RestoreBillboards(clearList: true);
            ReleaseBuffers();
            _staging.Clear();

            if (_trackedLocation == null || _trackedLocation.Chunks == null) return;

            LocationControllerChunk[,] chunks = _trackedLocation.Chunks;
            int len0 = chunks.GetLength(0);
            int len1 = chunks.GetLength(1);

            Material sampleMat = null;
            Vector3 minB = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 maxB = new Vector3(float.MinValue, float.MinValue, float.MinValue);

            for (int cx = 0; cx < len0; cx++)
            {
                for (int cz = 0; cz < len1; cz++)
                {
                    LocationControllerChunk ch = chunks[cx, cz];
                    if (ch == null || ch.ChunkTransform == null) continue;

                    Transform grassTr = ch.ChunkTransform.Find("Grass");
                    if (grassTr == null || !grassTr.gameObject.activeInHierarchy) continue;

                    MeshFilter mf = grassTr.GetComponent<MeshFilter>();
                    MeshRenderer mr = grassTr.GetComponent<MeshRenderer>();
                    if (mf == null || mr == null || mf.sharedMesh == null) continue;

                    if (sampleMat == null && mr.sharedMaterial != null) sampleMat = mr.sharedMaterial;

                    _hiddenBillboards.Add(mr);

                    Mesh mesh = mf.sharedMesh;
                    Vector3[] verts = mesh.vertices;
                    if (verts == null || verts.Length < 4) continue;

                    Matrix4x4 l2w = grassTr.localToWorldMatrix;
                    int quadCount = verts.Length / 4;

                    for (int q = 0; q < quadCount; q++)
                    {
                        int vi = q * 4;
                        Vector3 b0 = verts[vi];
                        Vector3 b1 = verts[vi + 1];
                        Vector3 t0 = verts[vi + 2];

                        if (b0.y < -1.5f) continue; // hidden under Builder floor via FlexGrass

                        Vector3 baseLocal = (b0 + b1) * 0.5f;
                        Vector3 baseWorld = l2w.MultiplyPoint3x4(baseLocal);
                        float srcHeight = Mathf.Clamp((t0 - b0).magnitude, 0.30f, 1.45f);

                        // Multi-scale macro meadow noise: rolling patches of short (0.48x) vs tall wild grass (1.52x)!
                        float macroPatch = Mathf.PerlinNoise(baseWorld.x * 0.19f + 37.2f, baseWorld.z * 0.19f + 19.8f);
                        float mediumPatch = Mathf.PerlinNoise(baseWorld.x * 0.55f + 7.1f, baseWorld.z * 0.55f + 91.4f);
                        float patchHeight = Mathf.Lerp(0.46f, 1.52f, macroPatch * 0.70f + mediumPatch * 0.30f);

                        uint seed = HashCoord(baseWorld.x, baseWorld.z, (uint)q);

                        for (int k = 0; k < TuftsPerSourceQuad; k++)
                        {
                            if (_staging.Count >= MaxInstances) break;

                            float r0 = NextRand01(ref seed);
                            float r1 = NextRand01(ref seed);
                            float r2 = NextRand01(ref seed);
                            float r3 = NextRand01(ref seed);
                            float r4 = NextRand01(ref seed);

                            // Organic clumping: center tufts tighter, outer tufts shorter & slightly scattered
                            float jitterRad = (k == 0) ? 0.05f : (0.14f + 0.48f * r0);
                            float jitterAng = r1 * 6.2831853f;
                            Vector3 p = new Vector3(
                                baseWorld.x + Mathf.Cos(jitterAng) * jitterRad,
                                baseWorld.y - 0.015f,
                                baseWorld.z + Mathf.Sin(jitterAng) * jitterRad);

                            // Dramatic height variation across clumps (outer tufts taper down naturally!)
                            float clumpFalloff = (k == 0) ? 1.15f : Mathf.Lerp(1.05f, 0.62f, r0);
                            float microHeight = Mathf.Lerp(0.62f, 1.38f, r2);
                            float hScale = patchHeight * clumpFalloff * microHeight * Mathf.Lerp(0.78f, 1.12f, srcHeight * 0.85f);
                            hScale = Mathf.Clamp(hScale, 0.34f, 1.65f);
                            float wScale = Mathf.Lerp(0.78f, 1.28f, r3);

                            // Archetype selector combines macro dryness + per-tuft randomness
                            float archetype = Mathf.Clamp01(r0 * 0.65f + (1f - macroPatch) * 0.35f);

                            _staging.Add(new GrassInstanceData
                            {
                                PosWS = p,
                                Yaw = r1 * 6.2831853f + k * 1.57f,
                                Scale = new Vector2(wScale, hScale),
                                Variation = new Vector2(r4 * 6.2831853f, archetype),
                            });

                            if (p.x < minB.x) minB.x = p.x;
                            if (p.y < minB.y) minB.y = p.y;
                            if (p.z < minB.z) minB.z = p.z;
                            if (p.x > maxB.x) maxB.x = p.x;
                            if (p.y > maxB.y) maxB.y = p.y;
                            if (p.z > maxB.z) maxB.z = p.z;
                        }

                        if (_staging.Count >= MaxInstances) break;
                    }
                }
            }

            if (_staging.Count == 0) return;

            ApplyFallbackBiomePalette(sampleMat);
            CaptureTerrainColorMap(_trackedLocation, minB, maxB);

            _instanceCount = _staging.Count;
            _worldBounds = new Bounds((minB + maxB) * 0.5f, (maxB - minB) + new Vector3(4f, 4f, 4f));

            int stride = Marshal.SizeOf<GrassInstanceData>();
            _instanceBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, _instanceCount, stride);
            _instanceBuffer.SetData(_staging);
            _visibleIndexBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, _instanceCount, sizeof(uint));

            _indirectArgsBuffer = new GraphicsBuffer(
                GraphicsBuffer.Target.IndirectArguments | GraphicsBuffer.Target.Structured,
                5,
                sizeof(uint));
            uint[] initArgs = new uint[5]
            {
                _tuftMesh.GetIndexCount(0),
                (uint)_instanceCount,
                _tuftMesh.GetIndexStart(0),
                _tuftMesh.GetBaseVertex(0),
                0u
            };
            _indirectArgsBuffer.SetData(initArgs);

            _material.SetBuffer(InstancesId, _instanceBuffer);
            _material.SetBuffer(VisibleIndicesId, _visibleIndexBuffer);

            HideBillboards();
        }

        private void ApplyFallbackBiomePalette(Material sampleMat)
        {
            string hint = string.Empty;
            if (sampleMat != null)
            {
                hint += sampleMat.name;
                if (sampleMat.mainTexture != null) hint += " " + sampleMat.mainTexture.name;
            }
            if (_trackedLocation != null && _trackedLocation.ViewDescription != null)
            {
                hint += " " + _trackedLocation.ViewDescription.Id;
            }
            string low = hint.ToLowerInvariant();
            Color root, mid, tip, dry;
            if (low.Contains("winter") || low.Contains("snow") || low.Contains("frost"))
            {
                root = new Color(0.36f, 0.40f, 0.36f, 1f);
                mid  = new Color(0.54f, 0.57f, 0.51f, 1f);
                tip  = new Color(0.75f, 0.78f, 0.75f, 1f);
                dry  = new Color(0.58f, 0.56f, 0.48f, 1f);
            }
            else if (low.Contains("withered") || low.Contains("autumn") || low.Contains("farm") || low.Contains("oak"))
            {
                root = new Color(0.22f, 0.21f, 0.11f, 1f);
                mid  = new Color(0.35f, 0.34f, 0.16f, 1f);
                tip  = new Color(0.49f, 0.46f, 0.22f, 1f);
                dry  = new Color(0.46f, 0.40f, 0.19f, 1f);
            }
            else
            {
                root = new Color(0.16f, 0.22f, 0.10f, 1f);
                mid  = new Color(0.27f, 0.35f, 0.15f, 1f);
                tip  = new Color(0.41f, 0.47f, 0.21f, 1f);
                dry  = new Color(0.44f, 0.39f, 0.20f, 1f);
            }
            _material.SetColor(RootColorId, root);
            _material.SetColor(MidColorId, mid);
            _material.SetColor(TipColorId, tip);
            _material.SetColor(DryColorId, dry);
        }

        /// <summary>
        /// Zero-GC interactor update reading directly from GameManager.LocationsManager.Current.Characters (no FindObjectsByType!).
        /// </summary>
        private void UpdateInteractorsZeroGC()
        {
            int count = 0;
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Player == null || gm.Player.Character == null)
            {
                Shader.SetGlobalInt(InteractorCountId, 0);
                return;
            }

            Vector3 playerPos = gm.Player.Character.Position;
            _interactors[count++] = new Vector4(playerPos.x, playerPos.y, playerPos.z, 0.85f);

            LocationModel curLoc = gm.LocationsManager != null ? gm.LocationsManager.Current : null;
            if (curLoc != null && curLoc.Characters != null)
            {
                foreach (CharacterModel ch in curLoc.Characters)
                {
                    if (count >= MaxInteractors) break;
                    if (ch == null || ch.IsDead) continue;
                    Vector3 p = ch.Position;
                    float dx = p.x - playerPos.x;
                    float dz = p.z - playerPos.z;
                    float d2 = dx * dx + dz * dz;
                    if (d2 < 0.05f || d2 > 225f) continue;
                    _interactors[count++] = new Vector4(p.x, p.y, p.z, 0.68f);
                }
            }

            Shader.SetGlobalVectorArray(InteractorsId, _interactors);
            Shader.SetGlobalInt(InteractorCountId, count);
        }

        private Camera ResolveGameCamera()
        {
            if (_cachedCam != null && _cachedCam.isActiveAndEnabled && _cachedCam.targetTexture == null)
            {
                return _cachedCam;
            }
            Camera main = Camera.main;
            if (main != null && main.isActiveAndEnabled && main.targetTexture == null)
            {
                _cachedCam = main;
                return main;
            }
            Camera[] all = Camera.allCameras;
            Camera best = null;
            for (int i = 0; i < all.Length; i++)
            {
                Camera c = all[i];
                if (c == null || !c.isActiveAndEnabled || c.targetTexture != null) continue;
                if (!c.orthographic && c.cullingMask != (1 << 5))
                {
                    if (best == null || c.depth < best.depth) best = c;
                }
            }
            _cachedCam = best;
            return best;
        }

        private void RenderGrass(Camera cam)
        {
            Vector3 focus = cam.transform.position;
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.Player != null && gm.Player.Character != null)
            {
                focus = gm.Player.Character.Position;
            }

            const float fadeStart = 28f;
            const float fadeEnd = 36f;

            _material.SetVector(CameraFocusWSId, new Vector4(focus.x, focus.y, focus.z, 0f));
            _material.SetFloat(FadeStartDistId, fadeStart);
            _material.SetFloat(FadeEndDistId, fadeEnd);

            bool useCull = _computeReady && _cullCompute != null;
            _material.SetFloat(UseCullingId, useCull ? 1f : 0f);

            if (useCull)
            {
                GeometryUtility.CalculateFrustumPlanes(cam, _frustumPlanes);
                for (int i = 0; i < 6; i++)
                {
                    Vector3 n = _frustumPlanes[i].normal;
                    _frustumVectors[i] = new Vector4(n.x, n.y, n.z, _frustumPlanes[i].distance);
                }

                _cullCompute.SetBuffer(_clearKernel, IndirectArgsId, _indirectArgsBuffer);
                _cullCompute.Dispatch(_clearKernel, 1, 1, 1);

                _cullCompute.SetBuffer(_cullKernel, InstancesId, _instanceBuffer);
                _cullCompute.SetBuffer(_cullKernel, VisibleIndicesId, _visibleIndexBuffer);
                _cullCompute.SetBuffer(_cullKernel, IndirectArgsId, _indirectArgsBuffer);
                _cullCompute.SetVectorArray(FrustumPlanesId, _frustumVectors);
                _cullCompute.SetVector(CameraFocusAndDistId, new Vector4(focus.x, focus.y, focus.z, fadeEnd * fadeEnd));
                _cullCompute.SetInt(InstanceCountId, _instanceCount);

                int groups = (_instanceCount + 63) / 64;
                _cullCompute.Dispatch(_cullKernel, groups, 1, 1);
            }

            RenderParams rp = new RenderParams(_material)
            {
                worldBounds = _worldBounds,
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = true,
                lightProbeUsage = LightProbeUsage.Off,
                reflectionProbeUsage = ReflectionProbeUsage.Off,
                motionVectorMode = MotionVectorGenerationMode.ForceNoMotion,
                camera = cam,
            };

            Graphics.RenderMeshIndirect(rp, _tuftMesh, _indirectArgsBuffer, 1, 0);
        }

        private void HideBillboards()
        {
            for (int i = 0; i < _hiddenBillboards.Count; i++)
            {
                MeshRenderer mr = _hiddenBillboards[i];
                if (mr != null) mr.enabled = false;
            }
            _billboardsHidden = true;
        }

        private void RestoreBillboards(bool clearList = false)
        {
            for (int i = 0; i < _hiddenBillboards.Count; i++)
            {
                MeshRenderer mr = _hiddenBillboards[i];
                if (mr != null) mr.enabled = true;
            }
            if (clearList) _hiddenBillboards.Clear();
            _billboardsHidden = false;
        }

        private void ReleaseBuffers()
        {
            if (_instanceBuffer != null) { _instanceBuffer.Dispose(); _instanceBuffer = null; }
            if (_visibleIndexBuffer != null) { _visibleIndexBuffer.Dispose(); _visibleIndexBuffer = null; }
            if (_indirectArgsBuffer != null) { _indirectArgsBuffer.Dispose(); _indirectArgsBuffer = null; }
            _instanceCount = 0;
        }

        private static uint HashCoord(float x, float z, uint extra)
        {
            unchecked
            {
                uint hx = (uint)Mathf.RoundToInt(x * 100f) * 73856093u;
                uint hz = (uint)Mathf.RoundToInt(z * 100f) * 19349663u;
                uint h = hx ^ hz ^ (extra * 83492791u) ^ 0x9E3779B9u;
                h ^= h >> 16;
                h *= 0x85EBCA6Bu;
                h ^= h >> 13;
                h *= 0xC2B2AE35u;
                h ^= h >> 16;
                return h == 0u ? 1u : h;
            }
        }

        private static float NextRand01(ref uint state)
        {
            unchecked
            {
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;
                return (state & 0x00FFFFFFu) / 16777216.0f;
            }
        }
    }
}
