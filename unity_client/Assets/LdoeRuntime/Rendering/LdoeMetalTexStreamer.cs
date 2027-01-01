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

        private static readonly string[] TexProps =
        {
            "_MainTex", "_BaseMap", "_Layer0", "_Layer1", "_Layer2",
            "_Coverage0", "_Coverage1", "_Coverage2", "_EmitTex",
            "_LayerWet", "_LayerMix", "_SlopeTexture", "_AlphaR",
        };

        private static readonly int[] TexPropIds = BuildPropIds();
        private static LdoeMetalTexStreamer _instance;

        private readonly Dictionary<string, PackEntry> _index = new Dictionary<string, PackEntry>(4096, StringComparer.Ordinal);
        private readonly Dictionary<string, CachedTexture> _cache = new Dictionary<string, CachedTexture>(512, StringComparer.Ordinal);
        private readonly HashSet<int> _scannedMaterials = new HashSet<int>(1024);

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
        private double _totalDecodeMs;
        private double _totalGpuMs;
        private int _swappedMaterialSlots;
        private readonly Queue<PendingUpgrade> _upgradeQueue = new Queue<PendingUpgrade>(64);

        public static int PackTextureCount => _instance != null ? _instance._index.Count : 0;
        public static int DecodedTextureCount => _instance != null ? _instance._cache.Count : 0;
        public static int SwappedSlots => _instance != null ? _instance._swappedMaterialSlots : 0;
        public static double TotalGpuMs => _instance != null ? _instance._totalGpuMs : 0.0;
        public static double TotalDecodeMs => _instance != null ? _instance._totalDecodeMs : 0.0;

        private static int[] BuildPropIds()
        {
            int[] ids = new int[TexProps.Length];
            for (int i = 0; i < TexProps.Length; i++)
            {
                ids[i] = Shader.PropertyToID(TexProps[i]);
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
            // Schedule 2 clean post-load scans (immediate + 0.6s after async chunk spawn), then ZERO polling!
            _pendingDeferredScans = 2;
            _nextScanTime = Time.unscaledTime + 0.05f;
        }

        private void LateUpdate()
        {
            if (!_packLoaded) return;

            if (_pendingDeferredScans > 0 && Time.unscaledTime >= _nextScanTime)
            {
                _pendingDeferredScans--;
                _nextScanTime = Time.unscaledTime + 0.65f;
                EnqueueUpgrades();
            }

            // Drain queue smoothly: burst during initial load, max 1 texture/frame during active play (flat frametime!)
            int budget = _pendingDeferredScans > 0 ? 4 : 1;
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

        private void EnqueueUpgrades()
        {
            if (!_packLoaded) return;
            Renderer[] renderers = FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int r = 0; r < renderers.Length; r++)
            {
                Renderer rend = renderers[r];
                if (rend == null) continue;
                Material[] mats = rend.sharedMaterials;
                if (mats == null) continue;
                for (int m = 0; m < mats.Length; m++)
                {
                    Material mat = mats[m];
                    if (mat == null) continue;
                    int matId = mat.GetInstanceID();
                    if (_scannedMaterials.Contains(matId)) continue;
                    _scannedMaterials.Add(matId);
                    CollectMaterialUpgrades(mat);
                }
            }
        }

        private void CollectMaterialUpgrades(Material mat)
        {
            for (int i = 0; i < TexPropIds.Length; i++)
            {
                int pid = TexPropIds[i];
                if (!mat.HasProperty(pid)) continue;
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
        }

        private Texture2D GetOrDecode(string texName, PackEntry entry, TextureWrapMode wrapMode)
        {
            if (_cache.TryGetValue(texName, out CachedTexture cached) && cached.UnityTex != null)
            {
                return cached.UnityTex;
            }

            if (_packStream == null || entry.Length <= 0) return null;

            byte[] heicBuf = new byte[entry.Length];
            _packStream.Seek(entry.Offset, SeekOrigin.Begin);
            int totalRead = 0;
            while (totalRead < entry.Length)
            {
                int n = _packStream.Read(heicBuf, totalRead, entry.Length - totalRead);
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
                heicBuf,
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
