// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapLocationObjectPointer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public sealed class MiniMapLocationObjectPointer : IMiniMapPointer, IOrderedMiniMapPointer, ISmoothMiniMapPointer
    {
        private readonly CharacterModel _player;
        private readonly MiniMapPointerComponentController _controller;
        private readonly Transform _targetObject;
        private readonly MiniMapDragBoxPointerContainer _container;
        private readonly MiniMapPointOfInterestAreaContainer _areaContainer;
        private readonly GameManager _manager;
        private readonly IMiniMapPointerStrategy _strategy;
        private readonly bool _canShowArea;
        private Vector3 _pointerWorldPosition;

        // PORTED_RVA: 0x4cd1cc8
        public string Id => _controller.Id;

        // PORTED_RVA: 0x4cd1ce0
        // PORTED_RVA: 0x4cd1ce8
        public bool IsDisposed { get; private set; }

        // PORTED_RVA: 0x4cd1cf0
        public Vector3 PointerWorldPosition => _pointerWorldPosition;

        // PORTED_RVA: 0x4cd1cfc
        public MiniMapLocationObjectPointer(CharacterModel player, MiniMapPointerComponentController controller, Transform targetObject, MiniMapDragBoxPointerContainer container, MiniMapPointOfInterestAreaContainer areaContainer, GameManager manager, IMiniMapPointerStrategy strategy)
        {
            _player = player;
            _controller = controller;
            _targetObject = targetObject;
            _container = container;
            _areaContainer = areaContainer;
            _manager = manager;
            _strategy = strategy;
            _canShowArea = _controller.CanBeArea && _controller.AreaRadius > 0f && _areaContainer != null;
            _pointerWorldPosition = _controller.GetPointerWorldPosition(_targetObject);
            _container.SetRarity(_controller.Rarity);
            UpdatePointerState(false);
            InitArea();
            UpdateIcon();
            _controller.ActiveIconChanged += OnActiveIconChanged;
            _controller.ExploredChanged += OnExploredChanged;
            _controller.VisibilityChanged += OnVisibilityChanged;
            _controller.Destroyed += OnControllerDestroyed;
        }

        // PORTED_RVA: 0x4cd20e0
        private void InitArea()
        {
            if (!_canShowArea)
            {
                return;
            }

            float areaRadius = _controller.AreaRadius;
            _areaContainer.SetSize(areaRadius + areaRadius);
            _areaContainer.SetPosition(_pointerWorldPosition);
            _areaContainer.SetType(MiniMapPointOfInterestPointerContainer.StateType.Transport);
            _areaContainer.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cd224c
        public void UpdateMiniMapPointer()
        {
            if (IsDisposed || _targetObject == null)
            {
                return;
            }

            if (!CanBeShown())
            {
                _container.gameObject.SetSafeActive(false);
                SetAreaVisible(false);
                return;
            }

            UpdatePointerTransform(out bool isPointerCenterVisible, out bool isAreaBoundaryVisible);
            bool exploredCondition = _canShowArea ? isAreaBoundaryVisible : isPointerCenterVisible;
            if (exploredCondition && _strategy.IsExploredOnApproach && !_controller.IsExplored)
            {
                _controller.MarkAsExplored();
            }

            bool showArea = isAreaBoundaryVisible && _controller.IsExplored;
            SetAreaVisible(showArea, _pointerWorldPosition);

            MiniMapPointerViewState viewState = _strategy.GetViewState(_controller.IsExplored, isPointerCenterVisible);
            _container.gameObject.SetSafeActive((isPointerCenterVisible || !showArea) && viewState != MiniMapPointerViewState.Hidden);
            _container.SetViewState(viewState);
        }

        // PORTED_RVA: 0x4cd27b0
        public void UpdateMiniMapPointerTransform()
        {
            if (!IsDisposed && _targetObject != null && _container.gameObject.activeSelf && CanBeShown())
            {
                UpdatePointerTransform(out _, out _);
            }
        }

        // PORTED_RVA: 0x4cd2510
        private bool CanBeShown()
        {
            if (!_controller.IsVisibleByRequirement)
            {
                return false;
            }

            if (_strategy.IsIconRequired)
            {
                return !string.IsNullOrEmpty(_controller.ActiveIcon);
            }

            return true;
        }

        // PORTED_RVA: 0x4cd262c
        private void UpdatePointerTransform(out bool isPointerCenterVisible, out bool isAreaBoundaryVisible)
        {
            _pointerWorldPosition = _controller.GetPointerWorldPosition(_targetObject);
            Vector3 playerPosition = _player.Position;
            Vector2 direction = new Vector2(_pointerWorldPosition.x - playerPosition.x, _pointerWorldPosition.z - playerPosition.z);
            _container.SetPointerRotation(direction);
            float worldDistance = direction.magnitude;
            float minimapDistance = worldDistance * GetMinimapScale();
            isPointerCenterVisible = minimapDistance < _container.EdgeRadius;
            isAreaBoundaryVisible = IsAreaBoundaryVisible(worldDistance);
            _container.SetPointerDistance(Mathf.Min(minimapDistance, _container.EdgeRadius));
        }

        // PORTED_RVA: 0x4cd25f0
        private void SetAreaVisible(bool value)
        {
            if (_canShowArea)
            {
                _areaContainer.gameObject.SetSafeActive(value);
            }
        }

        // PORTED_RVA: 0x4cd274c
        private void SetAreaVisible(bool value, Vector3 pointerWorldPosition)
        {
            if (_canShowArea)
            {
                _areaContainer.SetPosition(pointerWorldPosition);
                _areaContainer.gameObject.SetSafeActive(value);
            }
        }

        // PORTED_RVA: 0x4cd2868
        private float GetMinimapScale()
        {
            return _container.MinimapRadius / _container.DistanceOffset;
        }

        // PORTED_RVA: 0x4cd2898
        private bool IsAreaBoundaryVisible(float distanceToAreaCenter)
        {
            if (!_canShowArea)
            {
                return false;
            }

            return Mathf.Abs(distanceToAreaCenter - _controller.AreaRadius) <= _container.DistanceOffset;
        }

        // PORTED_RVA: 0x4cd28f0
        private void OnActiveIconChanged(MiniMapPointerComponentController controller)
        {
            UpdateIcon();
        }

        // PORTED_RVA: 0x4cd28f4
        public void SetSiblingOrder(int index)
        {
            _container.transform.SetSiblingIndex(index);
        }

        // PORTED_RVA: 0x4cd2924
        private void OnExploredChanged(MiniMapPointerComponentController controller)
        {
            UpdatePointerState(false);
        }

        // PORTED_RVA: 0x4cd292c
        private void OnVisibilityChanged(MiniMapPointerComponentController controller)
        {
            UpdateMiniMapPointer();
        }

        // PORTED_RVA: 0x4cd2930
        private void OnControllerDestroyed(MiniMapPointerComponentController controller)
        {
            Dispose();
        }

        // PORTED_RVA: 0x4cd218c
        private void UpdateIcon()
        {
            string activeIcon = _controller.ActiveIcon;
            if (!string.IsNullOrEmpty(activeIcon))
            {
                _container.SetIcon(_manager.LoadManager.GetSprite(activeIcon));
            }

            UpdateMiniMapPointer();
        }

        // PORTED_RVA: 0x4cd1fe8
        private void UpdatePointerState(bool isPointerCenterVisible)
        {
            MiniMapPointerViewState viewState = _strategy.GetViewState(_controller.IsExplored, isPointerCenterVisible);
            _container.SetViewState(viewState);
        }

        // PORTED_RVA: 0x4cd2934
        public void Dispose()
        {
            if (IsDisposed)
            {
                return;
            }

            IsDisposed = true;
            _controller.ActiveIconChanged -= OnActiveIconChanged;
            _controller.ExploredChanged -= OnExploredChanged;
            _controller.VisibilityChanged -= OnVisibilityChanged;
            _controller.Destroyed -= OnControllerDestroyed;
            Object.Destroy(_container.gameObject);
            if (_areaContainer != null)
            {
                Object.Destroy(_areaContainer.gameObject);
            }
        }
    }
}
