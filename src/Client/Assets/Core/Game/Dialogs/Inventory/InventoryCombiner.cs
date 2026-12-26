// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCombiner
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class InventoryCombiner
    {
        private readonly struct ValuedStack
        {
            private readonly double _cost;
            private readonly double _stackCost;
            public readonly global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack Stack;

            // PORTED_RVA: 0x506036c
            public ValuedStack(double cost, double stackCost, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
            {
                _cost = cost;
                _stackCost = stackCost;
                Stack = stack;
            }

            // PORTED_RVA: 0x50608c0
            public static int ComparisonByAscending(global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack x, global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack y)
            {
                int xOrder = x.Stack != null ? x.Stack.GetDescription().SortingOrder : 0;
                double xStackCost = x.Stack != null ? x._stackCost : 0.0;
                string xId = x.Stack != null ? x.Stack.GetDescription().Id : string.Empty;

                int yOrder = y.Stack != null ? y.Stack.GetDescription().SortingOrder : 0;
                double yStackCost = y.Stack != null ? y._stackCost : 0.0;
                string yId = y.Stack != null ? y.Stack.GetDescription().Id : string.Empty;

                if (xOrder > yOrder)
                {
                    return 1;
                }
                if (xOrder < yOrder)
                {
                    return -1;
                }
                if (x._cost > y._cost)
                {
                    return 1;
                }
                if (x._cost < y._cost)
                {
                    return -1;
                }
                int idCmp = string.Compare(xId, yId, global::System.StringComparison.Ordinal);
                if (idCmp != 0)
                {
                    return -idCmp;
                }
                if (xStackCost > yStackCost)
                {
                    return 1;
                }
                if (xStackCost < yStackCost)
                {
                    return -1;
                }
                int xAmount = x.Stack != null ? x.Stack.GetAmount() : 0;
                int yAmount = y.Stack != null ? y.Stack.GetAmount() : 0;
                if (xAmount > yAmount)
                {
                    return 1;
                }
                if (xAmount < yAmount)
                {
                    return -1;
                }
                int xSortOrder = x.Stack != null ? x.Stack.GetStackAwareSortOrder() : 0;
                int ySortOrder = y.Stack != null ? y.Stack.GetStackAwareSortOrder() : 0;
                if (xSortOrder > ySortOrder)
                {
                    return 1;
                }
                if (xSortOrder < ySortOrder)
                {
                    return -1;
                }
                if (x.Stack is global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack durX
                    && y.Stack is global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack durY)
                {
                    float ratioX = (float)durX.Durability / durX.GetDecreasedMaximumDurability();
                    float ratioY = (float)durY.Durability / durY.GetDecreasedMaximumDurability();
                    if (global::UnityEngine.Mathf.Approximately(ratioX, ratioY))
                    {
                        return 0;
                    }
                    if (ratioX > ratioY)
                    {
                        return 1;
                    }
                    if (ratioX < ratioY)
                    {
                        return -1;
                    }
                }
                return 0;
            }
        }

        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.IInventoryAnalyticsSender _analyticsSender;
        private global::System.Collections.Generic.HashSet<string> _ignoredStackIds;

        // PORTED_RVA: 0x505fe68
        public InventoryCombiner(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.IInventoryAnalyticsSender analyticsSender)
        {
            _ignoredStackIds = new global::System.Collections.Generic.HashSet<string>();
            _manager = manager;
            _analyticsSender = analyticsSender;
        }

        // PORTED_RVA: 0x50513e0
        public bool Combine(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            bool changed = inventories.FreeCellsCount() == 0;
            using (global::Assets.Core.Extensions.CollectionExtension.ToListFromPool(inventories.Cells, out global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> cells))
            {
                for (int i = 0; i < cells.Count; i++)
                {
                    global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = cells[i];
                    if (cell.IsEmpty() || CellIsFull(inventories, cell) || CheckIgnore(cell) || !cell.IsAccessible)
                    {
                        continue;
                    }
                    for (int j = i + 1; j < cells.Count; j++)
                    {
                        global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell otherCell = cells[j];
                        if (otherCell.IsEmpty() || CellIsFull(inventories, otherCell) || CheckIgnore(otherCell) || !otherCell.IsAccessible)
                        {
                            continue;
                        }
                        if (inventories.CheckMerge(cell.Stack, otherCell.Stack))
                        {
                            int prevAmount = cell.Stack.GetAmount();
                            inventories.Merge((global::Assets.Core.Models.InventoryModels.InventoryStack.LimitedInventoryStack)cell.Stack, (global::Assets.Core.Models.InventoryModels.InventoryStack.LimitedInventoryStack)otherCell.Stack);
                            int newAmount = cell.Stack.GetAmount();
                            if (newAmount > prevAmount)
                            {
                                changed = true;
                            }
                            if (otherCell.IsEmpty() || otherCell.Stack.GetAmount() == 0)
                            {
                                otherCell.Clear();
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                }
            }
            return changed;
        }

        // PORTED_RVA: 0x5051ef8
        public void Sort(global::Assets.Core.Models.InventoryModels.IInventories toInventories)
        {
            using (global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack>, global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack>.Get(out global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack> valuedStacks))
            {
                foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in global::System.Linq.Enumerable.SelectMany(toInventories.InventoryParts, part => part.Cells))
                {
                    if (!cell.IsEmpty() && !CheckIgnore(cell) && cell.IsAccessible)
                    {
                        valuedStacks.Add(new global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack(cell.Stack.GetDescription().Cost.Amount, cell.Stack.GetCost(), cell.Stack));
                    }
                }
                valuedStacks.Sort(global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack.ComparisonByAscending);
                foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in global::System.Linq.Enumerable.SelectMany(toInventories.InventoryParts, part => part.Cells))
                {
                    if (CheckIgnore(cell) || !cell.IsAccessible)
                    {
                        continue;
                    }
                    int idx = valuedStacks.Count;
                    while (idx > 0)
                    {
                        idx--;
                        if (cell.Check(valuedStacks[idx].Stack))
                        {
                            global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack = valuedStacks[idx].Stack;
                            valuedStacks.RemoveAt(idx);
                            if (stack == null)
                            {
                                cell.Clear();
                            }
                            else if (cell.Stack != stack)
                            {
                                cell.Clear();
                                cell.Add(stack);
                            }
                            goto NextCell;
                        }
                    }
                    cell.Clear();
                    NextCell:;
                }
            }
        }

        // PORTED_RVA: 0x5052fb4
        public void Sort(global::Assets.Core.Models.InventoryModels.IInventories toInventories, int startIndex, int endIndex, global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack, global::System.ValueTuple<float, float>> valueProvider = default)
        {
            int totalCells = global::System.Linq.Enumerable.Sum(toInventories.InventoryParts, p => p.Cells.Count);
            if (endIndex < 0 || totalCells == 0)
            {
                return;
            }
            startIndex = global::System.Math.Max(0, startIndex);
            endIndex = global::System.Math.Min(totalCells - 1, endIndex);
            if (endIndex < startIndex)
            {
                return;
            }
            if (valueProvider == null)
            {
                valueProvider = stack => (stack.GetDescription().Cost.Amount, stack.GetCost());
            }
            using (global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack>, global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack>.Get(out global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack> valuedStacks))
            using (global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>.Get(out global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> targetCells))
            {
                int index = 0;
                foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in toInventories.Cells)
                {
                    if (index >= startIndex && index <= endIndex && !CheckIgnore(cell) && cell.IsAccessible)
                    {
                        targetCells.Add(cell);
                        if (!cell.IsEmpty())
                        {
                            global::System.ValueTuple<float, float> values = valueProvider(cell.Stack);
                            valuedStacks.Add(new global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack(values.Item1, values.Item2, cell.Stack));
                        }
                    }
                    index++;
                }
                valuedStacks.Sort(global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack.ComparisonByAscending);
                targetCells.ForEach(cell => cell.Clear());
                foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in targetCells)
                {
                    if (valuedStacks.Count == 0)
                    {
                        break;
                    }
                    MergeStacks(cell, valuedStacks);
                }
            }
        }

        // PORTED_RVA: 0x5060378
        private void MergeStacks(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner.ValuedStack> valuedStacks)
        {
            for (int i = valuedStacks.Count - 1; i >= 0; i--)
            {
                global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack = valuedStacks[i].Stack;
                if (inventoryCell.Check(stack) && (inventoryCell.IsEmpty() || inventoryCell.CheckToStack(stack.Id)))
                {
                    inventoryCell.Add(stack);
                    valuedStacks.RemoveAt(i);
                }
            }
        }

        // PORTED_RVA: 0x5053e34
        public bool Move(global::Assets.Core.Models.InventoryModels.IInventories fromInventories, global::Assets.Core.Models.InventoryModels.IInventories toInventories, int startIndex, int endIndex, global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, bool> predicate, global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::System.ValueTuple<bool, int>> desireMoveTargetCell, string action = default)
        {
            int totalCells = global::System.Linq.Enumerable.Sum(fromInventories.InventoryParts, p => p.Cells.Count);
            if (totalCells == 0)
            {
                return toInventories.FreeCellsCount() != 0;
            }
            if (endIndex < 0)
            {
                endIndex = -1;
            }
            if (endIndex >= totalCells)
            {
                endIndex = totalCells - 1;
            }
            startIndex = global::System.Math.Max(0, startIndex);
            int index = 0;
            int blocked = 0;
            int movedAmount = 0;
            foreach (global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventoryPart in fromInventories.InventoryParts)
            {
                foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in inventoryPart.Cells)
                {
                    if (index >= startIndex && index <= endIndex && !cell.IsEmpty() && !CheckIgnore(cell))
                    {
                        while (!cell.IsEmpty() && cell.CheckRemove(null) && toInventories.CheckAddStack(cell.Stack, true) && predicate(cell))
                        {
                            global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack = cell.Stack;
                            int prevAmount = stack.GetAmount();
                            global::System.ValueTuple<bool, int> desire = desireMoveTargetCell(cell);
                            global::Assets.Core.Models.InventoryModels.InventoriesAddInfo addInfo = desire.Item1
                                ? toInventories.Add(stack, 0, desire.Item2)
                                : toInventories.Add(stack);
                            if (addInfo.Result)
                            {
                                fromInventories.RemoveStack(stack);
                                _analyticsSender.SendMove(null, stack, action);
                            }
                            else if (addInfo.AddedCount == 0)
                            {
                                blocked++;
                                break;
                            }
                            int remainingAmount = cell.IsEmpty() ? 0 : cell.Stack.GetAmount();
                            movedAmount += prevAmount - remainingAmount;
                        }
                    }
                    index++;
                }
            }
            if (movedAmount != 0)
            {
                return true;
            }
            return toInventories.FreeCellsCount() != 0 && blocked <= 0;
        }

        // PORTED_RVA: 0x5053c58
        public bool Move(global::Assets.Core.Models.InventoryModels.IInventories fromInventories, global::Assets.Core.Models.InventoryModels.IInventories toInventories, global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, bool> predicate, global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::System.ValueTuple<bool, int>> desireMoveTargetCell, string action = default)
        {
            int totalCells = global::System.Linq.Enumerable.Sum(fromInventories.InventoryParts, p => p.Cells.Count);
            return Move(fromInventories, toInventories, 0, totalCells - 1, predicate, desireMoveTargetCell, action);
        }

        // PORTED_RVA: 0x5060688
        public void SetIgnoredStackIds(string[] stackIds)
        {
            _ignoredStackIds = new global::System.Collections.Generic.HashSet<string>(stackIds);
        }

        // PORTED_RVA: 0x506070c
        public void ClearIgnoredStackIds()
        {
            _ignoredStackIds.Clear();
        }

        // PORTED_RVA: 0x5060194
        public bool CheckIgnore(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            if (cell == null || cell.IsEmpty())
            {
                return false;
            }
            if (_ignoredStackIds.Contains(cell.Stack.Id))
            {
                return true;
            }
            return CheaterHatCheck(cell);
        }

        // PORTED_RVA: 0x506075c
        public bool CheaterHatCheck(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            return _manager.Player.IsNHats && cell.Stack.Id == "cheater_hat";
        }

        // PORTED_RVA: 0x505ff20
        private static bool CellIsFull(global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            if (cell.IsEmpty())
            {
                return false;
            }
            return cell.Stack.GetAmount() >= inventories.GetStackMaxAmountInCell(cell.Stack);
        }
    }
}
