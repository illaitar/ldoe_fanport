// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WeaponStandController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Ecs.System;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class WeaponStandController : FurnitureStructureController
    {
        private WeaponStandStructureContainer _container;
        private WeaponStandFurnitureBuilding _standBuilding;
        private FuelWorkbench _fuelWorkbench;
        private Dictionary<IInventoryCell, WeaponStandPlacerController> _weaponControllers;
        private MaterialPropertyBlock _propertyBlock;
        private TimeStackSystem _timeStackSystem;

        // PORTED_RVA: 0x4c53cb4
        public FuelWorkbench Workbench => _fuelWorkbench;

        // PORTED_RVA: 0x4c53cbc
        public override string ControllerTag => GetSpecialTag();

        // PORTED_RVA: 0x4c53d74
        protected override void OnInit()
        {
            base.OnInit();
            _container = (WeaponStandStructureContainer)Container;
            _propertyBlock = new MaterialPropertyBlock();
        }

        // PORTED_RVA: 0x4c53cc0
        private string GetSpecialTag()
        {
            if (BattleController.IsHome)
            {
                return GetTag("weapon_stand");
            }

            return _standBuilding.IsBroken ? "weapon_stand" : "siege";
        }

        // PORTED_RVA: 0x4c53e6c
        protected override void OnAttach()
        {
            base.OnAttach();
            _standBuilding = (WeaponStandFurnitureBuilding)FurnitureBuilding;
            _fuelWorkbench = (FuelWorkbench)_standBuilding.Workbench;
            _fuelWorkbench.Started += OnWorkbenchStarted;
            _fuelWorkbench.Stopped += OnWorkbenchStopped;
            _timeStackSystem = Manager.Engine.GetSystem<TimeStackSystem>("time_stack");
            _timeStackSystem.Add(_standBuilding.Workbench.InputInventories);

            if (FurnitureBuilding != null)
            {
                ReinitPlacers();
            }

            UpdateEffects();
            StartCoroutine(UpdateWorkbenchCoroutine());
        }

        // PORTED_RVA: 0x4c548d0
        private IEnumerator UpdateWorkbenchCoroutine()
        {
            while (true)
            {
                _fuelWorkbench.Update();
                yield return new WaitForSeconds(0.3f);
            }
        }

        // PORTED_RVA: 0x4c5472c
        private void UpdateEffects()
        {
            int propertyId = Shader.PropertyToID("_EmitValue");
            _propertyBlock.SetFloat(propertyId, _fuelWorkbench.Working ? 1f : 0f);
            foreach (var renderer in _container.Renderers)
            {
                renderer.SetPropertyBlock(_propertyBlock);
            }
        }

        // PORTED_RVA: 0x4c54964
        private void OnWorkbenchStopped(IWorkbench workbench)
        {
            UpdateEffects();
        }

        // PORTED_RVA: 0x4c54968
        private void OnWorkbenchStarted(IWorkbench workbench)
        {
            UpdateEffects();
        }

        // PORTED_RVA: 0x4c5423c
        private void ReinitPlacers()
        {
            _weaponControllers.Clear();
            var cells = _standBuilding.Workbench.InputInventories.InventoryParts[0].Cells;
            int index = 0;
            foreach (var placer in _container.Placers)
            {
                if (index >= cells.Count)
                {
                    break;
                }

                var cell = cells[index];
                cell.StackAdded += OnStackAdded;
                cell.StackRemoved += OnStackRemoved;
                AddEquipmentSlot(placer, cell);
                index++;
            }
        }

        // PORTED_RVA: 0x4c5496c
        private void AddEquipmentSlot(WeaponStandPlacerController placer, IInventoryCell inventoryCell)
        {
            _weaponControllers.Add(inventoryCell, placer);
            ApplyCellToPlacer(inventoryCell);
        }

        // PORTED_RVA: 0x4c54b98
        private void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            _weaponControllers[cell].Dispose();
        }

        // PORTED_RVA: 0x4c54c00
        private void OnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            ApplyCellToPlacer(cell);
        }

        // PORTED_RVA: 0x4c549e0
        private void ApplyCellToPlacer(IInventoryCell cell)
        {
            var placer = _weaponControllers[cell];
            if (placer.Inited)
            {
                placer.Dispose();
            }

            if (!cell.IsEmpty() && cell.Stack is WeaponInventoryStack weaponStack)
            {
                placer.Init(Manager, weaponStack);
            }
        }

        // PORTED_RVA: 0x4c55570
        public override void Dispose()
        {
            base.Dispose();
            StopAllCoroutines();
            if (FurnitureBuilding != null)
            {
                foreach (var pair in _weaponControllers)
                {
                    pair.Key.StackAdded -= OnStackAdded;
                    pair.Key.StackRemoved -= OnStackRemoved;
                    pair.Value.Dispose();
                }

                _fuelWorkbench.Started -= OnWorkbenchStarted;
                _fuelWorkbench.Stopped -= OnWorkbenchStopped;
            }

            _weaponControllers.Clear();
            if (_standBuilding != null && _timeStackSystem != null)
            {
                _timeStackSystem.Remove(_standBuilding.Workbench.InputInventories);
            }
        }

        // PORTED_RVA: 0x4c46bfc
        public WeaponStandController()
        {
            _weaponControllers = new Dictionary<IInventoryCell, WeaponStandPlacerController>();
        }
    }
}
