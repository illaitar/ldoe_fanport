// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapPointer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components;
using Assets.Core.Models.Characters;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public class MiniMapPointer : IMiniMapPointer
    {
        private MiniMapPointerContainer _container;
        private readonly MapRadiusComponentController _controller;
        private CharacterModel _player;
        private Transform _targetObject;
        private float _pointerEnableDistance;

        // PORTED_RVA: 0x4cd3390
        public string Id { get; }

        // PORTED_RVA: 0x4cd3398
        // PORTED_RVA: 0x4cd33a0
        public bool IsDisposed { get; private set; }

        // PORTED_RVA: 0x4cd33a8
        public MiniMapPointer(MapRadiusComponentController controller, CharacterModel player, Transform targetObject, MiniMapPointerContainer container)
        {
            _controller = controller;
            Id = _controller.MapRadiusComponentDescription.Id;
            _player = player;
            _targetObject = targetObject;
            _pointerEnableDistance = _controller.MapRadiusComponentDescription.PointerEnableDistance;
            _container = container;
            IsDisposed = false;
            _container.SetPointerState(_controller.MapRadiusComponentDescription.State);
            _controller.UpdateVisibleEvent += ControllerOnUpdateVisibleEvent;
            _controller.OnDestroyEvent += ControllerOnDestroyEvent;
        }

        // PORTED_RVA: 0x4cd3578
        public void UpdateMiniMapPointer()
        {
            if (!_controller.IsActive)
            {
                _container.SetActivePointer(false);
                return;
            }

            Vector3 diff = _targetObject.position - _player.Position;
            float distance = diff.magnitude;
            if (distance > _pointerEnableDistance)
            {
                _container.SetActivePointer(true);
                Vector3 dir = diff.normalized;
                _container.SetPointerRotation(new Vector2(dir.x, dir.z));
            }
            else
            {
                _container.SetActivePointer(false);
            }
        }

        // PORTED_RVA: 0x4cd389c
        private void ControllerOnUpdateVisibleEvent(object sender, EventArgs e)
        {
            _container.SetActivePointer(_controller.IsActive);
        }

        // PORTED_RVA: 0x4cd38c8
        private void ControllerOnDestroyEvent(object sender, EventArgs e)
        {
            Dispose();
        }

        // PORTED_RVA: 0x4cd38cc
        public void Dispose()
        {
            _controller.UpdateVisibleEvent -= ControllerOnUpdateVisibleEvent;
            _controller.OnDestroyEvent -= ControllerOnDestroyEvent;
            IsDisposed = true;
            Object.Destroy(_container.gameObject);
        }
    }
}
