// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.AtvDragBoxesStorageController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Dialogs.Inventory.DragBoxStorage;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class AtvDragBoxesStorageController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly TransportModel _transportModel;
        private readonly BattleController _battleController;
        private readonly TransportATVContainer _container;
        private readonly Action _onDragBoxTaken;
        private readonly Selection<IInventoryCell> _selection = new Selection<IInventoryCell>();
        private readonly IInventories _inventories;
        private readonly List<DragBoxStorageItemController> _inventoryItemsControllers = new List<DragBoxStorageItemController>();
        private readonly List<GameObject> _instantiatedPrefabs = new List<GameObject>();
        private readonly DragBoxRewardViewResolver _dragBoxRewardViewResolver;
        private GeneralTransportController _transportController;
        private const string ItemPrefab = "prefab_DragBoxCell";
        private const string _takeDragBoxResolverId = "take_transport_cargo";

        // PORTED_RVA: 0x501f00c
        public AtvDragBoxesStorageController(
            GameManager manager,
            TransportModel transportModel,
            BattleController battleController,
            TransportATVContainer container,
            DragBoxRewardViewSettings rewardViewSettings,
            Action onDragBoxTaken)
        {
            _manager = manager;
            _transportModel = transportModel;
            _battleController = battleController;
            _container = container;
            _onDragBoxTaken = onDragBoxTaken;
            _inventories = transportModel.DragBoxInventories;
            _dragBoxRewardViewResolver = new DragBoxRewardViewResolver(_manager, rewardViewSettings);
        }

        // PORTED_RVA: 0x501f210
        protected override void OnActivate()
        {
            _selection.Item = null;
            _transportController = _battleController.LocationController.ObjectsCollection.LocationTransports[_transportModel];
            InitInventoryCells();
            UpdateTakeButtonInteractable();
            Attach();
        }

        // PORTED_RVA: 0x501fb58
        protected override void OnDeactivate()
        {
            Detach();
            DisposeInventoryCells();
            _transportController.StaticTransport.GetBoxSlot().ClearSelectedCell();
            _transportModel.ClearSelectedDragBoxCell();
        }

        // PORTED_RVA: 0x501fa48
        private void Attach()
        {
            _selection.Selected += OnSelectedItemChanged;
            _container.TakeDragBoxButton.onClick.AddListener(OnTakeButtonClick);
        }

        // PORTED_RVA: 0x501fbb0
        private void Detach()
        {
            _selection.Selected -= OnSelectedItemChanged;
            _container.TakeDragBoxButton.onClick.RemoveListener(OnTakeButtonClick);
        }

        // PORTED_RVA: 0x501ff88
        private void OnSelectedItemChanged(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            UpdateTakeButtonInteractable();
        }

        // PORTED_RVA: 0x501f2cc
        private void InitInventoryCells()
        {
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(ItemPrefab);
            int index = 0;
            foreach (IInventoryCell cell in _inventories.Cells)
            {
                DragBoxStorageItemContainer itemContainer;
                if (index < _container.DragBoxListInventory.Count)
                {
                    itemContainer = _container.DragBoxListInventory[index];
                }
                else
                {
                    GameObject go = UnityEngine.Object.Instantiate(prefab, _container.StorageItemsRoot);
                    itemContainer = go.GetComponent<DragBoxStorageItemContainer>();
                    _instantiatedPrefabs.Add(go);
                }
                itemContainer.ActiveState.State = 1;
                DragBoxStorageItemController controller = new DragBoxStorageItemController(
                    _manager,
                    itemContainer,
                    cell,
                    _selection,
                    _dragBoxRewardViewResolver);
                controller.Activate();
                _inventoryItemsControllers.Add(controller);
                index++;
            }
            while (index < _container.DragBoxListInventory.Count)
            {
                _container.DragBoxListInventory[index].ActiveState.State = 0;
                index++;
            }
        }

        // PORTED_RVA: 0x501fcc0
        private void DisposeInventoryCells()
        {
            foreach (DragBoxStorageItemController controller in _inventoryItemsControllers)
            {
                controller.Deactivate();
            }
            _inventoryItemsControllers.Clear();
            foreach (GameObject prefab in _instantiatedPrefabs)
            {
                UnityEngine.Object.Destroy(prefab);
            }
            _instantiatedPrefabs.Clear();
        }

        // PORTED_RVA: 0x501ff8c
        private void OnTakeButtonClick()
        {
            if (_manager.LocationsManager.Current == null || !_transportController.InitedController)
            {
                return;
            }
            IInventoryCell selectedCell = _selection.Item;
            if (selectedCell == null || selectedCell.IsEmpty())
            {
                return;
            }
            var boxSlot = _transportController.StaticTransport.GetBoxSlot();
            ILocationActionResolver resolver = _manager.References.LocationActionResolversDescriptions[_takeDragBoxResolverId];
            boxSlot.SetSelectedCell(_selection.Item);
            _transportModel.SetSelectedDragBoxCell(_selection.Item);
            if (resolver.Check(_manager.LocationsManager.Current.BattleContext, _manager.Player.Character, _transportModel.TransportDragBoxModel, new Reasoner()))
            {
                resolver.Resolve(_manager.LocationsManager.Current.BattleContext, _manager.Player.Character, _transportModel.TransportDragBoxModel);
            }
            boxSlot.ClearSelectedCell();
            _transportModel.ClearSelectedDragBoxCell();
            _onDragBoxTaken?.Invoke();
        }

        // PORTED_RVA: 0x501f958
        private void UpdateTakeButtonInteractable()
        {
            _container.TakeDragBoxButton.interactable = _selection.Item != null && !_selection.Item.IsEmpty();
        }
    }
}
