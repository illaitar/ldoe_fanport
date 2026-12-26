// PORTED_CLASS: Assets.Core.Game.Battle.Robodog.RobodogStationStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Ecs.System;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Pets;
using UnityEngine;

namespace Assets.Core.Game.Battle.Robodog
{
    public class RobodogStationStructureController : WorkbenchStructureController
    {
        [SerializeField]
        private RobodogDockVisualContainer _visualContainer;
        private RobodogModel _robodog;
        private readonly Dictionary<int, DragBoxEquipmentController> _boxControllers;
        private bool _subscribedDragBox;
        private StackBehavioursSystem _stackBehavioursSystem;
        private CharacterModel _registeredCharacter;

        // PORTED_RVA: 0x4a7a328
        protected override void OnInit()
        {
            base.OnInit();
            _robodog = Manager.Player.RobodogModel;
            _robodog.DockChanged += OnDockChanged;
            RefreshDock();
        }

        // PORTED_RVA: 0x4a7a428
        private void OnDockChanged()
        {
            RefreshDock();
        }

        // PORTED_RVA: 0x4a7a3f0
        private void RefreshDock()
        {
            if (_robodog.EnsureDockedCharacterModel() != null)
            {
                ShowDock();
            }
            else
            {
                HideDock();
            }
        }

        // PORTED_RVA: 0x4a7a42c
        private void ShowDock()
        {
            _visualContainer.gameObject.SetActive(true);
            _visualContainer.PlayIdle();
            SubscribeDragBox();
            RebuildBoxes();
        }

        // PORTED_RVA: 0x4a7a478
        private void HideDock()
        {
            UnsubscribeDragBox();
            ClearBoxes();
            _visualContainer.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x4a7a4b4
        private void SubscribeDragBox()
        {
            if (_subscribedDragBox)
            {
                return;
            }
            var characterModel = _robodog.CharacterModel;
            if (characterModel == null)
            {
                return;
            }
            var dragBox = characterModel.DragBox;
            dragBox.StackAdded += OnDragBoxStackChanged;
            dragBox.StackRemoved += OnDragBoxStackChanged;
            dragBox.InventoryAdded += OnDragBoxInventoryChanged;
            dragBox.InventoryRemoved += OnDragBoxInventoryChanged;
            _subscribedDragBox = true;
            _registeredCharacter = _robodog.CharacterModel;
            _stackBehavioursSystem = BattleController.StackBehavioursSystem;
            _stackBehavioursSystem.RegisterInventories(_registeredCharacter.DragBox);
            _stackBehavioursSystem.RegisterInventories(_registeredCharacter.Inventories);
        }

        // PORTED_RVA: 0x4a7b0fc
        private void UnregisterInventories()
        {
            if (_registeredCharacter == null)
            {
                return;
            }
            _stackBehavioursSystem.UnregisterInventories(_registeredCharacter.DragBox);
            _stackBehavioursSystem.UnregisterInventories(_registeredCharacter.Inventories);
            _registeredCharacter = null;
        }

        // PORTED_RVA: 0x4a7aca8
        private void UnsubscribeDragBox()
        {
            UnregisterInventories();
            if (_subscribedDragBox)
            {
                var characterModel = _robodog.CharacterModel;
                if (characterModel != null)
                {
                    var dragBox = characterModel.DragBox;
                    dragBox.StackAdded -= OnDragBoxStackChanged;
                    dragBox.StackRemoved -= OnDragBoxStackChanged;
                    dragBox.InventoryAdded -= OnDragBoxInventoryChanged;
                    dragBox.InventoryRemoved -= OnDragBoxInventoryChanged;
                }
            }
            _subscribedDragBox = false;
        }

        // PORTED_RVA: 0x4a7b15c
        private void OnDragBoxStackChanged(IInventoryCell cell, IInventoryStack stack)
        {
            RebuildBoxes();
        }

        // PORTED_RVA: 0x4a7b160
        private void OnDragBoxInventoryChanged(IInventories inventories, IInventory inventory)
        {
            RebuildBoxes();
        }

        // PORTED_RVA: 0x4a7a7fc
        private void RebuildBoxes()
        {
            ClearBoxes();
            int slot = 0;
            foreach (var cell in _robodog.CharacterModel.DragBox.Cells)
            {
                if (!cell.IsEmpty())
                {
                    AddBox(slot, cell.Stack.Id);
                }
                slot++;
            }
        }

        // PORTED_RVA: 0x4a7b164
        private void AddBox(int slot, string key)
        {
            if (_boxControllers.ContainsKey(slot))
            {
                return;
            }
            var view = Manager.References.DragBoxObjectViews[key];
            var controller = Manager.CacheManager.Take<DragBoxEquipmentController>(CacheType.Object, view.PoolId);
            controller.Init(Manager, view);
            controller.CachedTransform.SetParent(GetSlotTransform(slot), false);
            controller.CachedTransform.localPosition = Vector3.zero;
            controller.CachedTransform.localRotation = Quaternion.identity;
            _boxControllers[slot] = controller;
        }

        // PORTED_RVA: 0x4a7af7c
        private void ClearBoxes()
        {
            foreach (var controller in _boxControllers.Values)
            {
                controller.Dispose();
            }
            _boxControllers.Clear();
        }

        // PORTED_RVA: 0x4a7b37c
        private Transform GetSlotTransform(int slot)
        {
            return _visualContainer.DragBoxSlotTransforms[slot];
        }

        // PORTED_RVA: 0x4a7b3dc
        public override void Dispose()
        {
            if (_robodog != null)
            {
                _robodog.DockChanged -= OnDockChanged;
            }
            UnsubscribeDragBox();
            ClearBoxes();
            base.Dispose();
        }

        // PORTED_RVA: 0x4a7b47c
        public RobodogStationStructureController()
        {
            _boxControllers = new Dictionary<int, DragBoxEquipmentController>();
        }
    }
}
