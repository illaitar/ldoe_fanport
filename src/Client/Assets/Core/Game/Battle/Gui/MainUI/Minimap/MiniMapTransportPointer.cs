// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapTransportPointer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public class MiniMapTransportPointer : BaseCoreController, IMiniMapPointer
    {
        private TransportModel _model;
        private readonly CharacterModel _playerCharacter;
        private readonly EntityContext _context;
        private readonly MiniMapTransportPointerContainer _container;

        // PORTED_RVA: 0x4cd39fc
        public string Id => _model.TransportDescription.Id;

        // PORTED_RVA: 0x4cd3a20
        // PORTED_RVA: 0x4cd3a28
        public bool IsDisposed { get; private set; }

        // PORTED_RVA: 0x4cd3a30
        // PORTED_RVA: 0x4cd3a3c
        public Vector3 PointerWorldPosition { get; private set; }

        // PORTED_RVA: 0x4cd3a48
        public MiniMapTransportPointer(CharacterModel playerCharacter, TransportModel model, MiniMapTransportPointerContainer container)
        {
            _playerCharacter = playerCharacter;
            _context = _playerCharacter.Context;
            _model = model;
            _container = container;
            IsDisposed = false;
            Activate();
        }

        // PORTED_RVA: 0x4cd3ad8
        protected override void OnActivate()
        {
            UpdateIcon();
            if (_model.Driver == _playerCharacter)
            {
                _container.gameObject.SetActive(false);
            }
            else
            {
                UpdateMiniMapPointer();
            }

            _context.Player.Transport.CurrentTransportChanged += OnCurrentTransportChanged;
        }

        // PORTED_RVA: 0x4cd3bc0
        private void UpdateIcon()
        {
            TransportView view = _context.References.TransportViews[_model.TransportDescription.Id];
            Sprite sprite = _context.LoadManager.GetSprite(view.GlobalMapPointer);
            _container.SetSprite(sprite);
        }

        // PORTED_RVA: 0x4cd3c74
        public void UpdateMiniMapPointer()
        {
            if (string.IsNullOrEmpty(_context.Player.Transport.Current))
            {
                return;
            }

            PointerWorldPosition = _model.Position;
            Vector3 diff = PointerWorldPosition - _playerCharacter.Position;
            Vector3 normalized = diff.normalized;
            Vector2 dir = new Vector2(normalized.x, normalized.z);

            if (diff.sqrMagnitude < _container.Radius * _container.Radius)
            {
                _container.gameObject.SetSafeActive(false);
                return;
            }

            _container.gameObject.SetSafeActive(true);
            _container.SetPointerRotation(dir);
        }

        // PORTED_RVA: 0x4cd3fb4
        private void OnCurrentTransportChanged()
        {
            if (string.IsNullOrEmpty(_context.Player.Transport.Current))
            {
                _container.gameObject.SetSafeActive(false);
                return;
            }

            _container.gameObject.SetSafeActive(true);
            _model = _context.Player.Transport.Get<TransportModel>(_context.Player.Transport.Current);
            UpdateIcon();
        }

        // PORTED_RVA: 0x4cd40c4
        protected override void OnDeactivate()
        {
            if (IsDisposed)
            {
                return;
            }

            _context.Player.Transport.CurrentTransportChanged -= OnCurrentTransportChanged;
            IsDisposed = true;
            Object.Destroy(_container.gameObject);
        }

        // PORTED_RVA: 0x4cd41c4
        public void Dispose()
        {
            Deactivate();
        }
    }
}
