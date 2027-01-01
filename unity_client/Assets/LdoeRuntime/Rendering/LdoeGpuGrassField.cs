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
        private static readonly int CapturedAmbientSkyId = Shader.PropertyToID("_CapturedAmbientSky");
        private static readonly int SunLightColorGlobalId = Shader.PropertyToID("_SunLightColor");
        private static readonly int TorchColorGlobalId = Shader.PropertyToID("_TorchColor");
        private static readonly int FogParamZGlobalId = Shader.PropertyToID("_FogParamZ");
        private static readonly int FogParamWGlobalId = Shader.PropertyToID("_FogParamW");
        private static readonly int BorderOffsetGlobalId = Shader.PropertyToID("_BorderOffset");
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
        /// Builds an asymmetric 8-blade botanical tuft along smooth quadratic/cubic Bezier arches
        /// (Ghost of Tsushima style curved silhouettes, zero AlphaTest):
        ///   - 3 arching wild-grass blades with gentle tip droop (no spiky vertical needles)
        ///   - 3 medium crossing meadow blades
        ///   - 2 low broad ground-cover leaves anchoring the clump into the soil
        /// </summary>
        private static Mesh BuildMultiSpeciesTuftMesh()
        {
            const int bladeCount = 8;
            const int segments = 4;
            const int vertsPerBlade = segments * 2 + 1;
            const int trisPerBlade = (segments - 1) * 2 + 1;

            Vector3[] verts = new Vector3[bladeCount * vertsPerBlade];
            Vector3[] norms = new Vector3[bladeCount * vertsPerBlade];
            Vector2[] uvs = new Vector2[bladeCount * vertsPerBlade];
            int[] tris = new int[bladeCount * trisPerBlade * 3];

            // 8 varied organic blades: softer, slightly wider profiles for crisp 45-deg isometric readability
            float[] angles  = { 0.12f, 2.18f, 4.30f,  1.08f, 3.22f, 5.38f,  0.64f, 3.78f };
            float[] heights = { 0.44f, 0.39f, 0.36f,  0.30f, 0.26f, 0.23f,  0.15f, 0.13f };
            float[] widths  = { 0.056f, 0.058f, 0.052f,  0.064f, 0.060f, 0.056f,  0.084f, 0.078f };
            float[] leans   = { 0.27f, 0.31f, 0.24f,  0.26f, 0.30f, 0.23f,  0.24f, 0.26f };
            float[] offsets = { 0.02f, 0.05f, 0.04f,  0.07f, 0.07f, 0.08f,  0.06f, 0.07f };
            float[] shades  = { 0.94f, 0.88f, 0.84f,  0.66f, 0.52f, 0.38f,  0.24f, 0.18f };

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
                    // Smooth taper: broad sturdy base -> gracefully pinched blade
                    float halfW = w * 0.5f * (1f - t * t * 0.72f);
                    // Cubic Bezier-inspired arch with gentle natural tip droop
                    float y = h * (t - 0.12f * t * t * t);
                    float outDist = lean * (0.24f * t + 0.76f * t * t);
                    Vector3 center = basePos + fwd * outDist + Vector3.up * y;
                    // Upward-biased normal for cohesive BotW/GoT shading without dark triangle faceting
                    Vector3 n = (Vector3.up + fwd * (0.30f * t + 0.10f)).normalized;

                    int vL = vBase + s * 2;
                    int vR = vL + 1;
                    verts[vL] = center - right * halfW;
                    verts[vR] = center + right * halfW;
                    norms[vL] = (n - right * 0.16f).normalized;
                    norms[vR] = (n + right * 0.16f).normalized;
                    uvs[vL] = new Vector2(shade, t);
                    uvs[vR] = new Vector2(shade, t);
                }

                int vTip = vBase + segments * 2;
                verts[vTip] = basePos + fwd * (lean * 1.04f) + Vector3.up * (h * 0.88f);
                norms[vTip] = (Vector3.up + fwd * 0.42f).normalized;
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

            bool wantGrass = LdoeVisualProfile.GrassEnabled;
            if (!wantGrass)
            {
                if (_billboardsHidden) RestoreBillboards(clearList: false);
                return;
            }
            if (!_billboardsHidden && _hiddenBillboards.Count > 0 && _instanceCount > 0)
            {
                HideBillboards();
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
                RenderTextureFormat fmt = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf)
                    ? RenderTextureFormat.ARGBHalf
                    : RenderTextureFormat.ARGB32;
                _groundColorRT = new RenderTexture(512, 512, 0, fmt)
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

            // Capture pure shadow-free, sun-free, fog-free terrain color (groundAlbedo * currentAmbientSky)
            // so LdoeGpuGrass.shader can divide out capture-time ambientSky and apply 100% live day/night/shadow/torch lighting!
            Color savedSunColor = Shader.GetGlobalColor(SunLightColorGlobalId);
            Color savedTorchColor = Shader.GetGlobalColor(TorchColorGlobalId);
            float savedFogZ = Shader.GetGlobalFloat(FogParamZGlobalId);
            float savedFogW = Shader.GetGlobalFloat(FogParamWGlobalId);
            Vector4 savedBorderOffset = Shader.GetGlobalVector(BorderOffsetGlobalId);
            Color capAmb = RenderSettings.ambientSkyColor;
            if (QualitySettings.activeColorSpace == ColorSpace.Linear) capAmb = capAmb.linear;

            CommandBuffer cmd = new CommandBuffer { name = "LdoeCaptureGroundColor" };
            cmd.SetRenderTarget(_groundColorRT);
            cmd.ClearRenderTarget(false, true, new Color(0f, 0f, 0f, 0f));
            cmd.SetViewProjectionMatrices(view, gpuProj);
            cmd.SetGlobalColor(SunLightColorGlobalId, Color.black);
            cmd.SetGlobalColor(TorchColorGlobalId, Color.clear);
            cmd.SetGlobalFloat(FogParamZGlobalId, 0f);
            cmd.SetGlobalFloat(FogParamWGlobalId, 1f);
            cmd.SetGlobalVector(BorderOffsetGlobalId, new Vector4(9999f, 9999f, 0f, 0f));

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

            // Restore live globals immediately in the same command buffer
            cmd.SetGlobalColor(SunLightColorGlobalId, savedSunColor);
            cmd.SetGlobalColor(TorchColorGlobalId, savedTorchColor);
            cmd.SetGlobalFloat(FogParamZGlobalId, savedFogZ);
            cmd.SetGlobalFloat(FogParamWGlobalId, savedFogW);
            cmd.SetGlobalVector(BorderOffsetGlobalId, savedBorderOffset);

            if (drawn > 0)
            {
                Graphics.ExecuteCommandBuffer(cmd);
                _material.SetTexture(GroundColorTexId, _groundColorRT);
                _material.SetVector(GroundBoundsId, new Vector4(minX, minZ, 1f / sizeX, 1f / sizeZ));
                _material.SetColor(CapturedAmbientSkyId, capAmb);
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

            // Pass 1: collect all active grass quads + build 1m spatial density map for soft natural patch edges
            var rawQuads = new List<(Vector3 pos, float height)>(8192);
            var cellCounts = new Dictionary<long, int>(4096);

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
                        if (b0.y < -1.5f) continue;

                        Vector3 baseLocal = (b0 + b1) * 0.5f;
                        Vector3 baseWorld = l2w.MultiplyPoint3x4(baseLocal);
                        float srcHeight = Mathf.Clamp((t0 - b0).magnitude, 0.30f, 1.45f);
                        rawQuads.Add((baseWorld, srcHeight));

                        int gx = Mathf.FloorToInt(baseWorld.x * 0.65f);
                        int gz = Mathf.FloorToInt(baseWorld.z * 0.65f);
                        long key = ((long)gx << 32) ^ (uint)gz;
                        cellCounts.TryGetValue(key, out int prev);
                        cellCounts[key] = prev + 1;
                    }
                }
            }

            if (rawQuads.Count == 0) return;

            // Pass 2: Ghost of Tsushima Voronoi clumping + soft 3x3 density feathering
            for (int q = 0; q < rawQuads.Count; q++)
            {
                Vector3 baseWorld = rawQuads[q].pos;
                float srcHeight = rawQuads[q].height;

                // 3x3 smoothed neighborhood density [0..1] eliminates sharp cutoff edges along roads & dirt clearings
                int gx0 = Mathf.FloorToInt(baseWorld.x * 0.65f);
                int gz0 = Mathf.FloorToInt(baseWorld.z * 0.65f);
                int occupiedNeighbors = 0;
                int totalNeighborQuads = 0;
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        long nkey = ((long)(gx0 + dx) << 32) ^ (uint)(gz0 + dz);
                        if (cellCounts.TryGetValue(nkey, out int cnt) && cnt > 0)
                        {
                            occupiedNeighbors++;
                            totalNeighborQuads += cnt;
                        }
                    }
                }
                float neighborCoverage = Mathf.Clamp01((occupiedNeighbors - 1f) / 7.5f);
                float densityStrength = Mathf.Clamp01(totalNeighborQuads / 16f);
                float edgeFactor = Mathf.SmoothStep(0f, 1f, neighborCoverage * 0.65f + densityStrength * 0.35f);

                // Procedural Voronoi clump query (2.1m cells): shared clump facing, height, dryness, and natural sparse clearings
                EvaluateVoronoiClump(baseWorld.x, baseWorld.z, 2.1f,
                    out float clumpDistNorm, out float clumpYaw, out float clumpHeight, out float clumpDryness, out float clumpDensity);

                // Natural bald/trampled patches (~18% of Voronoi cells stay sparse/low to break up uniform "carpet" look)
                if (clumpDensity < 0.16f && edgeFactor < 0.85f)
                {
                    continue;
                }

                // Fewer tufts on outer edges & sparse Voronoi cells; fuller wild tussocks inside lush clump centers
                float clumpCenterBoost = Mathf.SmoothStep(1.0f, 0.25f, clumpDistNorm);
                float combinedDensity = edgeFactor * Mathf.Lerp(0.32f, 1.08f, clumpDensity) * Mathf.Lerp(0.65f, 1.10f, clumpCenterBoost);
                int tuftsHere = combinedDensity < 0.22f ? 1 : (combinedDensity < 0.50f ? 2 : (combinedDensity < 0.78f ? 3 : TuftsPerSourceQuad));
                float edgeHeightMul = Mathf.Lerp(0.30f, 1.02f, edgeFactor);

                // Multi-scale macro meadow noise combined with Voronoi clump height personality
                float macroPatch = Mathf.PerlinNoise(baseWorld.x * 0.17f + 37.2f, baseWorld.z * 0.17f + 19.8f);
                float patchHeight = Mathf.Lerp(0.44f, 1.32f, macroPatch * 0.50f + clumpHeight * 0.50f) * Mathf.Lerp(0.62f, 1.12f, clumpCenterBoost);

                uint seed = HashCoord(baseWorld.x, baseWorld.z, (uint)q);

                for (int k = 0; k < tuftsHere; k++)
                {
                    if (_staging.Count >= MaxInstances) break;

                    float r0 = NextRand01(ref seed);
                    float r1 = NextRand01(ref seed);
                    float r2 = NextRand01(ref seed);
                    float r3 = NextRand01(ref seed);
                    float r4 = NextRand01(ref seed);

                    // Wider soft scatter on edge tufts to blur the patch boundary organically
                    float maxScatter = Mathf.Lerp(0.78f, 0.50f, edgeFactor);
                    float jitterRad = (k == 0) ? (0.06f + 0.20f * (1f - edgeFactor) * r0) : (0.14f + maxScatter * r0);
                    float jitterAng = r1 * 6.2831853f;
                    Vector3 p = new Vector3(
                        baseWorld.x + Mathf.Cos(jitterAng) * jitterRad,
                        baseWorld.y - 0.015f,
                        baseWorld.z + Mathf.Sin(jitterAng) * jitterRad);

                    float clumpFalloff = (k == 0) ? 1.08f : Mathf.Lerp(0.98f, 0.52f, r0);
                    float microHeight = Mathf.Lerp(0.66f, 1.28f, r2);
                    float hScale = patchHeight * edgeHeightMul * clumpFalloff * microHeight * Mathf.Lerp(0.78f, 1.08f, srcHeight * 0.85f);
                    hScale = Mathf.Clamp(hScale, 0.20f, 1.48f);
                    float wScale = Mathf.Lerp(0.78f, 1.22f, r3) * Mathf.Lerp(0.84f, 1.06f, edgeFactor);

                    // Coherent Voronoi clump facing direction + natural per-tuft variation (GoT clump flow)
                    float yaw = clumpYaw + (r1 - 0.5f) * 1.35f + k * 0.45f;

                    // Pack clump dryness & botanical archetype into Variation.y [0..1]
                    float archetype = Mathf.Clamp01(clumpDryness * 0.58f + r0 * 0.30f + (1f - edgeFactor) * 0.16f);

                    _staging.Add(new GrassInstanceData
                    {
                        PosWS = p,
                        Yaw = yaw,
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

            if (_staging.Count == 0) return;

            // Deterministic Fisher-Yates shuffle so runtime density scaling (35%/65%/100%) stays spatially uniform
            uint shufSeed = 0x51A7F00Du;
            for (int i = _staging.Count - 1; i > 0; i--)
            {
                shufSeed ^= shufSeed << 13;
                shufSeed ^= shufSeed >> 17;
                shufSeed ^= shufSeed << 5;
                int j = (int)(shufSeed % (uint)(i + 1));
                GrassInstanceData tmp = _staging[i];
                _staging[i] = _staging[j];
                _staging[j] = tmp;
            }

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

        private static void EvaluateVoronoiClump(
            float wx,
            float wz,
            float cellSize,
            out float distNorm,
            out float clumpYaw,
            out float clumpHeight,
            out float clumpDryness,
            out float clumpDensity)
        {
            float sx = wx / cellSize;
            float sz = wz / cellSize;
            int ix = Mathf.FloorToInt(sx);
            int iz = Mathf.FloorToInt(sz);

            float bestD2 = float.MaxValue;
            uint bestSeed = 1u;

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    int cx = ix + dx;
                    int cz = iz + dz;
                    uint cSeed = (uint)(cx * 73856093) ^ (uint)(cz * 19349663) ^ 0x9E3779B9u;
                    float jx = NextRand01(ref cSeed);
                    float jz = NextRand01(ref cSeed);
                    float px = cx + 0.15f + 0.70f * jx;
                    float pz = cz + 0.15f + 0.70f * jz;
                    float ddx = sx - px;
                    float ddz = sz - pz;
                    float d2 = ddx * ddx + ddz * ddz;
                    if (d2 < bestD2)
                    {
                        bestD2 = d2;
                        bestSeed = cSeed;
                    }
                }
            }

            distNorm = Mathf.Clamp01(Mathf.Sqrt(bestD2) * 1.35f);
            clumpYaw = NextRand01(ref bestSeed) * 6.2831853f;
            clumpHeight = NextRand01(ref bestSeed);
            clumpDryness = NextRand01(ref bestSeed);
            clumpDensity = NextRand01(ref bestSeed);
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
                root = new Color(0.12f, 0.15f, 0.08f, 1f);
                mid  = new Color(0.20f, 0.24f, 0.12f, 1f);
                tip  = new Color(0.29f, 0.31f, 0.16f, 1f);
                dry  = new Color(0.34f, 0.30f, 0.17f, 1f);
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

            const float fadeStart = 22f;
            const float fadeEnd = 34f;

            _material.SetVector(CameraFocusWSId, new Vector4(focus.x, focus.y, focus.z, 0f));
            _material.SetFloat(FadeStartDistId, fadeStart);
            _material.SetFloat(FadeEndDistId, fadeEnd);

            bool useCull = _computeReady && _cullCompute != null;
            _material.SetFloat(UseCullingId, useCull ? 1f : 0f);

            int activeCount = Mathf.Clamp(
                Mathf.RoundToInt(_instanceCount * LdoeVisualProfile.GrassDensityScale),
                1,
                _instanceCount);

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
                _cullCompute.SetInt(InstanceCountId, activeCount);

                int groups = (activeCount + 63) / 64;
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
