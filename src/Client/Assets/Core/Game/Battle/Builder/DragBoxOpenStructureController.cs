// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DragBoxOpenStructureController
using System.Collections;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.Builder
{
    public class DragBoxOpenStructureController : WorkbenchStructureController, IDragBoxOpenStructureController
    {
        protected IInventoryCell _characterDragBoxCell;
        protected CharacterModel _characterModel;
        private DragBoxEquipmentController _dragBoxController;
        private DragBoxOpenStructureContainer _dragBoxOpenContainer;

        // PORTED_RVA: 0x4c2ca80
        public override string ControllerTag => "acid_bath";

        // PORTED_RVA: 0x4c2cac0
        protected virtual string SetBoxSound => "sounds_other_chest_zombie_to_acid";

        // PORTED_RVA: 0x4c2cb00
        protected virtual string GetBoxSound => "sounds_other_take_loot";

        // PORTED_RVA: 0x4c2cb40
        private IInventoryCell DragBoxCell => WorkbenchFurniture.Workbench.InputInventories.InventoryParts[0].Cells[0];

        // PORTED_RVA: 0x4c2e034
        public DragBoxOpenStructureController()
        {
        }

        // PORTED_RVA: 0x4c2cd24
        protected override void OnInit()
        {
            _dragBoxOpenContainer = (DragBoxOpenStructureContainer)Container;
            base.OnInit();
        }

        // PORTED_RVA: 0x4c2cde8
        protected override void OnAttach()
        {
            base.OnAttach();
            DragBoxCell.StackAdded += OnDragBoxStackAdded;
            DragBoxCell.StackRemoved += OnDragBoxCellStackRemoved;
            WorkbenchFurniture.Workbench.OutputInventories.InventoryChanged += OnOutputInventoriesChanged;
            _characterModel = BuilderController.BattleController.Character;
            _characterDragBoxCell = _characterModel.DragBox.InventoryParts[0].Cells[0];
            UpdateDragBox();
        }

        // PORTED_RVA: 0x4c2d77c
        private void OnOutputInventoriesChanged(IInventories inventories)
        {
            UpdateDragBox();
        }

        // PORTED_RVA: 0x4c2d780
        private void OnDragBoxStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            ((DragBoxOpenWorkbenchBuilding)WorkbenchFurniture).SetLastDragBox(stack.Id);
            UpdateDragBox();
        }

        // PORTED_RVA: 0x4c2d88c
        private void OnDragBoxCellStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateDragBox();
        }

        // PORTED_RVA: 0x4c2d25c
        private void UpdateDragBox()
        {
            if (DragBoxCell.IsEmpty() && WorkbenchFurniture.Workbench.OutputInventories.IsEmpty())
            {
                if (_dragBoxController != null)
                {
                    _dragBoxController.Dispose();
                    _dragBoxController = null;
                }

                return;
            }

            if (_dragBoxController == null)
            {
                var building = (DragBoxOpenWorkbenchBuilding)WorkbenchFurniture;
                if (!string.IsNullOrEmpty(building.LastDragBox))
                {
                    var view = Manager.References.DragBoxObjectViews[building.LastDragBox];
                    _dragBoxController = Manager.CacheManager.Take<DragBoxEquipmentController>(CacheType.Object, view.PoolId);
                    _dragBoxController.Init(Manager, view);
                    _dragBoxController.CachedTransform.SetParent(_dragBoxOpenContainer.BoxPlacer, false);
                    var anchor = _dragBoxController.Container.SawAnchorTransform;
                    if (anchor != null)
                    {
                        _dragBoxController.CachedTransform.localPosition = -anchor.localPosition;
                    }
                }
            }

            if (_dragBoxController != null)
            {
                _dragBoxController.SetInfected(!WorkbenchFurniture.Workbench.InputInventories.IsEmpty());
            }
        }

        // PORTED_RVA: 0x4c2d890
        public override bool CheckUse(CharacterModel model = null)
        {
            if (_characterDragBoxCell.IsEmpty())
            {
                return true;
            }

            return WorkbenchFurniture.Workbench.Description.Recipes.ContainsKey(_characterDragBoxCell.Stack.Id);
        }

        // PORTED_RVA: 0x4c2db98
        protected override void OnStartFx()
        {
        }

        // PORTED_RVA: 0x4c2db9c
        protected override void WorkbenchOnStarted(IWorkbench workbench)
        {
            base.WorkbenchOnStarted(workbench);
            UpdateDragBox();
        }

        // PORTED_RVA: 0x4c2dbb8
        protected override void WorkbenchOnStopped(IWorkbench workbench)
        {
            UpdateDragBox();
        }

        // PORTED_RVA: 0x4c2dbbc
        public void SetTheBox(CharacterController controller)
        {
            controller.CharacterContainer.AnimatorController.DropTheBox(2);
            StartCoroutine(DelayedSetBox(0.5f));
        }

        // PORTED_RVA: 0x4c2dc84
        public virtual void TakeTheBox(CharacterController controller, IInventoryCell selectedCell)
        {
        }

        // PORTED_RVA: 0x4c2dc08
        private IEnumerator DelayedSetBox(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (Manager.SoundManager != null)
            {
                Manager.SoundManager.PlaySound(SetBoxSound);
            }

            WorkbenchFurniture.Workbench.InputInventories.Add(_characterDragBoxCell.Stack);
            _characterDragBoxCell.Clear();
        }

        // PORTED_RVA: 0x4c2dcb0
        public override void Dispose()
        {
            StopAllCoroutines();
            if (_dragBoxController != null)
            {
                _dragBoxController.Dispose();
                _dragBoxController = null;
            }

            if (WorkbenchFurniture != null)
            {
                DragBoxCell.StackAdded -= OnDragBoxStackAdded;
                DragBoxCell.StackRemoved -= OnDragBoxCellStackRemoved;
                WorkbenchFurniture.Workbench.OutputInventories.InventoryChanged -= OnOutputInventoriesChanged;
            }

            base.Dispose();
        }
    }
}
