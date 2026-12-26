// PORTED_CLASS: Assets.Core.Models.Loot.LootCellCost
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;

namespace Assets.Core.Models.Loot
{
    public sealed class LootCellCost : ILootCellCost
    {
        private struct StackCost
        {
            public readonly int Capacity;
            public int Placed;

            // PORTED_RVA: 0x5cd4538
            public StackCost(int capacity, int placed)
            {
                Capacity = capacity;
                Placed = placed;
            }
        }

        private readonly HashSet<string> _acceptedTags = new HashSet<string>();
        private readonly Dictionary<string, StackCost> _stacks = new Dictionary<string, StackCost>();
        private readonly List<string> _resolved = new List<string>();
        private readonly Dictionary<string, int> _placedBefore = new Dictionary<string, int>();
        private IClientReferences _references;
        private IInventories _inventories;
        private InventoryDescription _inventory;
        private bool _acceptsAnyTag;

        // PORTED_RVA: 0x5cd3210
        // PORTED_RVA: 0x5cd3218
        public int Used { get; private set; }

        // PORTED_RVA: 0x5cd3220
        // PORTED_RVA: 0x5cd3228
        public int UsableCells { get; private set; }

        // PORTED_RVA: 0x5cd3230
        public void Prepare(IClientReferences references)
        {
            _references = references;
            _inventories = null;
            _inventory = null;
            UsableCells = 0;
            _acceptsAnyTag = true;
            _acceptedTags.Clear();
            _placedBefore.Clear();
            ForgetStacks();
            Reset();
        }

        // PORTED_RVA: 0x5cd34c0
        public void Prepare(IClientReferences references, IInventories inventories)
        {
            _references = references;
            _inventories = inventories;
            _inventory = null;
            (bool acceptsAnyTag, int usableCells) = LootStackAcceptance.CollectAcceptedTags(inventories, _acceptedTags, _placedBefore);
            _acceptsAnyTag = acceptsAnyTag;
            UsableCells = usableCells;
            ForgetStacks();
            Reset();
        }

        // PORTED_RVA: 0x5cd3b4c
        public void Prepare(IClientReferences references, InventoryDescription inventory)
        {
            _references = references;
            _inventories = null;
            _inventory = inventory;
            (bool acceptsAnyTag, int usableCells) = LootStackAcceptance.CollectAcceptedTags(inventory?.Cells, _acceptedTags);
            _acceptsAnyTag = acceptsAnyTag;
            UsableCells = usableCells;
            _placedBefore.Clear();
            ForgetStacks();
            Reset();
        }

        // PORTED_RVA: 0x5cd3e68
        public void Release()
        {
            _references = null;
            _inventories = null;
            _inventory = null;
            _acceptsAnyTag = false;
            UsableCells = 0;
            _acceptedTags.Clear();
            _placedBefore.Clear();
            ForgetStacks();
            Reset();
        }

        // PORTED_RVA: 0x5cd338c
        public void Reset()
        {
            Used = 0;
            for (int i = 0; i < _resolved.Count; i++)
            {
                string stackId = _resolved[i];
                StackCost stack = _stacks[stackId];
                _placedBefore.TryGetValue(stackId, out stack.Placed);
                _stacks[stackId] = stack;
            }
        }

        // PORTED_RVA: 0x5cd3f28
        public void KeepPlaced()
        {
            for (int i = 0; i < _resolved.Count; i++)
            {
                string stackId = _resolved[i];
                _placedBefore[stackId] = _stacks[stackId].Placed;
            }
        }

        // PORTED_RVA: 0x5cd4018
        public bool TryPeek(string stackId, int amount, out int cells)
        {
            cells = 0;
            StackCost stack = GetStack(stackId);
            if (stack.Capacity > 0)
            {
                cells = CellsAdded(stack.Placed, amount, stack.Capacity);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5cd424c
        public int Commit(string stackId, int amount)
        {
            StackCost stack = GetStack(stackId);
            if (stack.Capacity < 1)
            {
                return 0;
            }

            int addedCells = CellsAdded(stack.Placed, amount, stack.Capacity);
            int addedUnits = Math.Max(amount, 1);
            stack.Placed += addedUnits;
            _stacks[stackId] = stack;
            Used += addedCells;
            return addedCells;
        }

        // PORTED_RVA: 0x5cd434c
        public bool TryGetCapacity(string stackId, out int capacity)
        {
            StackCost stack = GetStack(stackId);
            capacity = stack.Capacity;
            return stack.Capacity > 0;
        }

        // PORTED_RVA: 0x5cd4064
        private StackCost GetStack(string stackId)
        {
            if (_stacks.TryGetValue(stackId, out StackCost stack))
            {
                return stack;
            }

            _placedBefore.TryGetValue(stackId, out int placed);
            stack = new StackCost(ResolveCapacityOf(stackId), placed);
            _stacks.Add(stackId, stack);
            _resolved.Add(stackId);
            return stack;
        }

        // PORTED_RVA: 0x5cd32f8
        private void ForgetStacks()
        {
            _stacks.Clear();
            _resolved.Clear();
        }

        // PORTED_RVA: 0x5cd4370
        private int ResolveCapacityOf(string stackId)
        {
            if (_references == null || !_references.InventoryStacks.TryGetValue(stackId, out InventoryStackDescription description))
            {
                return 0;
            }

            if (!_acceptsAnyTag && !LootStackAcceptance.IsAccepted(description.Tags, _acceptedTags, false))
            {
                return 0;
            }

            if (description is LimitedInventoryStackDescription)
            {
                int maxAmount = Math.Max(description.GetMaxAmount(), 1);
                return Math.Max(ResolveCapacity(stackId, maxAmount), 1);
            }

            return 1;
        }

        // PORTED_RVA: 0x5cd46d0
        private int ResolveCapacity(string stackId, int stackMaxAmount)
        {
            if (_inventories != null)
            {
                return _inventories.GetStackMaxAmountInCell(stackId, stackMaxAmount);
            }

            if (_inventory != null)
            {
                if (_inventory.OnlyOneItemInCell)
                {
                    return 1;
                }

                (bool hasOverride, int overrideAmount) = _inventory.GetOverrideMaxAmountByStack(stackId, stackMaxAmount);
                return hasOverride ? overrideAmount : _inventory.AdditionalCellsCount + stackMaxAmount;
            }

            return stackMaxAmount;
        }

        // PORTED_RVA: 0x5cd41c4
        private static int CellsAdded(int placed, int amount, int capacity)
        {
            int added = Math.Max(amount, 1);
            return CellsFor(placed + added, capacity) - CellsFor(placed, capacity);
        }

        // PORTED_RVA: 0x5cd47e4
        private static int CellsFor(int units, int capacity)
        {
            return capacity == 0 ? 0 : (units + capacity - 1) / capacity;
        }

        // PORTED_RVA: 0x5cd47f4
        public LootCellCost()
        {
        }
    }
}
