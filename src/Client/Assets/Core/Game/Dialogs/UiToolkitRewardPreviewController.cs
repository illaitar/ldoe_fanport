// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitRewardPreviewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Shop.Constructor;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.UI.Common.Preview;
using Assets.Core.UI.Common.RawImageModel;
using Client.UI.Common.Preview.RewardPreviewViewDescription;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class UiToolkitRewardPreviewController : IController
    {
        private const string StackImageClass = "preview-image--stack";
        private readonly GameManager _manager;
        private readonly string _rigKey;
        private readonly VisualElement _rigElement;
        private readonly VisualElement _textureElement;
        private readonly VisualElement _imageRoot;
        private readonly VisualElement _imageElement;
        private readonly Label _amountLabel;
        private readonly SingleRewardInfo _rewardInfo;
        private readonly IDictionary<string, string> _rewardsImages;
        private readonly string _settingsId;
        private readonly bool _usePopUpParams;
        private readonly VisualElement _rotationArea;
        private readonly VisualElement _viewport;
        private readonly Action<int> _rewardStateChanged;
        private readonly Func<int, float> _stateScale;
        private readonly Func<int, UiToolkitPreviewPosition> _statePosition;
        private readonly UiToolkitPreviewRigPool _rigPool;
        private readonly VisualElement _loadingElement;
        private readonly List<ValueTuple<BundleLoader, string>> _preloaded = new List<ValueTuple<BundleLoader, string>>();
        private GameObject _rigPrefab;
        private UiToolkitPreviewRig _rig;
        private IVisualElementScheduledItem _tick;
        private IVisualElementScheduledItem _loadingSpin;
        private Texture _shownTexture;
        private Rect _shownUv;
        private bool _isActive;
        private bool _isRendering;
        private bool _isDragging;
        private bool _isPreloading;
        private bool _isPreloaded;

        // PORTED_RVA: 0x4d48554
        private string RewardKey => GetRewardKey(_settingsId, _usePopUpParams, _rewardInfo.Id);

        // PORTED_RVA: 0x4d48574
        private RawImageModelContainer ModelRenderer => _rig != null ? _rig.ModelRenderer : null;

        // PORTED_RVA: 0x4d482dc
        public UiToolkitRewardPreviewController(
            GameManager manager,
            string rigKey,
            VisualElement rigElement,
            VisualElement textureElement,
            VisualElement imageRoot,
            VisualElement imageElement,
            Label amountLabel,
            SingleRewardInfo rewardInfo,
            IDictionary<string, string> rewardsImages,
            string settingsId,
            bool usePopUpParams = false,
            VisualElement rotationArea = null,
            VisualElement viewport = null,
            Action<int> rewardStateChanged = null,
            Func<int, float> stateScale = null,
            UiToolkitPreviewRigPool rigPool = null,
            VisualElement loadingElement = null,
            Func<int, UiToolkitPreviewPosition> statePosition = null)
        {
            _manager = manager;
            _rigKey = rigKey;
            _rigElement = rigElement;
            _textureElement = textureElement;
            _imageRoot = imageRoot;
            _imageElement = imageElement;
            _amountLabel = amountLabel;
            _rewardInfo = rewardInfo;
            _rewardsImages = rewardsImages;
            _settingsId = settingsId;
            _usePopUpParams = usePopUpParams;
            _rotationArea = rotationArea;
            _viewport = viewport;
            _rewardStateChanged = rewardStateChanged;
            _stateScale = stateScale;
            _rigPool = rigPool;
            _loadingElement = loadingElement;
            _statePosition = statePosition;
        }

        // PORTED_RVA: 0x4d484c4
        public static string GetRewardKey(string settingsId, bool usePopUpParams, string rewardId)
        {
            return string.Format("{0}/{1}/{2}", settingsId, usePopUpParams, rewardId);
        }

        // PORTED_RVA: 0x4d4858c
        // PORTED_RVA: 0x4d4a0f0
        public async void Activate()
        {
            _isActive = true;
            UiToolkitViewUtils.SetDisplayed(_textureElement, false);
            ShowLoading(true);
            GameObject prefab = await _manager.LoadManager.GetLoader(LoaderType.Other).GetAsync<GameObject>(_rigKey);
            if (!_isActive)
            {
                return;
            }

            if (prefab == null)
            {
                ShowLoading(false);
                return;
            }

            PreviewRewardView view = prefab.GetComponent<PreviewRewardView>();
            if (!PreviewRewardController.Needs3dPreview(_manager, view, _rewardInfo, _settingsId, ShopConstructorItemType.Sprite))
            {
                (string spriteId, string amount) = PreviewRewardController.GetImage(view, _rewardInfo, _rewardsImages);
                Sprite sprite = await _manager.LoadManager.GetSpriteAsync(spriteId);
                if (_isActive)
                {
                    ShowImage(sprite, amount);
                }

                return;
            }

            _rigPrefab = prefab;
            _rigElement.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            if (_rotationArea != null)
            {
                _rotationArea.RegisterCallback<PointerDownEvent>(OnPointerDown);
                _rotationArea.RegisterCallback<PointerUpEvent>(OnPointerUp);
                _rotationArea.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
            }

            if (!TryTakeBuilt())
            {
                TryBuild();
            }

            _tick = _textureElement.schedule.Execute(Tick).Every(0L);
        }

        // PORTED_RVA: 0x4d48630
        public void Deactivate()
        {
            _isActive = false;
            ShowLoading(false);
            if (_rigElement != null)
            {
                _rigElement.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            }

            if (_rotationArea != null)
            {
                _rotationArea.UnregisterCallback<PointerDownEvent>(OnPointerDown);
                _rotationArea.UnregisterCallback<PointerUpEvent>(OnPointerUp);
                _rotationArea.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
            }

            StopDragging();
            if (_tick != null)
            {
                _tick.Pause();
            }

            _tick = null;
            if (_rig != null)
            {
                _rig.SetActive(false);
                if (_rigPool != null)
                {
                    _rigPool.Return(_rigKey, _rig);
                }
                else
                {
                    _rig.Destroy();
                }

                _rig = null;
            }

            _rigPrefab = null;
            _isRendering = false;
            UpdateTexture();
            UiToolkitViewUtils.SetDisplayed(_textureElement, false);
            if (!_isPreloading)
            {
                ReleasePreload();
            }
        }

        // PORTED_RVA: 0x4d48e48
        private bool TryTakeBuilt()
        {
            if (_rigPool == null)
            {
                return false;
            }

            UiToolkitPreviewRig rig = _rigPool.TakeBuilt(_rigKey, RewardKey);
            if (rig == null)
            {
                return false;
            }

            _rig = rig;
            ShowLoading(false);
            ShowRig(false);
            return true;
        }

        // PORTED_RVA: 0x4d49078
        private bool TryBuild()
        {
            if (_rig != null)
            {
                return true;
            }

            if (_rigPrefab == null)
            {
                return false;
            }

            if (!IsInViewport(_rigElement))
            {
                if (_rigPool != null && !_rigPool.HasModel(_rigKey, RewardKey))
                {
                    if (!_isPreloaded && !_isPreloading)
                    {
                        Preload();
                    }

                    if (_isPreloading)
                    {
                        return false;
                    }

                    if (_rigPool.IdleDistance != null && _rigPool.IdleDistance(RewardKey) >= _rigPool.GetFarthestIdleDistance())
                    {
                        return false;
                    }
                }
            }

            if (_rigPool != null && !_rigPool.TryTakeBuildFrame())
            {
                return false;
            }

            _rig = _rigPool?.TakeFree(_rigKey) ?? new UiToolkitPreviewRig(_rigPrefab);
            _rig.Build(_manager, _rewardInfo, _rewardsImages, _settingsId, _usePopUpParams, RewardKey);
            _rigPool?.MarkInUse(RewardKey);
            ReleasePreload();
            ShowLoading(false);
            ShowRig(false);
            return true;
        }

        // PORTED_RVA: 0x4d49354
        // PORTED_RVA: 0x4d4abb4
        private async void Preload()
        {
            _isPreloading = true;
            if (_rewardInfo.PreviewDescription3D is IPreloadableRewardPreview preloadable)
            {
                foreach ((LoaderType loaderType, string assetId) in preloadable.GetPreloadAssets(_manager, _usePopUpParams))
                {
                    BundleLoader loader = _manager.LoadManager.GetLoader(loaderType);
                    ValueTuple<BundleLoader, string> entry = new ValueTuple<BundleLoader, string>(loader, assetId);
                    _preloaded.Add(entry);
                    UnityEngine.Object asset = await loader.GetAsync<UnityEngine.Object>(assetId);
                    if (asset == null)
                    {
                        _preloaded.Remove(entry);
                    }

                    if (!_isActive)
                    {
                        break;
                    }
                }
            }

            _isPreloading = false;
            if (_isActive)
            {
                _isPreloaded = true;
            }
            else
            {
                ReleasePreload();
            }
        }

        // PORTED_RVA: 0x4d48cd0
        private void ReleasePreload()
        {
            for (int i = 0; i < _preloaded.Count; i++)
            {
                ValueTuple<BundleLoader, string> entry = _preloaded[i];
                if (entry.Item1 != null)
                {
                    entry.Item1.ReleaseAsset(entry.Item2);
                }
            }

            _preloaded.Clear();
            _isPreloaded = false;
        }

        // PORTED_RVA: 0x4d48ed0
        private void ShowRig(bool isRendering)
        {
            _rewardStateChanged?.Invoke(_rig.RewardState);
            if (_stateScale != null && _rig.Is3d)
            {
                _rig.PreviewRoot.localScale = _rig.BaseScale * _stateScale(_rig.RewardState);
            }

            if (_statePosition != null && _rig.Is3d)
            {
                _rig.SetPreviewPosition(_statePosition(_rig.RewardState));
            }

            ApplySize();
            _isRendering = isRendering;
            _rig.SetActive(isRendering);
            UpdateTexture();
            UiToolkitViewUtils.SetDisplayed(_textureElement, true);
        }

        // PORTED_RVA: 0x4d495f4
        private void ShowImage(Sprite sprite, string amount)
        {
            ShowLoading(false);
            if (_imageRoot == null || _imageElement == null)
            {
                return;
            }

            if (sprite == null)
            {
                UiToolkitViewUtils.SetDisplayed(_imageRoot, false);
                return;
            }

            UiToolkitViewUtils.SetDisplayed(_imageRoot, true);
            _imageElement.style.backgroundImage = new StyleBackground(sprite);
            _imageElement.EnableInClassList(StackImageClass, _rewardInfo.InventoryStack != null);
            UiToolkitViewUtils.SetText(_amountLabel, amount);
        }

        // PORTED_RVA: 0x4d48a54
        private void ShowLoading(bool isShown)
        {
            if (_loadingElement == null)
            {
                return;
            }

            UiToolkitViewUtils.SetDisplayed(_loadingElement, isShown);
            if (isShown)
            {
                if (_loadingSpin == null)
                {
                    _loadingSpin = _loadingElement.schedule.Execute(SpinLoading).Every(0L);
                }

                return;
            }

            if (_loadingSpin != null)
            {
                _loadingSpin.Pause();
            }

            _loadingSpin = null;
            _loadingElement.style.rotate = new StyleRotate(StyleKeyword.Null);
        }

        // PORTED_RVA: 0x4d49820
        private void SpinLoading()
        {
            if (_loadingElement != null)
            {
                _loadingElement.style.rotate = new Rotate(new Angle(Time.unscaledTime % 1f * 360f, AngleUnit.Degree));
            }
        }

        // PORTED_RVA: 0x4d49970
        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            ApplySize();
        }

        // PORTED_RVA: 0x4d493fc
        private void ApplySize()
        {
            if (_rig == null || _rigElement == null)
            {
                return;
            }

            Rect rect = _rigElement.contentRect;
            if (float.IsNaN(rect.width) || float.IsNaN(rect.height) || rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }

            _rig.SetSize(new Vector2(rect.width, rect.height));
        }

        // PORTED_RVA: 0x4d49974
        private void Tick()
        {
            if (_rig == null)
            {
                if (!TryBuild())
                {
                    return;
                }
            }

            UpdateVisibility();
            if (_isRendering)
            {
                UpdateTexture();
            }
        }

        // PORTED_RVA: 0x4d491fc
        private bool IsInViewport(VisualElement element)
        {
            if (element == null || element.panel == null || !element.visible)
            {
                return false;
            }

            Rect bound = element.worldBound;
            if (bound.width <= 0f || bound.height <= 0f)
            {
                return false;
            }

            if (_viewport == null)
            {
                return true;
            }

            Rect viewportBound = _viewport.worldBound;
            return bound.Overlaps(viewportBound);
        }

        // PORTED_RVA: 0x4d499cc
        private void UpdateVisibility()
        {
            if (_rig == null)
            {
                return;
            }

            bool isVisible = IsInViewport(_textureElement);
            if (isVisible == _isRendering)
            {
                return;
            }

            _isRendering = isVisible;
            _rig.SetActive(isVisible);
            if (!isVisible)
            {
                StopDragging();
            }

            UpdateTexture();
        }

        // PORTED_RVA: 0x4d49a54
        private void UpdateTexture()
        {
            RawImageModelContainer modelRenderer = ModelRenderer;
            if (modelRenderer == null)
            {
                return;
            }

            RawImage rawImage = modelRenderer.RawImage;
            if (rawImage == null)
            {
                return;
            }

            Texture texture = _isRendering ? rawImage.texture : null;
            Rect uvRect = rawImage.uvRect;
            if (texture == _shownTexture && uvRect == _shownUv)
            {
                return;
            }

            _shownTexture = texture;
            _shownUv = uvRect;
            if (texture is RenderTexture renderTexture)
            {
                _textureElement.style.backgroundImage = Background.FromRenderTexture(renderTexture);
                _textureElement.style.backgroundSize = new BackgroundSize(Length.Percent(100f / uvRect.width), Length.Percent(100f / uvRect.height));
                _textureElement.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left);
                _textureElement.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Bottom);
                return;
            }

            _textureElement.style.backgroundImage = new StyleBackground(StyleKeyword.Null);
        }

        // PORTED_RVA: 0x4d49fe4
        private void OnPointerDown(PointerDownEvent evt)
        {
            if (_isDragging || _rig == null || !_rig.Is3d)
            {
                return;
            }

            _isDragging = true;
            _rotationArea.CapturePointer(evt.pointerId);
            _rig.Rotator.OnPointerDown(null);
        }

        // PORTED_RVA: 0x4d4a080
        private void OnPointerUp(PointerUpEvent evt)
        {
            if (_rotationArea.HasPointerCapture(evt.pointerId))
            {
                _rotationArea.ReleasePointer(evt.pointerId);
            }

            StopDragging();
        }

        // PORTED_RVA: 0x4d4a0ec
        private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
        {
            StopDragging();
        }

        // PORTED_RVA: 0x4d48c8c
        private void StopDragging()
        {
            if (!_isDragging)
            {
                return;
            }

            _isDragging = false;
            _rig.Rotator.OnPointerUp(null);
        }
    }
}
