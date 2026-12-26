// PORTED_CLASS: Assets.LocationGenerator.LevelOccupancyUtility
using LocationGenerator.Jobs;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Assets.LocationGenerator
{
    public static class LevelOccupancyUtility
    {
        private static Camera _camera;
        private static GameObject _cameraGO;
        private static RenderTexture _renderTexture;
        private static Texture2D _texture;
        private static int _cachedTexW;
        private static int _cachedTexH;
        private static float _cachedWorldW;
        private static float _cachedWorldH;
        private static readonly int CullingMask;

        // PORTED_RVA: 0x8cb1600
        static LevelOccupancyUtility()
        {
            CullingMask = (1 << LayerMask.NameToLayer("ShadowCasterDynamic")) | (1 << LayerMask.NameToLayer("DisableReflections"));
        }

        // PORTED_RVA: 0x8cb08f0
        public static NativeArray<bool> GetLevelOccupancy(Vector2Int terrainResolution, float chunkSize, float texelResolution)
        {
            float worldW = terrainResolution.x * chunkSize;
            float worldH = terrainResolution.y * chunkSize;
            int texW = Mathf.CeilToInt(worldW / texelResolution);
            int texH = Mathf.CeilToInt(worldH / texelResolution);
            EnsureResources(worldW, worldH, texW, texH);
            RenderTexture previous = RenderTexture.active;
            try
            {
                _camera.targetTexture = _renderTexture;
                _camera.Render();
                _camera.targetTexture = null;
                RenderTexture.active = _renderTexture;
                _texture.ReadPixels(new Rect(0f, 0f, texW, texH), 0, 0);
                _texture.Apply(false, false);
                RenderTexture.active = null;
                NativeArray<byte> rawData = _texture.GetRawTextureData<byte>();
                NativeArray<bool> occupancy = new NativeArray<bool>(texW * texH, Allocator.Persistent);
                new ProcessAlphaJob
                {
                    RawData = rawData,
                    Occupancy = occupancy
                }.Schedule(occupancy.Length, 64).Complete();
                return occupancy;
            }
            finally
            {
                RenderTexture.active = previous;
            }
        }

        // PORTED_RVA: 0x8cb0c9c
        private static void EnsureResources(float worldW, float worldH, int texW, int texH)
        {
            bool needsTextures = _renderTexture == null || !_renderTexture.IsCreated() || _cachedTexW != texW || _cachedTexH != texH || _texture == null;
            if (_camera == null)
            {
                _cameraGO = new GameObject("LevelOccupancy_Camera")
                {
                    hideFlags = HideFlags.HideAndDontSave
                };
                _camera = _cameraGO.AddComponent<Camera>();
                _camera.orthographic = true;
                _camera.clearFlags = CameraClearFlags.SolidColor;
                _camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
                _camera.cullingMask = CullingMask;
                _camera.transform.position = new Vector3(0f, 1000f, 0f);
                _camera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                _camera.enabled = false;
            }
            if (needsTextures)
            {
                DisposeResources();
                RenderTextureDescriptor desc = new RenderTextureDescriptor(texW, texH)
                {
                    colorFormat = RenderTextureFormat.ARGB32,
                    depthBufferBits = 0,
                    msaaSamples = 1,
                    sRGB = false,
                    useMipMap = false
                };
                _renderTexture = new RenderTexture(desc)
                {
                    filterMode = FilterMode.Point
                };
                _renderTexture.Create();
                _texture = new Texture2D(texW, texH, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point
                };
                _cachedTexW = texW;
                _cachedTexH = texH;
            }
            if (!Mathf.Approximately(worldW, _cachedWorldW) || !Mathf.Approximately(worldH, _cachedWorldH))
            {
                _camera.farClipPlane = 1001f;
                _camera.orthographicSize = worldH * 0.5f;
                _camera.aspect = worldW / worldH;
                _cachedWorldW = worldW;
                _cachedWorldH = worldH;
            }
        }

        // PORTED_RVA: 0x8cb134c
        private static void DisposeResources()
        {
            if (_texture != null)
            {
                Object.DestroyImmediate(_texture);
                _texture = null;
            }
            if (_renderTexture != null)
            {
                _renderTexture.Release();
                Object.DestroyImmediate(_renderTexture);
                _renderTexture = null;
            }
        }

        // PORTED_RVA: 0x8cb14e4
        public static void DisposeAll()
        {
            DisposeResources();
            if (_cameraGO != null)
            {
                Object.DestroyImmediate(_cameraGO);
                _cameraGO = null;
                _camera = null;
            }
            _cachedTexW = 0;
            _cachedTexH = 0;
            _cachedWorldW = 0f;
            _cachedWorldH = 0f;
        }
    }
}
