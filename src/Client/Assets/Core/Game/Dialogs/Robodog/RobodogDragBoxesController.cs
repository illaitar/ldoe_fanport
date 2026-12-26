// PORTED_CLASS: Assets.Core.Game.Dialogs.Robodog.RobodogDragBoxesController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.DragBoxStorage;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Game.Dialogs.Robodog
{
    public class RobodogDragBoxesController : BaseCoreController
    {
        private const int TakeBoxAnimationActionIndex = 1;
        private const string CheckDragOnLocationCheckerId = "check_drag_on_location";
        private readonly GameManager _manager;
        private readonly IInventories _inventories;
        private readonly IInventories _playerDragBox;
        private readonly RobodogDialogContainer _container;
        private readonly Battle.Character.CharacterController _playerController;
        private readonly Battle.Character.CharacterController _robodogController;
        private readonly Selection<IInventoryCell> _selection = new Selection<IInventoryCell>();
        private readonly List<DragBoxStorageItemController> _itemControllers = new List<DragBoxStorageItemController>();
        private readonly DragBoxRewardViewResolver _rewardViewResolver;
        private readonly Action _onDragBoxTaken;

        // PORTED_RVA: 0x4e9b204
        public RobodogDragBoxesController(
            GameManager manager,
            IInventories inventories,
            IInventories playerDragBox,
            RobodogDialogContainer container,
            Battle.Character.CharacterController playerController,
            Battle.Character.CharacterController robodogController,
            Action onDragBoxTaken)
        {
            _manager = manager;
            _inventories = inventories;
            _playerDragBox = playerDragBox;
            _container = container;
            _playerController = playerController;
            _robodogController = robodogController;
            _onDragBoxTaken = onDragBoxTaken;
            _rewardViewResolver = new DragBoxRewardViewResolver(_manager, DragBoxRewardViewSettings.Empty);
        }

        // PORTED_RVA: 0x4e9c660
        protected override void OnActivate()
        {
            _selection.Item = null;
            InitInventoryCells();
            UpdateTakeButtonInteractable();
            Attach();
        }

        // PORTED_RVA: 0x4e9d040
        protected override void OnDeactivate()
        {
            Detach();
            DisposeInventoryCells();
        }

        // PORTED_RVA: 0x4e9cc48
        private void Attach()
        {
            _selection.Selected += OnSelectedItemChanged;
            _playerDragBox.StackAdded += OnPlayerDragBoxChanged;
            _playerDragBox.StackRemoved += OnPlayerDragBoxChanged;
            _inventories.InventoryAdded += OnInventoriesChanged;
            _inventories.InventoryRemoved += OnInventoriesChanged;
            if (_container.TakeDragBoxButton != null)
            {
                _container.TakeDragBoxButton.onClick.AddListener(OnTakeButtonClick);
            }
        }

        // PORTED_RVA: 0x4e9d058
        private void Detach()
        {
            _selection.Selected -= OnSelectedItemChanged;
            _playerDragBox.StackAdded -= OnPlayerDragBoxChanged;
            _playerDragBox.StackRemoved -= OnPlayerDragBoxChanged;
            _inventories.InventoryAdded -= OnInventoriesChanged;
            _inventories.InventoryRemoved -= OnInventoriesChanged;
            if (_container.TakeDragBoxButton != null)
            {
                _container.TakeDragBoxButton.onClick.RemoveListener(OnTakeButtonClick);
            }
        }

        // PORTED_RVA: 0x4e9d5c0
        private void OnSelectedItemChanged(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            UpdateTakeButtonInteractable();
        }

        // PORTED_RVA: 0x4e9d5c4
        private void OnPlayerDragBoxChanged(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateTakeButtonInteractable();
        }

        // PORTED_RVA: 0x4e9d5c8
        private void OnInventoriesChanged(IInventories inventories, IInventory inventory)
        {
            DisposeInventoryCells();
            _selection.Item = null;
            InitInventoryCells();
            UpdateTakeButtonInteractable();
        }

        // PORTED_RVA: 0x4e9c6cc
        private void InitInventoryCells()
        {
            int index = 0;
            foreach (IInventoryCell cell in _inventories.Cells)
            {
                if (index >= _container.DragBoxListInventory.Count)
                {
                    break;
                }

                DragBoxStorageItemContainer itemContainer = _container.DragBoxListInventory[index];
                itemContainer.ActiveState.State = 1;
                DragBoxStorageItemController controller = new DragBoxStorageItemController(
                    _manager,
                    itemContainer,
                    cell,
                    _selection,
                    _rewardViewResolver);
                controller.Activate();
                _itemControllers.Add(controller);
                index++;
            }

            while (index < _container.DragBoxListInventory.Count)
            {
                _container.DragBoxListInventory[index].ActiveState.State = 0;
                index++;
            }
        }

        // PORTED_RVA: 0x4e9d450
        private void DisposeInventoryCells()
        {
            foreach (DragBoxStorageItemController controller in _itemControllers)
            {
                controller.Deactivate();
            }

            _itemControllers.Clear();
        }

        // PORTED_RVA: 0x4e9d634
        private void OnTakeButtonClick()
        {
            IInventoryCell selectedCell = _selection.Item;
            if (!CanTakeDragBox(selectedCell))
            {
                return;
            }

            _selection.Item = null;
            if (_playerController != null)
            {
                _playerController.Model.States.Deactivate("default");
                _playerController.Model.States.Activate("busy");
                _playerController.CharacterContainer.AnimatorController.TakeTheBox(TakeBoxAnimationActionIndex, () =>
                {
                    TakeDragBox(selectedCell);
                    _playerController.Model.States.Activate("default");
                    _playerController.Model.States.Deactivate("busy");
                });
            }
            else
            {
                TakeDragBox(selectedCell);
            }

            _onDragBoxTaken?.Invoke();
        }

        // PORTED_RVA: 0x4e9db38
        private void TakeDragBox(IInventoryCell cell)
        {
            if (!CanTakeDragBox(cell))
            {
                return;
            }

            IInventoryStack stack = cell.Stack;
            if (_robodogController != null)
            {
                _robodogController.SkipNextDragBoxDropAnimation();
            }

            cell.Clear();
            _playerDragBox.Add(stack);
            _manager.SoundManager.PlaySound("sounds_other_take_loot");
        }

        // PORTED_RVA: 0x4e9d924
        private bool CanTakeDragBox(IInventoryCell cell)
        {
            if (cell == null || cell.IsEmpty() || !CanDragOnCurrentLocation())
            {
                return false;
            }

            return _playerDragBox.IsEmpty() && _playerDragBox.CanPlace(cell.Stack);
        }

        // PORTED_RVA: 0x4e9dd24
        private bool CanDragOnCurrentLocation()
        {
            BattleContext battleContext = _manager.LocationsManager.Current?.BattleContext;
            if (battleContext == null)
            {
                return false;
            }

            ILocationObjectChecker checker = _manager.References.LocationObjectCheckers[CheckDragOnLocationCheckerId];
            return checker.Check(
                battleContext,
                battleContext.Player.Character,
                _robodogController != null ? _robodogController.Model : null,
                EmptyReasoner.Default);
        }

        // PORTED_RVA: 0x4e9cbdc
        private void UpdateTakeButtonInteractable()
        {
            _container.TakeDragBoxButton.interactable = CanTakeDragBox(_selection.Item);
        }
    }
}
