// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ChestViewStateController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ChestViewStateController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Builder.ChestViewStateContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase _controller;
        private global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding _chest;
        private bool _isTransparent;
        private global::Assets.Core.Game.Battle.Builder.ChestViewState.IChestViewState _viewState;
        private static string _dialogId = "loot";

        // PORTED_RVA: 0x4c223e8
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase controller, global::Assets.Core.Game.Battle.Builder.ChestViewState.IChestViewStateDescription viewStateDescription, global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding chest)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _controller = controller;
            _chest = chest;
            _isTransparent = false;
            _viewState = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.Builder.ChestViewState.IChestViewState>(viewStateDescription.Type, chest, viewStateDescription);
            _controller.OnChangedTransparent += OnChangedTransparent;
            _chest.Inventories.InventoryChanged += OnInventoryChanged;
            UpdateView();
        }

        // PORTED_RVA: 0x4c22860
        public void UpdateChestViewState()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c227b4
        private void UpdateView()
        {
            SetChestView(_viewState.GetPoolObjectIds());
        }

        // PORTED_RVA: 0x4c22c9c
        private void OnChangedTransparent(bool isTransparent)
        {
            _isTransparent = isTransparent;
            foreach (global::Assets.Core.Game.Battle.Builder.ChestViewStateSlot slot in global::System.Linq.Enumerable.Where(_container.ChestViewStateSlots, slot => !slot.IsEmpty))
            {
                slot.RenderersContainer.SetTransparentMaterial(_isTransparent);
            }
        }

        // PORTED_RVA: 0x4c2303c
        private void OnInventoryChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            if (_manager.ModelView.DialogsModel.CurrentDialogId == _dialogId)
            {
                return;
            }

            UpdateView();
        }

        // PORTED_RVA: 0x4c22864
        private void SetChestView(global::System.Collections.Generic.IEnumerable<string> poolObjectIds)
        {
            int slotIndex = 0;
            foreach (string poolObjectId in poolObjectIds)
            {
                global::Assets.Core.Game.Battle.Builder.ChestViewStateSlot slot = _container.ChestViewStateSlots[slotIndex];
                if (slot.PoolObjectId != poolObjectId)
                {
                    ClearSlot(slot);
                    global::Assets.Core.Game.Battle.Builder.RenderersContainer renderersContainer = _manager.CacheManager.Take<global::Assets.Core.Game.Battle.Builder.RenderersContainer>(global::Assets.Core.Manager.CacheType.Object, poolObjectId);
                    renderersContainer.transform.SetParent(_container.ChestViewStateParentTransform);
                    renderersContainer.SetTransparentMaterial(_isTransparent);
                    slot.SetPrefab(renderersContainer, poolObjectId);
                }

                slotIndex++;
                if (slotIndex >= _container.ChestViewStateSlots.Count)
                {
                    break;
                }
            }

            ClearEmptySlots(slotIndex);
        }

        // PORTED_RVA: 0x4c23234
        private void ClearEmptySlots(int slotIndex)
        {
            for (int i = slotIndex; i < _container.ChestViewStateSlots.Count; i++)
            {
                ClearSlot(_container.ChestViewStateSlots[i]);
            }
        }

        // PORTED_RVA: 0x4c230e4
        private void ClearSlot(global::Assets.Core.Game.Battle.Builder.ChestViewStateSlot slot)
        {
            if (slot.IsEmpty)
            {
                return;
            }

            global::Assets.Core.Game.Battle.Builder.RenderersContainer renderersContainer = slot.RenderersContainer;
            slot.Clear();
            _manager.CacheManager.Release(renderersContainer);
        }

        // PORTED_RVA: 0x4c23380
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            foreach (global::Assets.Core.Game.Battle.Builder.ChestViewStateSlot slot in _container.ChestViewStateSlots)
            {
                ClearSlot(slot);
            }

            _controller.OnChangedTransparent -= OnChangedTransparent;
            _chest.Inventories.InventoryChanged -= OnInventoryChanged;
        }

        // PORTED_RVA: 0x4c23680
        public ChestViewStateController()
        {
        }
    }
}
