// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public class BoxSlotController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        public global::Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private bool _isSelf;
        private global::Assets.Core.Models.Transport.TransportUsePointModel _dragBoxLocationObjectModel;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds> _actualBounds;
        private global::Assets.Core.Models.Users.LocationObject.BattleContext _battleContext;
        private global::Assets.Core.Models.Resources.IResource _boxSlotAvailableResource;
        private bool _boxSlotAvailable;
        private const int TakeBoxAnimationActionIndex = 1;

        // PORTED_RVA: 0x4a59f8c
        // PORTED_RVA: 0x4a5a03c
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4a5a0ec
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _dragBoxLocationObjectModel;

        // PORTED_RVA: 0x4a5a0f4
        public float Radius => Container.Collider.radius * 1.5f;

        // PORTED_RVA: 0x4a5a124
        public string ControllerTag => "transport_drag_box";

        // PORTED_RVA: 0x4a5a164
        public global::UnityEngine.Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4a5a17c
        public bool IsInitialized => InitedController;

        // PORTED_RVA: 0x4a5a184
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4a5a19c
        // PORTED_RVA: 0x4a5a1a4
        public global::Assets.Core.Models.Transport.TransportModel TransportModel { get; private set; }

        // PORTED_RVA: 0x4a5a1ac
        // PORTED_RVA: 0x4a5a1b4
        public global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell SelectedCell { get; set; }

        // PORTED_RVA: 0x4a5a1bc
        public void Init(global::Assets.Core.Models.Users.LocationObject.BattleContext battleContext, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Transport.TransportModel transportModel, bool isSelf)
        {
            _manager = manager;
            _battleContext = battleContext;
            TransportModel = transportModel;
            _isSelf = isSelf;
            _dragBoxLocationObjectModel = new global::Assets.Core.Models.Transport.TransportUsePointModel(
                transportModel.Id,
                transportModel.TransportDescription.DragBoxSlotLocationObjectId,
                transportModel.Context,
                transportModel,
                Container.Transform.position,
                Container.Collider.bounds);
            _locationObjectController = new global::Assets.Core.Models.Users.LocationObject.LocationObjectController(_dragBoxLocationObjectModel, battleContext);
            _locationObjectController.Init();
            _actualBounds = _dragBoxLocationObjectModel.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;

            if (transportModel.Resources.TryGetValue("box_slot_available", out _boxSlotAvailableResource))
            {
                _boxSlotAvailableResource.AmountChanged += BoxSlotAvailableResourceOnAmountChanged;
            }

            UpdateBoxSlotState();
            CallInited();
        }

        // PORTED_RVA: 0x4a5a678
        private void BoxSlotAvailableResourceOnAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            UpdateBoxSlotState();
        }

        // PORTED_RVA: 0x4a5a5b4
        private void UpdateBoxSlotState()
        {
            _boxSlotAvailable = _boxSlotAvailableResource != null && _boxSlotAvailableResource.GetAmount() > 0.0;
        }

        // PORTED_RVA: 0x4a5a67c
        private global::UnityEngine.Bounds OnUpdateBounds()
        {
            return Container.Collider.bounds;
        }

        // PORTED_RVA: 0x4a5a6c4
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (!_isSelf && !_boxSlotAvailable)
            {
                return false;
            }

            return _dragBoxLocationObjectModel.CheckToSelect(_battleContext, _battleContext.Player.Character);
        }

        // PORTED_RVA: 0x4a5a710
        public void SetTheBox(global::Assets.Core.Game.Battle.Character.CharacterController characterController)
        {
            characterController.CharacterContainer.AnimatorController.DropTheBox(0);
            StartCoroutine(DelayedSetBoxes(characterController.Model, 0.25f));
        }

        // PORTED_RVA: 0x4a5a76c
        private global::System.Collections.IEnumerator DelayedSetBoxes(global::Assets.Core.Models.Characters.CharacterModel character, float delay)
        {
            yield return new global::UnityEngine.WaitForSeconds(delay);
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_other_chest_zombie_drop_to_chopper");
            }

            character.Inventories.Cells.ToListFromPool(out List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> cells);
            for (int i = cells.Count - 1; i >= 0; i--)
            {
                global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = cells[i];
                if (!cell.IsEmpty())
                {
                    global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack = cell.Stack;
                    if (TransportModel.DragBoxInventories.CanPlace(stack))
                    {
                        cell.Clear();
                        TransportModel.DragBoxInventories.Add(stack);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4a5a82c
        public void TakeTheBoxFromFirstSlot(global::Assets.Core.Game.Battle.Character.CharacterController characterController)
        {
            characterController.CharacterContainer.AnimatorController.TakeTheBox(TakeBoxAnimationActionIndex);
            StartCoroutine(DelayedTakeBoxFromFirstSlot(characterController, 0.7f));
        }

        // PORTED_RVA: 0x4a5a890
        private global::System.Collections.IEnumerator DelayedTakeBoxFromFirstSlot(global::Assets.Core.Game.Battle.Character.CharacterController characterController, float delay)
        {
            yield return new global::UnityEngine.WaitForSeconds(delay);
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_other_take_loot");
            }

            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell targetCell = characterController.Model.Inventories.InventoryParts[0].Cells[0];
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell sourceCell = TransportModel.DragBoxInventories.Cells.First();
            targetCell.Add(sourceCell.Stack);
            sourceCell.Clear();
        }

        // PORTED_RVA: 0x4a5a950
        public void TakeTheBoxFromSelectedCell(global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            characterController.CharacterContainer.AnimatorController.TakeTheBox(TakeBoxAnimationActionIndex);
            StartCoroutine(DelayedTakeBoxFromSelectedCell(characterController, cell, 0.7f));
        }

        // PORTED_RVA: 0x4a5a9bc
        private global::System.Collections.IEnumerator DelayedTakeBoxFromSelectedCell(global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, float delay)
        {
            yield return new global::UnityEngine.WaitForSeconds(delay);
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_other_take_loot");
            }

            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell targetCell = characterController.Model.Inventories.InventoryParts[0].Cells[0];
            targetCell.Add(cell.Stack);
            cell.Clear();
        }

        // PORTED_RVA: 0x4a5aa90
        public void SetSelectedCell(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            SelectedCell = cell;
        }

        // PORTED_RVA: 0x4a5aa98
        public void ClearSelectedCell()
        {
            SelectedCell = null;
        }

        // PORTED_RVA: 0x4a5aaa4
        public override void Dispose()
        {
            CallDisposed();
            StopAllCoroutines();
            if (_boxSlotAvailableResource != null)
            {
                _boxSlotAvailableResource.AmountChanged -= BoxSlotAvailableResourceOnAmountChanged;
            }

            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }

            _locationObjectController?.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4a53304
        public void RefreshPosition(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 usePosition)
        {
            _dragBoxLocationObjectModel.SetPosition(position, usePosition);
        }

        // PORTED_RVA: 0x4a5ac58
        public BoxSlotController()
        {
        }
    }
}
