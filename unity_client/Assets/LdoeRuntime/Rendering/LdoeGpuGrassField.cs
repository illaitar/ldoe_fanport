using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Ldoe.Runtime.Rendering
{
    /// <summary>
    /// GPU-instanced, compute-culled, interactive 3D geometric grass renderer for LDOE outdoor locations.
    /// Reads exact valid grass placements from native LocationController chunk Grass meshes (respecting
    /// roads, grassless zones, displacements, and Builder FlexGrass), hides flat AlphaTest billboards
    /// in Enhanced mode, and renders 3x denser 3D curved tufts in a single RenderMeshIndirect draw call
    /// with zero AlphaTest discard (full Apple Metal HSR + 4x MSAA), wind gusts, and character bending.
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
        private Bounds _worldBounds;
        private int _instanceCount;

        private readonly List<MeshRenderer> _hiddenBillboards = new List<MeshRenderer>(64);
        private readonly List<MeshFilter> _sourceFilters = new List<MeshFilter>(64);
        private readonly List<GrassInstanceData> _staging = new List<GrassInstanceData>(8192);
        private readonly Vector4[] _interactors = new Vector4[MaxInteractors];
        private readonly Plane[] _frustumPlanes = new Plane[6];
        private readonly Vector4[] _frustumVectors = new Vector4[6];

        private LocationController _trackedLocation;
        private int _lastChunkCount = -1;
        private int _lastFlexHash = 0;
        private float _nextScanTime;
        private float _nextFlexCheckTime;
        private float _nextActorRefreshTime;
        private bool _billboardsHidden;
        private int _renderedFrames;
        private Camera _cachedCam;

        private readonly List<Transform> _cachedActors = new List<Transform>(32);

        public static int ActiveInstanceCount => _instance != null ? _instance._instanceCount : 0;
        public static int RenderedFrames => _instance != null ? _instance._renderedFrames : 0;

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
            RestoreBillboards();
            ReleaseBuffers();
            if (_tuftMesh != null) Destroy(_tuftMesh);
            if (_material != null) Destroy(_material);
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
            _cachedCam = null;
            _lastChunkCount = -1;
            _lastFlexHash = 0;
            _cachedActors.Clear();
            _nextScanTime = Time.unscaledTime + 0.15f;
        }

        private void InitializeResources()
        {
            _tuftMesh = BuildTuftMesh();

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
        /// Builds a 6-blade curved 3D geometric grass tuft (30 triangles, zero alpha cutout).
        /// Blades fan radially at isometric-friendly 20-40 deg inclinations so grass reads lush from ~45 deg pitch.
        /// </summary>
        private static Mesh BuildTuftMesh()
        {
            const int bladeCount = 6;
            const int segments = 3;
            const int vertsPerBlade = segments * 2 + 1; // 2 per tier + 1 pointed tip
            const int trisPerBlade = (segments - 1) * 2 + 1; // 5 triangles per blade

            Vector3[] verts = new Vector3[bladeCount * vertsPerBlade];
            Vector3[] norms = new Vector3[bladeCount * vertsPerBlade];
            Vector2[] uvs = new Vector2[bladeCount * vertsPerBlade];
            int[] tris = new int[bladeCount * trisPerBlade * 3];

            // Grounded survival meadow proportions (finer botanical blades, ankle-to-shin height)
            float[] angles  = { 0.0f, 1.05f, 2.12f, 3.18f, 4.25f, 5.31f };
            float[] heights = { 0.44f, 0.34f, 0.49f, 0.31f, 0.40f, 0.27f };
            float[] widths  = { 0.056f, 0.050f, 0.054f, 0.048f, 0.052f, 0.045f };
            float[] leans   = { 0.20f, 0.25f, 0.17f, 0.27f, 0.22f, 0.28f };
            float[] offsets = { 0.03f, 0.08f, 0.05f, 0.10f, 0.06f, 0.09f };
            float[] shades  = { 0.94f, 0.38f, 0.78f, 0.25f, 0.64f, 0.50f };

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
                    float halfW = w * 0.5f * (1f - t * 0.68f);
                    float y = h * t;
                    float outDist = lean * t * t;
                    Vector3 center = basePos + fwd * outDist + Vector3.up * y;

                    // Outward-tilted normal catches directional sunlight across curved faces
                    Vector3 n = (Vector3.up + fwd * (0.45f * t + 0.15f)).normalized;

                    int vL = vBase + s * 2;
                    int vR = vL + 1;
                    verts[vL] = center - right * halfW;
                    verts[vR] = center + right * halfW;
                    norms[vL] = (n - right * 0.22f).normalized;
                    norms[vR] = (n + right * 0.22f).normalized;
                    uvs[vL] = new Vector2(shade, t);
                    uvs[vR] = new Vector2(shade, t);
                }

                // Pointed tip vertex
                int vTip = vBase + segments * 2;
                verts[vTip] = basePos + fwd * lean + Vector3.up * h;
                norms[vTip] = (Vector3.up + fwd * 0.6f).normalized;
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

            Mesh mesh = new Mesh { name = "LdoeGpuGrassTuft" };
            mesh.vertices = verts;
            mesh.normals = norms;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }

        private void LateUpdate()
        {
            if (_material == null || _tuftMesh == null)
            {
                return;
            }

            bool wantEnhanced = LdoeVisualProfile.Enabled && LdoeVisualProfile.GrassEnabled;
            if (!wantEnhanced)
            {
                if (_billboardsHidden)
                {
                    RestoreBillboards();
                }
                return;
            }

            float now = Time.unscaledTime;

            // Detect location load or chunk streaming changes
            if (_trackedLocation == null || now >= _nextScanTime)
            {
                _nextScanTime = now + 1.0f;
                CheckAndRebuildLocationGrass();
            }

            if (_instanceCount <= 0 || _instanceBuffer == null)
            {
                return;
            }

            // Keep native flat billboards hidden while Enhanced grass is active
            if (!_billboardsHidden)
            {
                HideBillboards();
            }

            // Periodically check if Builder FlexGrass hid tufts under a newly placed floor
            if (now >= _nextFlexCheckTime)
            {
                _nextFlexCheckTime = now + 0.75f;
                int curHash = ComputeFlexHash();
                if (curHash != _lastFlexHash)
                {
                    RebuildFromTrackedLocation();
                }
            }

            Camera cam = ResolveGameCamera();
            if (cam == null)
            {
                return;
            }

            UpdateInteractors(now);
            RenderGrass(cam);
            _renderedFrames++;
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
                // Skip UI-only overlay cameras (prefer perspective battle world camera)
                if (!c.orthographic && c.cullingMask != (1 << 5))
                {
                    if (best == null || c.depth < best.depth)
                    {
                        best = c;
                    }
                }
            }
            if (best == null && all.Length > 0)
            {
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] != null && all[i].isActiveAndEnabled && all[i].targetTexture == null)
                    {
                        best = all[i];
                        break;
                    }
                }
            }
            _cachedCam = best;
            return best;
        }

        private void CheckAndRebuildLocationGrass()
        {
            BattleController battle = FindFirstObjectByType<BattleController>();
            if (battle == null)
            {
                if (_trackedLocation != null) InvalidateLocation();
                return;
            }

            LocationController loc = FindFirstObjectByType<LocationController>();
            if (loc == null || loc.Chunks == null)
            {
                if (_trackedLocation != null) InvalidateLocation();
                return;
            }

            int grassChunkCount = CountGrassChunks(loc);
            if (loc != _trackedLocation || grassChunkCount != _lastChunkCount)
            {
                _trackedLocation = loc;
                _lastChunkCount = grassChunkCount;
                RebuildFromTrackedLocation();
            }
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
                    if (ch != null && ch.ChunkTransform != null)
                    {
                        Transform g = ch.ChunkTransform.Find("Grass");
                        if (g != null) count++;
                    }
                }
            }
            return count;
        }

        private int ComputeFlexHash()
        {
            unchecked
            {
                int hash = 17;
                for (int i = 0; i < _sourceFilters.Count; i++)
                {
                    MeshFilter mf = _sourceFilters[i];
                    if (mf == null) continue;
                    Mesh m = mf.sharedMesh;
                    if (m == null) continue;
                    int vc = m.vertexCount;
                    hash = hash * 31 + vc;
                    if (vc >= 4)
                    {
                        Vector3[] verts = m.vertices;
                        int step = Math.Max(4, (vc / 16) * 4);
                        for (int v = 0; v < vc; v += step)
                        {
                            hash = hash * 31 + (verts[v].y < -1.5f ? 1 : 0);
                        }
                    }
                }
                return hash;
            }
        }

        private void RebuildFromTrackedLocation()
        {
            RestoreBillboards(clearList: true);
            ReleaseBuffers();
            _sourceFilters.Clear();
            _staging.Clear();

            if (_trackedLocation == null || _trackedLocation.Chunks == null)
            {
                return;
            }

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

                    if (sampleMat == null && mr.sharedMaterial != null)
                    {
                        sampleMat = mr.sharedMaterial;
                    }

                    _hiddenBillboards.Add(mr);
                    _sourceFilters.Add(mf);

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

                        // Skip grass pushed underground by Builder FlexGrass
                        if (b0.y < -1.5f) continue;

                        Vector3 baseLocal = (b0 + b1) * 0.5f;
                        Vector3 baseWorld = l2w.MultiplyPoint3x4(baseLocal);
                        float srcHeight = Mathf.Clamp((t0 - b0).magnitude, 0.35f, 1.45f);

                        // Deterministic spatial hash so grass layout is stable across rebuilds
                        uint seed = HashCoord(baseWorld.x, baseWorld.z, (uint)q);

                        for (int k = 0; k < TuftsPerSourceQuad; k++)
                        {
                            if (_staging.Count >= MaxInstances) break;

                            float r0 = NextRand01(ref seed);
                            float r1 = NextRand01(ref seed);
                            float r2 = NextRand01(ref seed);
                            float r3 = NextRand01(ref seed);
                            float r4 = NextRand01(ref seed);

                            float jitterRad = (k == 0) ? 0.07f : (0.18f + 0.44f * r0);
                            float jitterAng = r1 * 6.2831853f;
                            Vector3 p = new Vector3(
                                baseWorld.x + Mathf.Cos(jitterAng) * jitterRad,
                                baseWorld.y - 0.015f,
                                baseWorld.z + Mathf.Sin(jitterAng) * jitterRad);

                            float hScale = Mathf.Lerp(0.74f, 1.18f, r2) * Mathf.Lerp(0.80f, 1.12f, srcHeight * 0.85f);
                            float wScale = Mathf.Lerp(0.84f, 1.16f, r3);

                            _staging.Add(new GrassInstanceData
                            {
                                PosWS = p,
                                Yaw = r1 * 6.2831853f + k * 2.094f,
                                Scale = new Vector2(wScale, hScale),
                                Variation = new Vector2(r4 * 6.2831853f, r0),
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

            if (_staging.Count == 0)
            {
                return;
            }

            ApplyBiomePalette(sampleMat);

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

            _lastFlexHash = ComputeFlexHash();
            HideBillboards();
        }

        private void ApplyBiomePalette(Material sampleMat)
        {
            string hint = string.Empty;
            if (sampleMat != null)
            {
                hint += sampleMat.name;
                if (sampleMat.mainTexture != null)
                {
                    hint += " " + sampleMat.mainTexture.name;
                }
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
            else if (low.Contains("swamp") || low.Contains("dark") || low.Contains("bog"))
            {
                root = new Color(0.14f, 0.20f, 0.11f, 1f);
                mid  = new Color(0.23f, 0.31f, 0.16f, 1f);
                tip  = new Color(0.35f, 0.41f, 0.22f, 1f);
                dry  = new Color(0.32f, 0.32f, 0.18f, 1f);
            }
            else
            {
                // Authentic grounded survival meadow olive-green (blends naturally into LDOE terrain)
                root = new Color(0.16f, 0.22f, 0.10f, 1f);
                mid  = new Color(0.27f, 0.35f, 0.15f, 1f);
                tip  = new Color(0.41f, 0.47f, 0.21f, 1f);
                dry  = new Color(0.39f, 0.37f, 0.19f, 1f);
            }

            if (sampleMat != null && sampleMat.HasProperty("_Color"))
            {
                Color tint = sampleMat.GetColor("_Color");
                float lum = tint.r * 0.299f + tint.g * 0.587f + tint.b * 0.114f;
                if (lum > 0.25f)
                {
                    Color softTint = Color.Lerp(Color.white, tint, 0.35f);
                    root *= softTint;
                    mid  *= softTint;
                    tip  *= softTint;
                }
            }

            _material.SetColor(RootColorId, root);
            _material.SetColor(MidColorId, mid);
            _material.SetColor(TipColorId, tip);
            _material.SetColor(DryColorId, dry);
        }

        private void UpdateInteractors(float now)
        {
            int count = 0;
            Vector3 playerPos = Vector3.zero;
            bool hasPlayer = false;

            GameManager gm = GameManager.Instance;
            if (gm != null && gm.Player != null && gm.Player.Character != null)
            {
                playerPos = gm.Player.Character.Position;
                _interactors[count++] = new Vector4(playerPos.x, playerPos.y, playerPos.z, 0.82f);
                hasPlayer = true;
            }

            // Refresh nearby animated character transforms (zombies/animals/NPCs) every 0.5s
            if (now >= _nextActorRefreshTime)
            {
                _nextActorRefreshTime = now + 0.5f;
                _cachedActors.Clear();
                Animator[] anims = FindObjectsByType<Animator>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                for (int i = 0; i < anims.Length; i++)
                {
                    Animator a = anims[i];
                    if (a == null || !a.isActiveAndEnabled) continue;
                    Transform tr = a.transform;
                    if (tr != null) _cachedActors.Add(tr);
                }
            }

            if (hasPlayer)
            {
                for (int i = 0; i < _cachedActors.Count && count < MaxInteractors; i++)
                {
                    Transform tr = _cachedActors[i];
                    if (tr == null) continue;
                    Vector3 p = tr.position;
                    float dx = p.x - playerPos.x;
                    float dz = p.z - playerPos.z;
                    float d2 = dx * dx + dz * dz;
                    if (d2 < 0.08f || d2 > 225f) continue; // skip self & far actors
                    _interactors[count++] = new Vector4(p.x, p.y, p.z, 0.68f);
                }
            }

            Shader.SetGlobalVectorArray(InteractorsId, _interactors);
            Shader.SetGlobalInt(InteractorCountId, count);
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
            if (clearList)
            {
                _hiddenBillboards.Clear();
            }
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
