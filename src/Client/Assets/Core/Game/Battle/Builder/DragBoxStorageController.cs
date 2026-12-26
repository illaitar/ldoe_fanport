// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DragBoxStorageController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class DragBoxStorageController : global::Assets.Core.Game.Battle.Builder.FurnitureStructureController, global::Assets.Core.Game.Battle.Builder.IDragBoxOpenStructureController
    {
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _characterDragBoxCell;
        private global::Assets.Core.Models.Characters.CharacterModel _characterModel;
        private global::Assets.Core.Models.Builder.Building.ContainerFurnitureBuilding _containerFurnitureBuilding;
        private global::Assets.Core.Models.InventoryModels.IInventories _furnitureInventories;
        private global::Assets.Core.Game.Battle.Builder.DragBoxStorageStructureContainer _dragBoxStorageContainer;
        private global::Assets.Core.Models.Builder.Building.DragBoxContainerFurnitureBuildingDescription _furnitureDescription;
        private bool _animated;
        private global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController _dragBoxController;
        private global::Assets.Core.Ecs.System.StackBehavioursSystem _stackBehavioursSystem;

        // PORTED_RVA: 0x4c2e3f4
        protected override void OnInit()
        {
            base.OnInit();
            _dragBoxStorageContainer = (global::Assets.Core.Game.Battle.Builder.DragBoxStorageStructureContainer)Container;
        }

        // PORTED_RVA: 0x4c2e568
        public override void Dispose()
        {
            base.Dispose();
            if (_furnitureInventories != null)
            {
                _furnitureInventories.StackAdded -= OnInventoryChanged;
                _furnitureInventories.StackRemoved -= OnInventoryChanged;
                _stackBehavioursSystem?.UnregisterInventories(_furnitureInventories);
            }

            if (_dragBoxController != null)
            {
                _dragBoxController.Dispose();
                _dragBoxController = null;
            }

            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4c2e7ac
        protected override void OnUpdateViewState(int viewState)
        {
            base.OnUpdateViewState(viewState);
            _dragBoxStorageContainer.SetStorageFillView((int)(_furnitureDescription.InventoryFillStateViewModifier * _furnitureInventories.OccupiedCellsCount()));
        }

        // PORTED_RVA: 0x4c2e93c
        protected override void OnAttach()
        {
            base.OnAttach();
            _containerFurnitureBuilding = (global::Assets.Core.Models.Builder.Building.ContainerFurnitureBuilding)Building;
            _furnitureDescription = (global::Assets.Core.Models.Builder.Building.DragBoxContainerFurnitureBuildingDescription)FurnitureBuilding.FurnitureDescription;
            _furnitureInventories = _containerFurnitureBuilding.Inventories;
            _characterModel = BuilderController.BattleController.Character;
            _characterDragBoxCell = _characterModel.DragBox.InventoryParts[0].Cells[0];
            _dragBoxStorageContainer.SetStorageFillView((int)(_furnitureDescription.InventoryFillStateViewModifier * _furnitureInventories.OccupiedCellsCount()));
            _animated = false;
            _furnitureInventories.StackAdded += OnInventoryChanged;
            _furnitureInventories.StackRemoved += OnInventoryChanged;
            _stackBehavioursSystem = BattleController.StackBehavioursSystem;
            _stackBehavioursSystem.RegisterInventories(_furnitureInventories);
        }

        // PORTED_RVA: 0x4c2ef2c
        private void OnInventoryChanged(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack inventoryStack)
        {
            _dragBoxStorageContainer.SetStorageFillView((int)(_furnitureDescription.InventoryFillStateViewModifier * _furnitureInventories.OccupiedCellsCount()));
        }

        // PORTED_RVA: 0x4c2f00c
        public void SetTheBox(global::Assets.Core.Game.Battle.Character.CharacterController controller)
        {
            controller.CharacterContainer.AnimatorController.DropTheBox(2);
            StartCoroutine(DelayedSetBox(0.5f));
        }

        // PORTED_RVA: 0x4c2f0d4
        public void TakeTheBox(global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell selectedCell)
        {
            controller.CharacterContainer.AnimatorController.TakeTheBox(1, null);
            StartCoroutine(DelayedTakeBox(0.7f, selectedCell));
        }

        // PORTED_RVA: 0x4c2f1d0
        public override void SetVisible(bool state)
        {
            base.SetVisible(state);
            if (state)
            {
                _animated = false;
            }
        }

        // PORTED_RVA: 0x4c2f1fc
        protected override void OnSetPosition(global::UnityEngine.Vector3 position)
        {
            base.OnSetPosition(position);
            _animated = false;
        }

        // PORTED_RVA: 0x4c2f138
        private global::System.Collections.IEnumerator DelayedTakeBox(float delay, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell selectedCell)
        {
            yield return new global::UnityEngine.WaitForSeconds(delay);
            if (_characterModel.IsDead)
            {
                yield break;
            }

            if (Manager.SoundManager != null)
            {
                Manager.SoundManager.PlaySound(_furnitureDescription.TakeBoxSound);
            }

            _characterDragBoxCell.Add(selectedCell.Stack);
            selectedCell.Clear();
        }

        // PORTED_RVA: 0x4c2f058
        private global::System.Collections.IEnumerator DelayedSetBox(float delay)
        {
            _animated = true;
            if (_dragBoxController != null)
            {
                _dragBoxController.Dispose();
                _dragBoxController = null;
            }

            yield return new global::UnityEngine.WaitForSeconds(delay);
            if (_characterModel.IsDead)
            {
                _animated = false;
                yield break;
            }

            var stack = _characterDragBoxCell.Stack;
            _containerFurnitureBuilding.Inventories.Add(stack);
            _characterDragBoxCell.Clear();
            _dragBoxStorageContainer.SetDragBoxAnimation();
            if (Manager.SoundManager != null)
            {
                Manager.SoundManager.PlaySound(_furnitureDescription.SetBoxSound);
                Manager.SoundManager.PlaySound(_furnitureDescription.ProcessingSound);
            }

            var view = Manager.References.DragBoxObjectViews[stack.Id];
            _dragBoxController = Manager.CacheManager.Take<global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController>(global::Assets.Core.Manager.CacheType.Object, view.PoolId);
            _dragBoxController.Init(Manager, view);
            _dragBoxController.CachedTransform.SetParent(_dragBoxStorageContainer.DragBoxRoot, false);
            yield return new global::UnityEngine.WaitForSeconds(_dragBoxStorageContainer.DelayBeforeDisposeBox);
            if (_dragBoxController != null)
            {
                _dragBoxController.Dispose();
                _dragBoxController = null;
            }

            yield return new global::UnityEngine.WaitForSeconds(_dragBoxStorageContainer.DelayAfterDisposeBox);
            _animated = false;
        }

        // PORTED_RVA: 0x4c2f268
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (!base.CheckUse(model))
            {
                return false;
            }

            if (!BattleController.IsHome)
            {
                return false;
            }

            if (_characterDragBoxCell.IsEmpty())
            {
                return true;
            }

            if (!_furnitureDescription.DragBoxTagFilter.Overlaps(_characterDragBoxCell.Stack.GetDescription().Tags))
            {
                return false;
            }

            return !_animated;
        }

        // PORTED_RVA: 0x4c2f53c
        public DragBoxStorageController()
        {
        }
    }
}
