// PORTED_CLASS: Assets.Core.Models.Pets.RobodogModulesController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.Pets
{
    public class RobodogModulesController
    {
        private const string BatteryModuleTag = "robodog_module_battery";
        private const string BatteryBoostStatId = "robodog_energy_max_boost";
        private const string DragBoxModuleTag = "robodog_module_dragbox";
        private const string InventoryModuleTag = "robodog_module_inventory";
        private readonly LimitedResource _energyResource;
        private readonly EntityContext _context;
        private readonly double _energyLossPerInterval;
        private readonly double _dragBoxDurabilityLossPerSec;
        private readonly double _inventoryDurabilityLossPerSec;
        private CharacterModel _characterModel;
        private double _batteryDurabilityLossAccumulator;
        private double _dragBoxDurabilityLossAccumulator;
        private double _inventoryDurabilityLossAccumulator;
        private bool _brokenExpansionUpdatePending;

        // PORTED_RVA: 0x5cb43f4
        public RobodogModulesController(
            LimitedResource energyResource,
            EntityContext context,
            double energyLossPerInterval,
            double dragBoxDurabilityLossPerSec,
            double inventoryDurabilityLossPerSec)
        {
            _energyResource = energyResource;
            _context = context;
            _energyLossPerInterval = energyLossPerInterval;
            _dragBoxDurabilityLossPerSec = dragBoxDurabilityLossPerSec;
            _inventoryDurabilityLossPerSec = inventoryDurabilityLossPerSec;
        }

        // PORTED_RVA: 0x5cb7138
        public void Attach(CharacterModel characterModel)
        {
            Detach();
            _characterModel = characterModel;
            _characterModel.DragBox.StackAdded += OnDragBoxContentChanged;
            _characterModel.DragBox.StackRemoved += OnDragBoxContentChanged;
            _characterModel.Inventories.StackAdded += OnInventoriesContentChanged;
            _characterModel.Inventories.StackRemoved += OnInventoriesContentChanged;
            _characterModel.Equip.StackAdded += OnEquipStackAdded;
            _characterModel.Equip.StackRemoved += OnEquipStackRemoved;
            IDurabilityInventoryStack moduleStack = GetModuleStack(BatteryModuleTag);
            TryGetBatteryBoost(moduleStack, out _);
            double decrease = GetBatteryEnergyDecrease(moduleStack, 0.0);
            SetEnergyBoost(0.0, decrease);
        }

        // PORTED_RVA: 0x5cb88e4
        public void Detach()
        {
            if (_characterModel == null)
            {
                return;
            }
            _characterModel.DragBox.StackAdded -= OnDragBoxContentChanged;
            _characterModel.DragBox.StackRemoved -= OnDragBoxContentChanged;
            _characterModel.Inventories.StackAdded -= OnInventoriesContentChanged;
            _characterModel.Inventories.StackRemoved -= OnInventoriesContentChanged;
            _characterModel.Equip.StackAdded -= OnEquipStackAdded;
            _characterModel.Equip.StackRemoved -= OnEquipStackRemoved;
            _characterModel = null;
        }

        // PORTED_RVA: 0x5cb7bfc
        public void SpendBatteryDurability(bool energySpent)
        {
            if (!energySpent)
            {
                _batteryDurabilityLossAccumulator = 0.0;
                return;
            }
            SpendModuleDurability(BatteryModuleTag, GetBatteryDurabilityLossPerInterval(), ref _batteryDurabilityLossAccumulator);
        }

        // PORTED_RVA: 0x5cb8d90
        private double GetBatteryDurabilityLossPerInterval()
        {
            IDurabilityInventoryStack stack = GetModuleStack(BatteryModuleTag);
            if (TryGetBatteryBoost(stack, out double boost))
            {
                int maxDurability = stack.GetMaximumDurability();
                if (maxDurability > 0)
                {
                    return _energyLossPerInterval * maxDurability / boost;
                }
            }
            return 0.0;
        }

        // PORTED_RVA: 0x5cb7c68
        public void UpdateExpansionDurability()
        {
            if (_characterModel.DragBox.OccupiedCellsCount() > _characterModel.DragBox.CellsCount(0))
            {
                SpendModuleDurability(DragBoxModuleTag, _dragBoxDurabilityLossPerSec, ref _dragBoxDurabilityLossAccumulator);
            }
            else
            {
                _dragBoxDurabilityLossAccumulator = 0.0;
            }

            if (_characterModel.Inventories.OccupiedCellsCount() > _characterModel.Inventories.CellsCount(0))
            {
                SpendModuleDurability(InventoryModuleTag, _inventoryDurabilityLossPerSec, ref _inventoryDurabilityLossAccumulator);
            }
            else
            {
                _inventoryDurabilityLossAccumulator = 0.0;
            }
        }

        // PORTED_RVA: 0x5cb7eec
        public void ResetAccumulationDurabilityLossForModules()
        {
            _dragBoxDurabilityLossAccumulator = 0.0;
            _inventoryDurabilityLossAccumulator = 0.0;
        }

        // PORTED_RVA: 0x5cb67bc
        public void ApplyBroken()
        {
            ApplyBatteryEnergyBoost();
            DestroyBrokenModule(BatteryModuleTag);
            DestroyBrokenModule(InventoryModuleTag);
            DestroyBrokenModule(DragBoxModuleTag);
            ApplyBrokenExpansion(_characterModel.Inventories, InventoryModuleTag);
            ApplyBrokenExpansion(_characterModel.DragBox, DragBoxModuleTag);
        }

        // PORTED_RVA: 0x5cb9704
        private void OnDragBoxContentChanged(IInventoryCell cell, IInventoryStack stack)
        {
            RefreshExpansionAccessibility(_characterModel.DragBox, DragBoxModuleTag);
            ScheduleUpdateBrokenExpansion();
        }

        // PORTED_RVA: 0x5cb9c64
        private void OnInventoriesContentChanged(IInventoryCell cell, IInventoryStack stack)
        {
            RefreshExpansionAccessibility(_characterModel.Inventories, InventoryModuleTag);
            ScheduleUpdateBrokenExpansion();
        }

        // PORTED_RVA: 0x5cb9cc4
        private void OnEquipStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            _context.AnalyticsManager.RobodogEquipModule(stack.Id, _context.Location?.Id);
            if (!TryGetBatteryBoost(stack, out double boost))
            {
                return;
            }
            double durabilityRatio = GetDurabilityRatio(stack as IDurabilityInventoryStack);
            SetEnergyBoost(boost, boost - boost * durabilityRatio);
            _energyResource.SetAmount(_energyResource.GetAmount() + boost * durabilityRatio);
        }

        // PORTED_RVA: 0x5cba0a8
        private void OnEquipStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            if (!(stack is IDurabilityInventoryStack durabilityStack) || durabilityStack.Durability <= 0)
            {
                _context.AnalyticsManager.RobodogUnequipModule(stack.Id, 1, _context.Location?.Id);
            }
            if (!TryGetBatteryBoost(stack, out double boost))
            {
                return;
            }
            double durabilityRatio = GetDurabilityRatio(stack as IDurabilityInventoryStack);
            double amount = _energyResource.GetAmount();
            SetEnergyBoost(0.0, 0.0);
            _energyResource.SetAmount(System.Math.Max(0.0, amount - boost * durabilityRatio));
        }

        // PORTED_RVA: 0x5cb9bbc
        private async void ScheduleUpdateBrokenExpansion()
        {
            if (_brokenExpansionUpdatePending)
            {
                return;
            }
            _brokenExpansionUpdatePending = true;
            await AsyncExtensions.WaitForFrames(1);
            _brokenExpansionUpdatePending = false;
            if (_characterModel != null)
            {
                ApplyBrokenExpansion(_characterModel.Inventories, InventoryModuleTag);
                ApplyBrokenExpansion(_characterModel.DragBox, DragBoxModuleTag);
            }
        }

        // PORTED_RVA: 0x5cb8e9c
        private void SpendModuleDurability(string tag, double lossPerSec, ref double accumulator)
        {
            IDurabilityInventoryStack stack = GetModuleStack(tag);
            if (stack != null && stack.Durability > 0)
            {
                accumulator += lossPerSec;
                if (accumulator < 1.0)
                {
                    return;
                }
                int diff = (int)accumulator;
                accumulator -= diff;
                stack.ChangeDurability(-diff);
                return;
            }
            accumulator = 0.0;
        }

        // PORTED_RVA: 0x5cb9308
        private void DestroyBrokenModule(string tag)
        {
            IDurabilityInventoryStack stack = GetModuleStack(tag);
            if (stack == null || stack.Durability > 0)
            {
                return;
            }
            if (!stack.DurabilityStackDescription.Brokeable)
            {
                return;
            }
            if (_characterModel.TaggedEquip.TryGetValue(tag, out TagInventoryCell cell))
            {
                _context.AnalyticsManager.RobodogUnequipModule(stack.Id, 0, _context.Location?.Id);
                cell.Clear();
            }
        }

        // PORTED_RVA: 0x5cb8d08
        private void ApplyBatteryEnergyBoost()
        {
            IDurabilityInventoryStack stack = GetModuleStack(BatteryModuleTag);
            TryGetBatteryBoost(stack, out double boost);
            double decrease = GetBatteryEnergyDecrease(stack, boost);
            SetEnergyBoost(boost, decrease);
        }

        // PORTED_RVA: 0x5cb9f98
        private void SetEnergyBoost(double boost, double decrease)
        {
            bool sameBoost = MathHelper.Approximately(_energyResource.BoostAmount, boost);
            bool sameDecrease = MathHelper.Approximately(_energyResource.DecreaseAmount, decrease);
            if (sameBoost && sameDecrease)
            {
                return;
            }
            if (!sameBoost)
            {
                _energyResource.BoostAmount = boost;
            }
            if (!sameDecrease)
            {
                _energyResource.DecreaseAmount = decrease;
            }
            else
            {
                _energyResource.SetAmount(_energyResource.GetAmount());
            }
        }

        // PORTED_RVA: 0x5cb90cc
        private bool TryGetBatteryBoost(IInventoryStack stack, out double boost)
        {
            boost = 0.0;
            if (stack == null)
            {
                return false;
            }
            if (!_context.References.Items.TryGetValue(stack.Id, out ItemDescription itemDescription))
            {
                return false;
            }
            if (!(itemDescription is EquipItemDescription equipItemDescription))
            {
                return false;
            }
            if (!equipItemDescription.EquipBehaviour.ExtractEquipBehaviour(out StatesEquipBehaviour statesEquipBehaviour))
            {
                return false;
            }
            if (!statesEquipBehaviour.AddModifiers.TryGetValue(BatteryBoostStatId, out float rawBoost))
            {
                return false;
            }
            boost = rawBoost;
            return rawBoost > 0f;
        }

        // PORTED_RVA: 0x5cba30c
        private static double GetBatteryEnergyDecrease(IInventoryStack stack, double boost)
        {
            double durabilityRatio = GetDurabilityRatio(stack as IDurabilityInventoryStack);
            return (1.0 - durabilityRatio) * boost;
        }

        // PORTED_RVA: 0x5cb9e68
        private static double GetDurabilityRatio(IDurabilityInventoryStack stack)
        {
            if (stack == null || stack.GetMaximumDurability() <= 0)
            {
                return 0.0;
            }
            return ((double)stack.Durability / stack.GetMaximumDurability()).Clamp(0.0, 1.0);
        }

        // PORTED_RVA: 0x5cba374
        private bool HasWorkingModule(string moduleTag)
        {
            IDurabilityInventoryStack stack = GetModuleStack(moduleTag);
            return stack != null && stack.Durability > 0;
        }

        // PORTED_RVA: 0x5cb9548
        private void ApplyBrokenExpansion(IInventories inventories, string moduleTag)
        {
            if (!HasWorkingModule(moduleTag))
            {
                for (int i = inventories.InventoryParts.Count - 1; i > 0; i--)
                {
                    if (inventories.OccupiedCellsCount(i) == 0)
                    {
                        inventories.RemoveInventory(i);
                    }
                }
            }
            RefreshExpansionAccessibility(inventories, moduleTag);
        }

        // PORTED_RVA: 0x5cb9764
        private void RefreshExpansionAccessibility(IInventories inventories, string moduleTag)
        {
            bool hasWorking = HasWorkingModule(moduleTag);
            for (int i = 1; i < inventories.InventoryParts.Count; i++)
            {
                int occupied = inventories.OccupiedCellsCount(i);
                bool hasSpaceWithLocked = occupied > 0 && occupied < inventories.CellsCount(i);
                foreach (IInventoryCell cell in inventories.InventoryParts[i].Cells)
                {
                    cell.SetAccessible(hasWorking || hasSpaceWithLocked);
                }
            }
        }

        // PORTED_RVA: 0x5cb9024
        private IDurabilityInventoryStack GetModuleStack(string tag)
        {
            if (_characterModel == null)
            {
                return null;
            }
            if (!_characterModel.TaggedEquip.TryGetValue(tag, out TagInventoryCell cell))
            {
                return null;
            }
            return cell.Stack as IDurabilityInventoryStack;
        }
    }
}
