// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterStatus.StunStatusChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.CharacterStatus
{
    public class StunStatusChecker
    {
        private global::Assets.Core.Models.State.IState _stun;
        private global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.Character.CharacterController _controller;
        private global::Assets.Core.Models.Users.LocationModel _currentLocation;

        // PORTED_RVA: 0x4bdf6a8
        public StunStatusChecker(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Character.CharacterController controller)
        {
            _manager = manager;
            _controller = controller;
            _stun = _controller.Model.States["stun"];
        }

        // PORTED_RVA: 0x4bdf7c8
        public void Init()
        {
            _stun.Changed += StunOnChanged;
            _currentLocation = _manager.LocationsManager.Current;
        }

        // PORTED_RVA: 0x4bdf8d8
        private void StunOnChanged(global::Assets.Core.Models.State.IState state)
        {
            if (!state.Activated)
            {
                return;
            }

            if (_controller.Model.DragBox.IsEmpty())
            {
                return;
            }

            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = _controller.Model.DragBox.InventoryParts[0].Cells[0];
            global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView view = _manager.References.DragBoxObjectViews[cell.Stack.Id];
            global::UnityEngine.Vector3 rotation = _controller.Model.Rotation;
            global::UnityEngine.Vector3 position = _controller.Model.Position;
            global::UnityEngine.Vector3 offset = _controller.CheckDragBoxDrop()
                ? _controller.CharacterContainer.Transfrom.rotation * global::UnityEngine.Vector3.forward * 0.74f
                : global::UnityEngine.Vector3.zero;
            _controller.Model.DragBoxDrop(
                _manager.Player,
                _currentLocation,
                position + offset,
                rotation + new global::UnityEngine.Vector3(0f, -180f, 0f));
            _manager.SoundManager.PlaySound(view.DropSound);
        }

        // PORTED_RVA: 0x4bdfe90
        public void Dispose()
        {
            if (_stun != null)
            {
                _stun.Changed -= StunOnChanged;
            }

            _stun = null;
            _currentLocation = null;
        }
    }
}
