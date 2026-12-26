// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapDragBoxPointer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.DragBoxObjects.Views;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public sealed class MiniMapDragBoxPointer : BaseCoreController, IMiniMapPointer, IOrderedMiniMapPointer, ISmoothMiniMapPointer
    {
        private readonly DragBoxObjectModel _model;
        private readonly CharacterModel _player;
        private readonly MiniMapDragBoxPointerContainer _container;
        private readonly IMiniMapPointerStrategy _strategy;

        // PORTED_RVA: 0x4cd11f0
        public string Id => _model.UId;

        // PORTED_RVA: 0x4cd1208
        // PORTED_RVA: 0x4cd1210
        public bool IsDisposed { get; private set; }

        // PORTED_RVA: 0x4cd1218
        public Vector3 PointerWorldPosition => _model.Position;

        // PORTED_RVA: 0x4cd1234
        public MiniMapDragBoxPointer(CharacterModel player, DragBoxObjectModel model, MiniMapDragBoxPointerContainer container, GameManager manager, IMiniMapPointerStrategy strategy)
        {
            _player = player;
            _model = model;
            _container = container;
            _strategy = strategy;
            IsDisposed = false;

            DragBoxObjectView view = manager.References.DragBoxObjectViews[_model.Id];
            if (!string.IsNullOrEmpty(view.LidIcon))
            {
                _container.SetIcon(manager.LoadManager.GetSprite(view.LidIcon));
            }

            _container.SetRarity(view.Rarity);
            _model.Changed += OnDragBoxChanged;
            Activate();
        }

        // PORTED_RVA: 0x4cd14ec
        protected override void OnActivate()
        {
            UpdateMiniMapPointer();
        }

        // PORTED_RVA: 0x4cd16c4
        protected override void OnDeactivate()
        {
            if (IsDisposed)
            {
                return;
            }

            IsDisposed = true;
            _model.Changed -= OnDragBoxChanged;
            Object.Destroy(_container.gameObject);
        }

        // PORTED_RVA: 0x4cd14f0
        public void UpdateMiniMapPointer()
        {
            if (IsDisposed)
            {
                return;
            }

            UpdatePointerTransform(out float minimapDistance);
            bool isPointerCenterVisible = minimapDistance < _container.EdgeRadius;
            if (isPointerCenterVisible && _strategy.IsExploredOnApproach && !_model.IsMinimapPointerExplored)
            {
                MarkAsExplored();
            }

            MiniMapPointerViewState viewState = _strategy.GetViewState(_model.IsMinimapPointerExplored, isPointerCenterVisible);
            _container.gameObject.SetSafeActive(viewState != MiniMapPointerViewState.Hidden);
            _container.SetViewState(viewState);
        }

        // PORTED_RVA: 0x4cd18c0
        public void UpdateMiniMapPointerTransform()
        {
            if (!IsDisposed && _container.gameObject.activeSelf)
            {
                UpdatePointerTransform(out _);
            }
        }

        // PORTED_RVA: 0x4cd17b0
        private void UpdatePointerTransform(out float minimapDistance)
        {
            Vector3 modelPosition = _model.Position;
            Vector3 playerPosition = _player.Position;
            Vector2 direction = new Vector2(modelPosition.x - playerPosition.x, modelPosition.z - playerPosition.z);
            _container.SetPointerRotation(direction);
            minimapDistance = direction.magnitude * GetMinimapScale();
            _container.SetPointerDistance(Mathf.Min(minimapDistance, _container.EdgeRadius));
        }

        // PORTED_RVA: 0x4cd1a88
        public void SetSiblingOrder(int index)
        {
            _container.transform.SetSiblingIndex(index);
        }

        // PORTED_RVA: 0x4cd1888
        public void MarkAsExplored()
        {
            if (!IsDisposed)
            {
                _model.MarkMinimapPointerAsExplored();
            }
        }

        // PORTED_RVA: 0x4cd1a04
        private float GetMinimapScale()
        {
            return _container.MinimapRadius / _container.DistanceOffset;
        }

        // PORTED_RVA: 0x4cd1b58
        private void OnDragBoxChanged(DragBoxObjectModel dragBox)
        {
            if (dragBox.Taken || dragBox.Broken)
            {
                Deactivate();
            }
        }

        // PORTED_RVA: 0x4cd1bb0
        public void Dispose()
        {
            Deactivate();
        }
    }
}
