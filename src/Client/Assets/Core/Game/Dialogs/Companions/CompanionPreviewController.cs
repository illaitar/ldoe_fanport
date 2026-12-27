// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionPreviewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionPreviewController : IController
    {
        private const string RigKey = "prefab_CompanionPreviewRig";
        private const long UpgradeAnimationMs = 1400L;
        // PORTED_RVA: 0x530ce20
        private static readonly Vector3 HolderPosition = new Vector3(0f, 30000f, 0f);
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly VisualElement _view;
        private GameObject _holder;
        private CompanionPreviewRig _rig;
        private CompanionPreview _preview;
        private IVisualElementScheduledItem _tick;
        private IVisualElementScheduledItem _upgradeAnimationTimer;
        private Texture _shownTexture;
        private Rect _shownUv;
        private bool _isActive;
        private bool _isDragging;

        // PORTED_RVA: 0x53052d0
        public CompanionPreviewController(GameManager manager, CompanionDialogModel model, VisualElement view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x530bdd0
        // PORTED_RVA: 0x530ce74
        // PORTED_RVA: 0x530da10
        public async void Activate()
        {
            _isActive = true;
            GameObject rigPrefab = await _manager.LoadManager.GetLoader(LoaderType.Other).GetAsync<GameObject>(RigKey);
            if (!_isActive || rigPrefab == null)
            {
                return;
            }

            _holder = new GameObject("CompanionPreviewController", typeof(RectTransform), typeof(Canvas));
            _holder.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            _holder.transform.position = HolderPosition;
            _rig = Object.Instantiate(rigPrefab, _holder.transform, false).GetComponent<CompanionPreviewRig>();
            ApplySize();
            _preview = new CompanionPreview(_manager, _rig.CharacterPlacer);
            _rig.Renderer.StartRender(false, _manager.RenderTexturePool);
            _model.Changed.OnCall += ShowCompanion;
            _model.UpgradePerformed.OnCall += PlayUpgradeAnimation;
            _view.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            _view.RegisterCallback<PointerDownEvent>(OnPointerDown);
            _view.RegisterCallback<PointerUpEvent>(OnPointerUp);
            _view.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
            _tick = _view.schedule.Execute(UpdateTexture).Every(0L);
            ShowCompanion();
        }

        // PORTED_RVA: 0x530be78
        public void Deactivate()
        {
            _isActive = false;
            if (_rig == null)
            {
                return;
            }

            _tick.Pause();
            _view.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            _view.UnregisterCallback<PointerDownEvent>(OnPointerDown);
            _view.UnregisterCallback<PointerUpEvent>(OnPointerUp);
            _view.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
            _model.Changed.OnCall -= ShowCompanion;
            _model.UpgradePerformed.OnCall -= PlayUpgradeAnimation;
            StopUpgradeAnimation();
            StopDragging();
            _view.style.backgroundImage = new StyleBackground(StyleKeyword.Null);
            _shownTexture = null;
            _preview.Hide();
            _rig.Renderer.InterruptRender();
            Object.Destroy(_holder);
            _holder = null;
            _rig = null;
            _preview = null;
        }

        // PORTED_RVA: 0x530c464
        private void ShowCompanion()
        {
            _preview.Show(_model.CompanionId, _manager.GameSceneManager.CurrentScene?.SceneController);
        }

        // PORTED_RVA: 0x530c4ac
        private void PlayUpgradeAnimation()
        {
            if (_upgradeAnimationTimer != null)
            {
                return;
            }

            _preview.PlayUpgradeAnimation();
            _upgradeAnimationTimer = _view.schedule.Execute(StopUpgradeAnimation).StartingIn(UpgradeAnimationMs);
        }

        // PORTED_RVA: 0x530c364
        private void StopUpgradeAnimation()
        {
            _upgradeAnimationTimer?.Pause();
            _upgradeAnimationTimer = null;
            _preview.StopUpgradeAnimation();
        }

        // PORTED_RVA: 0x530c668
        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            ApplySize();
        }

        // PORTED_RVA: 0x530c66c
        private void ApplySize()
        {
            Rect layout = _view.layout;
            if (float.IsNaN(layout.width) || float.IsInfinity(layout.width) || float.IsNaN(layout.height) || float.IsInfinity(layout.height) || layout.width <= 0f || layout.height <= 0f)
            {
                return;
            }

            Vector2 size = new Vector2(layout.width, layout.height);
            ((RectTransform)_holder.transform).sizeDelta = size;
            ((RectTransform)_rig.transform).sizeDelta = size;
        }

        // PORTED_RVA: 0x530c7a4
        private void UpdateTexture()
        {
            RawImage rawImage = _rig?.Renderer?.RawImage;
            if (rawImage == null)
            {
                return;
            }

            Texture texture = rawImage.texture;
            Rect uvRect = rawImage.uvRect;
            if (texture == _shownTexture && uvRect == _shownUv)
            {
                return;
            }

            _shownTexture = texture;
            _shownUv = uvRect;
            if (texture is RenderTexture renderTexture)
            {
                _view.style.backgroundImage = Background.FromRenderTexture(renderTexture);
                _view.style.backgroundSize = new BackgroundSize(Length.Percent(100f / _shownUv.width), Length.Percent(100f / _shownUv.height));
                _view.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left);
                _view.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Bottom);
                return;
            }

            _view.style.backgroundImage = new StyleBackground(StyleKeyword.Null);
        }

        // PORTED_RVA: 0x530cd28
        private void OnPointerDown(PointerDownEvent evt)
        {
            if (_isDragging)
            {
                return;
            }

            _isDragging = true;
            _view.CapturePointer(evt.pointerId);
            _rig.Rotator.OnPointerDown(null);
        }

        // PORTED_RVA: 0x530cdb0
        private void OnPointerUp(PointerUpEvent evt)
        {
            if (_view.HasPointerCapture(evt.pointerId))
            {
                _view.ReleasePointer(evt.pointerId);
            }

            StopDragging();
        }

        // PORTED_RVA: 0x530ce1c
        private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
        {
            StopDragging();
        }

        // PORTED_RVA: 0x530c428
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
