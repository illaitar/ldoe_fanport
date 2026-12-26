using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.UI.Common.RenderTextures;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.UI.Common.RawImageModel
{
    public class RawImageModelContainer : ViewBase
    {
        [SerializeField]
        private bool _fitCameraToRawImage;
        [SerializeField]
        private bool _usePooledTexture;
        [SerializeField]
        private bool _renderOnlyWhenVisible;
        [SerializeField]
        private bool _disableSceneFog;
        [SerializeField]
        private RectTransform _stageSpace;
        [SerializeField]
        private Transform[] _stageContent;

        // PORTED_RVA: 0x53ebae8
        private static readonly int FogParamZId = Shader.PropertyToID("_FogParamZ");
        private static readonly int FogParamWId = Shader.PropertyToID("_FogParamW");
        private const string PremultipliedShaderName = "LDoE/UI/Premultiplied";
        private static Material _premultipliedMaterial;
        private static readonly Color PreviewAmbientColor = new Color(0.5f, 0.5f, 0.5f, 1f);

        private readonly Vector3[] _rawImageCorners = new Vector3[4];
        private bool _isSceneOverrideSubscribed;
        private float _sceneFogParamZ;
        private float _sceneFogParamW;
        private Color _sceneAmbientSkyColor;
        private Color _sceneAmbientEquatorColor;
        private Color _sceneAmbientGroundColor;
        private Coroutine _coroutine;
        private RenderTexture _renderTexture;
        private RenderTexturePool _texturePool;
        private RectMask2D _visibilityMask;
        private PreviewStage _stage;
        private int _stageSlot;
        private Vector2 _rawImageSize;
        private float _baseOrthographicSize;
        private float _baseNearClipPlane;
        private float _baseFarClipPlane;
        private bool _isBaseCameraSettingsCaptured;
        private bool _isRendering;
        private float _canvasScaleFactor;
        private float _rawImageWorldScale;

        // PORTED_RVA: 0x53e9a4c
        // PORTED_RVA: 0x53e9a54
        [field: SerializeField]
        public Camera Camera { get; private set; }

        // PORTED_RVA: 0x53e9a5c
        // PORTED_RVA: 0x53e9a64
        [field: SerializeField]
        public RawImage RawImage { get; private set; }

        // PORTED_RVA: 0x53e9a6c
        // PORTED_RVA: 0x53e9a74
        [field: SerializeField]
        public float Scale { get; private set; } = 1f;

        // PORTED_RVA: 0x53e9a7c
        private void LateUpdate()
        {
            if (!_isRendering || RawImage == null || Camera == null)
            {
                return;
            }
            if (_stage != null)
            {
                _stage.Sync();
            }
            if (_usePooledTexture)
            {
                UpdatePooledTexture();
            }

            float scaleFactor = RawImage.canvas != null ? RawImage.canvas.scaleFactor : 1f;
            if (!Mathf.Approximately(_canvasScaleFactor, scaleFactor)
                || (_fitCameraToRawImage && !Mathf.Approximately(_rawImageWorldScale, RawImage.rectTransform.lossyScale.y))
                || _rawImageSize != RawImage.rectTransform.rect.size)
            {
                UpdateRenderSettings();
            }
        }

        // PORTED_RVA: 0x53ea340
        public void StartRender(bool oneShot, RenderTexturePool texturePool = null)
        {
            _isRendering = true;
            SubscribeSceneOverride();
            if (_usePooledTexture)
            {
                if (texturePool == null)
                {
                    throw new ArgumentNullException("texturePool");
                }
                _texturePool = texturePool;
                _visibilityMask = _renderOnlyWhenVisible
                    ? RawImage.GetComponentInParent<RectMask2D>(true)
                    : null;
                CreateStage();
                UpdatePooledTexture();
            }
            else
            {
                Camera.gameObject.SetSafeActive(true);
                Camera.targetTexture = _renderTexture;
                RawImage.texture = _renderTexture;
            }

            SetAlpha(1f);
            if (oneShot)
            {
                StartRenderTextureCoroutine();
            }
        }

        // PORTED_RVA: 0x53ea878
        private void StartRenderTextureCoroutine()
        {
            if (_coroutine != null)
            {
                return;
            }
            _coroutine = StartCoroutine(StartRenderTexture());
        }

        // PORTED_RVA: 0x53ea8c8
        // PORTED_RVA: 0x53ea934
        // PORTED_RVA: 0x53ebb94
        // PORTED_RVA: 0x53ebb98
        // PORTED_RVA: 0x53ebcb4
        // PORTED_RVA: 0x53ebcbc
        // PORTED_RVA: 0x53ebcf4
        private IEnumerator StartRenderTexture()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            Camera.gameObject.SetSafeActive(false);
            _coroutine = null;
            _isRendering = false;
        }

        // PORTED_RVA: 0x53ea95c
        public void InterruptRender()
        {
            _isRendering = false;
            SetAlpha(0f);
            if (Camera != null)
            {
                Camera.gameObject.SetSafeActive(false);
            }
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
            }
            UnsubscribeSceneOverride();
            if (!_usePooledTexture)
            {
                return;
            }
            ReturnPooledTexture();
            ReleaseStage();
            _texturePool = null;
            _visibilityMask = null;
        }

        // PORTED_RVA: 0x53eacc4
        private void OnEnable()
        {
            if (_stage != null)
            {
                _stage.SetActive(true);
            }
        }

        // PORTED_RVA: 0x53eacd8
        private void OnDisable()
        {
            if (_stage != null)
            {
                _stage.SetActive(false);
            }
        }

        // PORTED_RVA: 0x53eacec
        protected override void OnInit()
        {
            CaptureBaseCameraSettings();
            ApplyPremultipliedMaterial();
            if (!_usePooledTexture)
            {
                UpdateRenderSettings();
            }
        }

        // PORTED_RVA: 0x53eafe0
        protected override void OnDispose()
        {
            UnsubscribeSceneOverride();
            if (_usePooledTexture)
            {
                ReturnPooledTexture();
                if (_stage != null)
                {
                    _stage.Destroy();
                    _stage = null;
                    if (_texturePool != null)
                    {
                        _texturePool.ReleaseStageSlot(_stageSlot);
                    }
                }
                return;
            }

            if (Camera != null)
            {
                Camera.targetTexture = null;
            }
            if (RawImage != null)
            {
                RawImage.texture = null;
            }
            if (_renderTexture != null)
            {
                _renderTexture.Release();
                UnityEngine.Object.Destroy(_renderTexture);
                _renderTexture = null;
            }
        }

        // PORTED_RVA: 0x53ea4bc
        private void SubscribeSceneOverride()
        {
            if (_isSceneOverrideSubscribed)
            {
                return;
            }
            _isSceneOverrideSubscribed = true;
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
            RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
        }

        // PORTED_RVA: 0x53eaa64
        private void UnsubscribeSceneOverride()
        {
            if (!_isSceneOverrideSubscribed)
            {
                return;
            }
            _isSceneOverrideSubscribed = false;
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
            RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
        }

        // PORTED_RVA: 0x53eb15c
        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (renderingCamera != Camera)
            {
                return;
            }
            _sceneAmbientSkyColor = RenderSettings.ambientSkyColor;
            _sceneAmbientEquatorColor = RenderSettings.ambientEquatorColor;
            _sceneAmbientGroundColor = RenderSettings.ambientGroundColor;
            RenderSettings.ambientSkyColor = PreviewAmbientColor;
            RenderSettings.ambientEquatorColor = PreviewAmbientColor;
            RenderSettings.ambientGroundColor = PreviewAmbientColor;
            if (_disableSceneFog)
            {
                _sceneFogParamZ = Shader.GetGlobalFloat(FogParamZId);
                _sceneFogParamW = Shader.GetGlobalFloat(FogParamWId);
                Shader.SetGlobalFloat(FogParamZId, 0f);
                Shader.SetGlobalFloat(FogParamWId, 1f);
            }
        }

        // PORTED_RVA: 0x53eb2f0
        private void OnEndCameraRendering(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (renderingCamera != Camera)
            {
                return;
            }
            RenderSettings.ambientSkyColor = _sceneAmbientSkyColor;
            RenderSettings.ambientEquatorColor = _sceneAmbientEquatorColor;
            RenderSettings.ambientGroundColor = _sceneAmbientGroundColor;
            if (_disableSceneFog)
            {
                Shader.SetGlobalFloat(FogParamZId, _sceneFogParamZ);
                Shader.SetGlobalFloat(FogParamWId, _sceneFogParamW);
            }
        }

        // PORTED_RVA: 0x53ead1c
        private void CaptureBaseCameraSettings()
        {
            if (_isBaseCameraSettingsCaptured)
            {
                return;
            }
            _isBaseCameraSettingsCaptured = true;
            _baseOrthographicSize = Camera.orthographicSize;
            _baseNearClipPlane = Camera.nearClipPlane;
            _baseFarClipPlane = Camera.farClipPlane;
        }

        // PORTED_RVA: 0x53ead7c
        private void ApplyPremultipliedMaterial()
        {
            if (RawImage == null || RawImage.material != RawImage.defaultMaterial)
            {
                return;
            }
            if (_premultipliedMaterial == null)
            {
                Shader shader = Shader.Find(PremultipliedShaderName);
                if (shader == null)
                {
                    return;
                }
                _premultipliedMaterial = new Material(shader);
                _premultipliedMaterial.name = "RawImageModelContainer.Premultiplied";
            }
            RawImage.material = _premultipliedMaterial;
            Color bg = Camera.backgroundColor;
            Camera.backgroundColor = new Color(bg.r * bg.a, bg.g * bg.a, bg.b * bg.a, bg.a);
        }

        // PORTED_RVA: 0x53ea58c
        private void CreateStage()
        {
            if (_stageSpace == null || _stage != null)
            {
                return;
            }
            List<Transform> targets = new List<Transform>(_stageContent.Length + 1);
            targets.AddRange(_stageContent);
            targets.Add(Camera.transform);
            _stageSlot = _texturePool.AcquireStageSlot();
            Vector3 position = _texturePool.GetStagePosition(_stageSlot);
            _stage = new PreviewStage(_stageSpace, targets, position, Camera.gameObject.layer);
        }

        // PORTED_RVA: 0x53eac74
        private void ReleaseStage()
        {
            if (_stage == null)
            {
                return;
            }
            _stage.Restore();
            _stage = null;
            if (_texturePool != null)
            {
                _texturePool.ReleaseStageSlot(_stageSlot);
            }
        }

        // PORTED_RVA: 0x53e9d20
        private void UpdatePooledTexture()
        {
            bool visible = IsVisible();
            if (visible)
            {
                if (_renderTexture == null)
                {
                    _renderTexture = _texturePool.Get();
                    Camera.targetTexture = _renderTexture;
                    RawImage.texture = _renderTexture;
                    CaptureBaseCameraSettings();
                    UpdateRenderSettings();
                }
            }
            else if (_renderTexture != null)
            {
                ReturnPooledTexture();
            }

            RawImage.enabled = _renderTexture != null;
            Camera.gameObject.SetSafeActive(visible);
        }

        // PORTED_RVA: 0x53eb3fc
        private bool IsVisible()
        {
            if (RawImage.rectTransform.lossyScale.y <= Mathf.Epsilon)
            {
                return false;
            }
            if (!_renderOnlyWhenVisible || RawImage.canvas == null)
            {
                return true;
            }
            RectTransform rootRect = (RectTransform)RawImage.canvas.rootCanvas.transform;
            Rect clipRect = rootRect.rect;
            if (_visibilityMask != null && _visibilityMask.isActiveAndEnabled)
            {
                clipRect = Intersect(clipRect, GetRectIn(rootRect, _visibilityMask.rectTransform));
            }
            Rect imageRect = GetRectIn(rootRect, RawImage.rectTransform);
            return clipRect.Overlaps(imageRect, true);
        }

        // PORTED_RVA: 0x53eb6b8
        private Rect GetRectIn(Transform space, RectTransform target)
        {
            target.GetWorldCorners(_rawImageCorners);
            Vector3 p0 = space.InverseTransformPoint(_rawImageCorners[0]);
            Vector3 p2 = space.InverseTransformPoint(_rawImageCorners[2]);
            return Rect.MinMaxRect(
                Mathf.Min(p0.x, p2.x),
                Mathf.Min(p0.y, p2.y),
                Mathf.Max(p0.x, p2.x),
                Mathf.Max(p0.y, p2.y));
        }

        // PORTED_RVA: 0x53eb7c4
        private static Rect Intersect(Rect a, Rect b)
        {
            return Rect.MinMaxRect(
                Mathf.Max(a.xMin, b.xMin),
                Mathf.Max(a.yMin, b.yMin),
                Mathf.Min(a.xMax, b.xMax),
                Mathf.Min(a.yMax, b.yMax));
        }

        // PORTED_RVA: 0x53eab3c
        private void ReturnPooledTexture()
        {
            if (_renderTexture == null)
            {
                return;
            }
            if (Camera != null)
            {
                Camera.gameObject.SetSafeActive(false);
                Camera.targetTexture = null;
            }
            if (RawImage != null)
            {
                RawImage.texture = null;
            }
            if (_texturePool != null)
            {
                _texturePool.Release(_renderTexture);
            }
            _renderTexture = null;
        }

        // PORTED_RVA: 0x53e9e78
        private void UpdateRenderSettings()
        {
            _rawImageSize = RawImage.rectTransform.rect.size;
            _canvasScaleFactor = RawImage.canvas != null ? RawImage.canvas.scaleFactor : 1f;
            if (_fitCameraToRawImage)
            {
                FitCameraToRawImage();
            }
            else
            {
                Camera.orthographicSize = Scale * _canvasScaleFactor * _baseOrthographicSize;
            }

            if (_usePooledTexture)
            {
                ApplyTextureViewport();
                return;
            }

            int width = Mathf.Max(1, Mathf.RoundToInt(RawImage.rectTransform.GetWidth() * _canvasScaleFactor));
            int height = Mathf.Max(1, Mathf.RoundToInt(RawImage.rectTransform.GetHeight() * _canvasScaleFactor));
            if (_renderTexture != null && _renderTexture.width == width && _renderTexture.height == height)
            {
                return;
            }
            if (_renderTexture != null)
            {
                Camera.targetTexture = null;
                _renderTexture.Release();
                UnityEngine.Object.Destroy(_renderTexture);
            }
            _renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
            {
                name = "RawImageModelContainer.RenderTexture",
                antiAliasing = 1,
                anisoLevel = 0,
                filterMode = FilterMode.Point
            };
            Camera.targetTexture = _renderTexture;
            RawImage.texture = _renderTexture;
        }

        // PORTED_RVA: 0x53eb984
        private void ApplyTextureViewport()
        {
            _rawImageSize = RawImage.rectTransform.rect.size;
            if (_rawImageSize.x <= 0f || _rawImageSize.y <= 0f)
            {
                return;
            }
            float aspect = _rawImageSize.x / _rawImageSize.y;
            float w = aspect >= 1f ? 1f : aspect;
            float h = aspect >= 1f ? 1f / aspect : 1f;
            Camera.rect = new Rect(0f, 0f, w, h);
            RawImage.uvRect = new Rect(0f, 0f, w, h);
        }

        // PORTED_RVA: 0x53eb888
        private void FitCameraToRawImage()
        {
            _rawImageWorldScale = RawImage.rectTransform.lossyScale.y;
            if (_rawImageWorldScale <= Mathf.Epsilon)
            {
                return;
            }
            Camera.orthographicSize = Scale * (RawImage.rectTransform.GetHeight() * 0.5f * _rawImageWorldScale);
            Camera.nearClipPlane = _rawImageWorldScale * _baseNearClipPlane;
            Camera.farClipPlane = _rawImageWorldScale * _baseFarClipPlane;
        }

        // PORTED_RVA: 0x53ea7c0
        private void SetAlpha(float alpha)
        {
            if (RawImage == null)
            {
                return;
            }
            Color color = RawImage.color;
            color.a = alpha;
            RawImage.color = color;
        }

        // PORTED_RVA: 0x53eba7c
        public RawImageModelContainer()
        {
        }
    }
}
