using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ldoe.Runtime.Rendering
{
    /// <summary>
    /// Seamless Apple Metal HEIC -> GPU ASTC texture streamer for macOS ARM64 & iOS ARM64.
    /// Reads `StreamingAssets/ldoetex.pack` index at startup (<2ms). Whenever a 3D material holds a
    /// 4x4 placeholder Texture2D whose name exists in the HEIC pack, decodes it on Apple Media Engine
    /// + Metal Compute GPU into a full-mipmapped native ASTC MTLTexture, caches it, and swaps it in.
    /// Sprites, UI, Fonts, Loading screens, and KMBaker character skins are never touched.
    /// </summary>
    public sealed class LdoeMetalTexStreamer : MonoBehaviour
    {
        private struct PackEntry
        {
            public ushort Flags; // bit0=hasAlpha, bit1=mipmaps
            public uint Width;
            public uint Height;
            public long Offset;
            public int Length;
        }

        private struct CachedTexture
        {
            public Texture2D UnityTex;
            public IntPtr NativePtr;
        }

        private static readonly Dictionary<int, int[]> ShaderTexPropIdsCache = new Dictionary<int, int[]>(128);
        private static LdoeMetalTexStreamer _instance;

        private readonly Dictionary<string, PackEntry> _index = new Dictionary<string, PackEntry>(4096, StringComparer.Ordinal);
        private readonly Dictionary<string, CachedTexture> _cache = new Dictionary<string, CachedTexture>(512, StringComparer.Ordinal);
        private readonly HashSet<int> _cleanMaterials = new HashSet<int>(1024);

        private struct PendingUpgrade
        {
            public Material Mat;
            public int PropId;
            public string TexName;
            public PackEntry Entry;
            public TextureWrapMode WrapMode;
        }

        private FileStream _packStream;
        private bool _packLoaded;
        private int _pendingDeferredScans;
        private float _nextScanTime;
        private float _nextPeriodicProbeTime;
        private int _lastRendererCount = -1;
        private double _totalDecodeMs;
        private double _totalGpuMs;
        private int _swappedMaterialSlots;
        private readonly Queue<PendingUpgrade> _upgradeQueue = new Queue<PendingUpgrade>(64);
        private readonly List<Material> _matScratch = new List<Material>(8);
        private byte[] _heicReadBuf = new byte[65536];

        public static int PackTextureCount => _instance != null ? _instance._index.Count : 0;
        public static int DecodedTextureCount => _instance != null ? _instance._cache.Count : 0;
        public static int SwappedSlots => _instance != null ? _instance._swappedMaterialSlots : 0;
        public static double TotalGpuMs => _instance != null ? _instance._totalGpuMs : 0.0;
        public static double TotalDecodeMs => _instance != null ? _instance._totalDecodeMs : 0.0;

        private static int[] GetShaderTexturePropIds(Material mat)
        {
            Shader sh = mat.shader;
            if (sh == null) return Array.Empty<int>();
            int sid = sh.GetInstanceID();
            if (!ShaderTexPropIdsCache.TryGetValue(sid, out int[] ids))
            {
                ids = mat.GetTexturePropertyNameIDs();
                ShaderTexPropIdsCache[sid] = ids ?? Array.Empty<int>();
            }
            return ids;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoBootstrap()
        {
            if (_instance != null) return;
            string packPath = Path.Combine(Application.streamingAssetsPath, "ldoetex.pack");
            if (!File.Exists(packPath))
            {
                return; // Standard unstripped build — zero overhead!
            }
            GameObject go = new GameObject("[LdoeMetalTexStreamer]");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<LdoeMetalTexStreamer>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            LoadPackIndex();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            foreach (KeyValuePair<string, CachedTexture> kv in _cache)
            {
                if (kv.Value.UnityTex != null) Destroy(kv.Value.UnityTex);
                LdoeMetalTexBridge.ReleaseNativeTexture(kv.Value.NativePtr);
            }
            _cache.Clear();
            if (_packStream != null)
            {
                _packStream.Dispose();
                _packStream = null;
            }
            if (_instance == this) _instance = null;
        }

        private void LoadPackIndex()
        {
            string packPath = Path.Combine(Application.streamingAssetsPath, "ldoetex.pack");
            if (!File.Exists(packPath)) return;
            if (!LdoeMetalTexBridge.EnsureInitialized()) return;

            try
            {
                _packStream = new FileStream(packPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                using (BinaryReader br = new BinaryReader(_packStream, Encoding.UTF8, leaveOpen: true))
                {
                    byte[] magic = br.ReadBytes(4);
                    if (magic.Length != 4 || magic[0] != 'L' || magic[1] != 'D' || magic[2] != 'T' || magic[3] != 'X')
                    {
                        Debug.LogWarning("[LdoeMetalTexStreamer] Invalid ldoetex.pack header");
                        return;
                    }
                    uint version = br.ReadUInt32();
                    uint count = br.ReadUInt32();
                    br.ReadUInt32(); // reserved

                    for (uint i = 0; i < count; i++)
                    {
                        ushort nlen = br.ReadUInt16();
                        ushort flags = br.ReadUInt16();
                        uint w = br.ReadUInt32();
                        uint h = br.ReadUInt32();
                        long off = (long)br.ReadUInt64();
                        int len = (int)br.ReadUInt32();
                        byte[] nameBytes = br.ReadBytes(nlen);
                        string name = Encoding.UTF8.GetString(nameBytes);
                        if (!_index.ContainsKey(name))
                        {
                            _index[name] = new PackEntry
                            {
                                Flags = flags,
                                Width = w,
                                Height = h,
                                Offset = off,
                                Length = len,
                            };
                        }
                    }
                    _packLoaded = _index.Count > 0;
                    Debug.Log($"[LdoeMetalTexStreamer] Loaded ldoetex.pack v{version} ({_index.Count} HEIC textures ready for Metal GPU ASTC)");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[LdoeMetalTexStreamer] Failed loading ldoetex.pack: " + ex);
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // Scan immediately + follow-up waves to catch async Addressables chunks & Builder floors!
            _cleanMaterials.Clear();
            _lastRendererCount = -1;
            _pendingDeferredScans = 6;
            _nextScanTime = Time.unscaledTime + 0.02f;
            _nextPeriodicProbeTime = Time.unscaledTime + 4.0f;
        }

        private void LateUpdate()
        {
            if (!_packLoaded) return;

            float now = Time.unscaledTime;
            if (_pendingDeferredScans > 0 && now >= _nextScanTime)
            {
                _pendingDeferredScans--;
                _nextScanTime = now + (_pendingDeferredScans >= 3 ? 0.35f : 0.85f);
                EnqueueUpgrades();
            }
            else if (now >= _nextPeriodicProbeTime)
            {
                // Low-cost periodic check every 4.5s to catch dynamically built floors/props/enemies with minimal overhead
                _nextPeriodicProbeTime = now + 4.5f;
                EnqueueUpgrades();
            }

            // Burst-decode aggressively during loading screens / scene entry so players never see 4x4 stubs; smooth 2/frame in steady play
            Assets.Core.Manager.GameManager gm = Assets.Core.Manager.GameManager.Instance;
            bool isLoading = gm != null && gm.GameSceneManager != null && gm.GameSceneManager.IsLoading;
            int budget = isLoading ? 32 : (_pendingDeferredScans > 0 ? 16 : 2);
            while (budget > 0 && _upgradeQueue.Count > 0)
            {
                PendingUpgrade job = _upgradeQueue.Dequeue();
                if (job.Mat == null) continue;
                Texture2D upgraded = GetOrDecode(job.TexName, job.Entry, job.WrapMode);
                if (upgraded != null)
                {
                    job.Mat.SetTexture(job.PropId, upgraded);
                    _swappedMaterialSlots++;
                }
                budget--;
            }
        }

        private static readonly int CloudShadowTexId = Shader.PropertyToID("_CloudShadowTex");

        private void UpgradeGlobalShaderTextures()
        {
            Texture tex = Shader.GetGlobalTexture(CloudShadowTexId);
            if (tex == null || tex.width != 4 || tex.height != 4) return;
            string texName = tex.name;
            if (string.IsNullOrEmpty(texName)) return;
            if (!_index.TryGetValue(texName, out PackEntry entry)) return;
            Texture2D upgraded = GetOrDecode(texName, entry, tex.wrapMode);
            if (upgraded != null)
            {
                Shader.SetGlobalTexture(CloudShadowTexId, upgraded);
                _swappedMaterialSlots++;
            }
        }

        private void EnqueueUpgrades()
        {
            if (!_packLoaded) return;
            UpgradeGlobalShaderTextures();
            Renderer[] renderers = FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (_pendingDeferredScans == 0 && renderers.Length == _lastRendererCount && _upgradeQueue.Count == 0)
            {
                return;
            }
            _lastRendererCount = renderers.Length;
            for (int r = 0; r < renderers.Length; r++)
            {
                Renderer rend = renderers[r];
                if (rend == null) continue;
                _matScratch.Clear();
                rend.GetSharedMaterials(_matScratch);
                for (int m = 0; m < _matScratch.Count; m++)
                {
                    Material mat = _matScratch[m];
                    if (mat == null) continue;
                    int matId = mat.GetInstanceID();
                    if (_cleanMaterials.Contains(matId)) continue;
                    if (CollectMaterialUpgrades(mat))
                    {
                        _cleanMaterials.Add(matId);
                    }
                }
            }
        }

        private bool CollectMaterialUpgrades(Material mat)
        {
            int[] propIds = GetShaderTexturePropIds(mat);
            bool anyQueued = false;
            for (int i = 0; i < propIds.Length; i++)
            {
                int pid = propIds[i];
                Texture tex = mat.GetTexture(pid);
                if (tex == null) continue;
                if (tex.width != 4 || tex.height != 4) continue;
                string texName = tex.name;
                if (string.IsNullOrEmpty(texName)) continue;
                if (!_index.TryGetValue(texName, out PackEntry entry)) continue;

                // Instant zero-cost swap if already cached; otherwise queue for budgeted decode!
                if (_cache.TryGetValue(texName, out CachedTexture cached) && cached.UnityTex != null)
                {
                    mat.SetTexture(pid, cached.UnityTex);
                    _swappedMaterialSlots++;
                }
                else
                {
                    anyQueued = true;
                    _upgradeQueue.Enqueue(new PendingUpgrade
                    {
                        Mat = mat,
                        PropId = pid,
                        TexName = texName,
                        Entry = entry,
                        WrapMode = tex.wrapMode,
                    });
                }
            }
            return !anyQueued;
        }

        private Texture2D GetOrDecode(string texName, PackEntry entry, TextureWrapMode wrapMode)
        {
            if (_cache.TryGetValue(texName, out CachedTexture cached) && cached.UnityTex != null)
            {
                return cached.UnityTex;
            }

            if (_packStream == null || entry.Length <= 0) return null;

            if (_heicReadBuf.Length < entry.Length)
            {
                _heicReadBuf = new byte[Math.Max(entry.Length, _heicReadBuf.Length * 2)];
            }
            _packStream.Seek(entry.Offset, SeekOrigin.Begin);
            int totalRead = 0;
            while (totalRead < entry.Length)
            {
                int n = _packStream.Read(_heicReadBuf, totalRead, entry.Length - totalRead);
                if (n <= 0) break;
                totalRead += n;
            }
            if (totalRead != entry.Length) return null;

            bool wantMips = (entry.Flags & 2) != 0;
            // Use crisp ASTC 4x4 (0.15 dB from HEIC!) for all streamed 3D textures; 6x6 for 2048px env to halve VRAM
            LdoeMetalTexBridge.GpuFormat gpuFmt = (entry.Width >= 2048 || entry.Height >= 2048)
                ? LdoeMetalTexBridge.GpuFormat.Astc6x6
                : LdoeMetalTexBridge.GpuFormat.Astc4x4;

            Texture2D liveTex = LdoeMetalTexBridge.LoadHeicTexture(
                _heicReadBuf,
                entry.Length,
                gpuFmt,
                generateMipmaps: wantMips,
                flipVertical: true,
                out double decMs,
                out double gpuMs,
                out IntPtr nativePtr);

            if (liveTex == null) return null;

            liveTex.name = texName;
            liveTex.wrapMode = wrapMode;
            liveTex.filterMode = wantMips ? FilterMode.Trilinear : FilterMode.Bilinear;
            liveTex.anisoLevel = wantMips ? 4 : 1;

            _totalDecodeMs += decMs;
            _totalGpuMs += gpuMs;
            _cache[texName] = new CachedTexture { UnityTex = liveTex, NativePtr = nativePtr };
            return liveTex;
        }
    }
}
