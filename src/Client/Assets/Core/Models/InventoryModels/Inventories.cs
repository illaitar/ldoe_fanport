// PORTED_CLASS: Assets.Core.Models.InventoryModels.Inventories
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoriesCheckers;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Trader.DynamicPriceItem;
using Client.Models.References;
using Core.Models.Builder.Grid;
using Extensions;

namespace Assets.Core.Models.InventoryModels
{
    public class Inventories : IInventories, IModel, ISerializableObject
    {
        private bool _onlyOneItemInCell;
        private readonly IntPrivate _additionalCells;
        private bool _isWritable;
        private bool _owned;

        // PORTED_RVA: 0x5d54b70
        // PORTED_RVA: 0x5d54c0c
        public event InventoriesChangedHandler InventoryChange;

        // PORTED_RVA: 0x5d54ca8
        // PORTED_RVA: 0x5d54d44
        public event InventoriesChangedHandler InventoryChanged;

        // PORTED_RVA: 0x5d54de0
        // PORTED_RVA: 0x5d54e7c
        public event InventoriesAddInventoryHandler InventoryAdded;

        // PORTED_RVA: 0x5d54f18
        // PORTED_RVA: 0x5d54fb4
        public event InventoriesRemoveInventoryHandler InventoryRemoved;

        // PORTED_RVA: 0x5d55050
        // PORTED_RVA: 0x5d55100
        public event Action<IInventoryCell, IInventoryStack> StackAdded;

        // PORTED_RVA: 0x5d551b0
        // PORTED_RVA: 0x5d55260
        public event Action<IInventoryCell, IInventoryStack> StackRemoved;

        // PORTED_RVA: 0x5d55310
        // PORTED_RVA: 0x5d553ac
        public event InventoryCellStackAmountChangedHandler StackAmountChanged;

        // PORTED_RVA: 0x5d55448
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5d55450
        public List<IInventory> InventoryParts { get; } = new List<IInventory>();

        // PORTED_RVA: 0x5d55458
        public bool Owned => _owned;

        // PORTED_RVA: 0x5d5f824
        public IEnumerable<IInventoryStack> Stacks
        {
            get
            {
                for (int index = 0; index < InventoryParts.Count; index++)
                {
                    IInventory part = InventoryParts[index];
                    for (int i = 0; i < part.Cells.Count; i++)
                    {
                        if (!part.Cells[i].IsEmpty())
                        {
                            yield return part.Cells[i].Stack;
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d58c6c
        public IEnumerable<IInventoryCell> Cells
        {
            get
            {
                for (int index = 0; index < InventoryParts.Count; index++)
                {
                    IInventory part = InventoryParts[index];
                    for (int i = 0; i < part.Cells.Count; i++)
                    {
                        yield return part.Cells[i];
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d55460
        public Inventories(IEntity entity, bool owned, IDictionary<string, object> initNode)
        {
            _owned = owned;
            _onlyOneItemInCell = false;
            int additionalCellsCount = 0;
            foreach (string key in initNode.Keys)
            {
                IDictionary<string, object> node = initNode.GetNode(key);
                string id = node.GetString("id", string.Empty);
                IDictionary<string, object> invNode = node.TryGetNode("inventory");
                int index = InventoryParts.Count;
                InventoryDescription description = References.Instance.Inventories[id];
                Inventory.Inventory inventory = new Inventory.Inventory(entity, id, index, description, owned, invNode);
                InventoryParts.Add(inventory);
                inventory.Changed += OnInventoryChanged;
                inventory.StackAdded += OnStackAdded;
                inventory.StackRemoved += OnStackRemoved;
                inventory.StackAmountChanged += OnCellStackAmountChanged;
                if (additionalCellsCount <= inventory.Description.AdditionalCellsCount)
                {
                    additionalCellsCount = inventory.Description.AdditionalCellsCount;
                }
                _onlyOneItemInCell = _onlyOneItemInCell || inventory.Description.OnlyOneItemInCell;
            }
            _isWritable = FindWritableCells();
            _additionalCells = new IntPrivate(additionalCellsCount);
        }

        // PORTED_RVA: 0x5d55be4
        private bool FindWritableCells()
        {
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                foreach (IInventoryCell cell in InventoryParts[i].Cells)
                {
                    if (!cell.Description.Writable)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5d55ea4
        public IInventoryCell GetCellByStackId(string stackId)
        {
            foreach (IInventory part in InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.GetDescription().Id == stackId)
                    {
                        return cell;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5d5633c
        public IInventoryCell GetCellByStackTag(string itemTag, List<string> ignoreTags = null)
        {
            foreach (IInventory part in InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (ignoreTags != null && cell is TagInventoryCell tagCell && ignoreTags.Contains(tagCell.Tag))
                    {
                        continue;
                    }
                    if (!cell.IsEmpty() && cell.Stack.GetDescription().Tags.Contains(itemTag))
                    {
                        return cell;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5d56884
        public IInventoryCell GetCellByTag(string cellTag)
        {
            foreach (IInventory part in InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (cell is TagInventoryCell tagCell && tagCell.Tag == cellTag)
                    {
                        return cell;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5d56be8
        public List<IInventoryCell> GetCellsByStackTag(HashSet<string> itemTags, List<string> ignoreTags = null)
        {
            List<IInventoryCell> result = new List<IInventoryCell>();
            foreach (IInventory part in InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (ignoreTags != null && cell is TagInventoryCell tagCell && ignoreTags.Contains(tagCell.Tag))
                    {
                        continue;
                    }
                    if (!cell.IsEmpty() && cell.Stack.GetDescription().Tags.Overlaps(itemTags))
                    {
                        result.Add(cell);
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x6702730
        public IEnumerable<T> GetStacksByTag<T>(string itemTag, List<string> ignoreTags = null) where T : IInventoryStack
        {
            foreach (IInventory part in InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (ignoreTags != null && cell is TagInventoryCell tagCell && ignoreTags.Contains(tagCell.Tag))
                    {
                        continue;
                    }
                    if (!cell.IsEmpty() && cell.Stack.GetDescription().Tags.Contains(itemTag))
                    {
                        yield return (T)cell.Stack;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d571c0
        public IEnumerable<IInventoryStack> GetStacksById(string stackId)
        {
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                IInventory inventoryPart = InventoryParts[i];
                for (int j = 0; j < inventoryPart.Cells.Count; j++)
                {
                    IInventoryCell cell = inventoryPart.Cells[j];
                    if (!cell.IsEmpty() && cell.Stack.Id.Equals(stackId))
                    {
                        yield return cell.Stack;
                    }
                }
            }
        }

        // PORTED_RVA: 0x67025f4
        public IEnumerable<T> GetStacksById<T>(string stackId) where T : IInventoryStack
        {
            foreach (IInventoryStack stack in GetStacksById(stackId))
            {
                if (stack is T typedStack)
                {
                    yield return typedStack;
                }
            }
        }

        // PORTED_RVA: 0x5d57250
        public void AddInventory(IInventory inventory)
        {
            CallInventoriesChange();
            InventoryParts.Add(inventory);
            inventory.Changed += OnInventoryChanged;
            inventory.StackAdded += OnStackAdded;
            inventory.StackRemoved += OnStackRemoved;
            inventory.StackAmountChanged += OnCellStackAmountChanged;
            int additionalCellsCount = inventory.Description.AdditionalCellsCount;
            if (_additionalCells.GetValue() < additionalCellsCount)
            {
                _additionalCells.SetValue(additionalCellsCount);
            }
            _onlyOneItemInCell = _onlyOneItemInCell || inventory.Description.OnlyOneItemInCell;
            CallInventoryAdded(inventory);
            CallInventoriesChanged();
            _isWritable = FindWritableCells();
        }

        // PORTED_RVA: 0x5d57728
        public void CallInventoriesChange()
        {
            InventoryChange?.Invoke(this);
        }

        // PORTED_RVA: 0x5d57748
        private void CallInventoryAdded(IInventory inventory)
        {
            InventoryAdded?.Invoke(this, inventory);
        }

        // PORTED_RVA: 0x5d57770
        public void CallInventoriesChanged()
        {
            InventoryChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x5d57790
        public bool CheckRemoveInventory(int index)
        {
            int occupied = 0;
            int total = 0;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                occupied += OccupiedCellsCount(i);
                total += InventoryParts[i].Cells.Count;
            }
            return occupied <= total - InventoryParts[index].Cells.Count;
        }

        // PORTED_RVA: 0x5d57968
        public int OccupiedCellsCount(int inventoryIndex)
        {
            List<IInventoryCell> cells = InventoryParts[inventoryIndex].Cells;
            int count = 0;
            for (int i = 0; i < cells.Count; i++)
            {
                if (!cells[i].IsEmpty())
                {
                    count++;
                }
            }
            return count;
        }

        // PORTED_RVA: 0x5d57b38
        public void RemoveInventories()
        {
            for (int i = InventoryParts.Count - 1; i >= 0; i--)
            {
                RemoveInventory(i);
            }
        }

        // PORTED_RVA: 0x5d57ba0
        public void RemoveInventory(int index)
        {
            CallInventoriesChange();
            IInventory inventory = InventoryParts[index];
            inventory.Changed -= OnInventoryChanged;
            inventory.StackAdded -= OnStackAdded;
            inventory.StackRemoved -= OnStackRemoved;
            inventory.StackAmountChanged -= OnCellStackAmountChanged;
            InventoryParts.RemoveAt(index);
            CallInventoryRemoved(inventory);
            CallInventoriesChanged();
        }

        // PORTED_RVA: 0x5d57f44
        private void CallInventoryRemoved(IInventory inventory)
        {
            InventoryRemoved?.Invoke(this, inventory);
        }

        // PORTED_RVA: 0x5d57f6c
        public bool CheckAddStack(IInventoryStack stack, bool ignoreWritable = false)
        {
            IInventoriesChecker checker = References.Instance.InventoriesChecker;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                if (checker.Check(InventoryParts[i], stack))
                {
                    List<IInventoryCell> cells = InventoryParts[i].Cells;
                    for (int j = 0; j < cells.Count; j++)
                    {
                        if (cells[j].Check(stack) && (ignoreWritable || cells[j].Description.Writable))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5d582c8
        public bool CheckAddStacks(IReadOnlyList<(string, int)> stacks)
        {
            int neededCells = 0;
            foreach ((string stackId, int amount) in stacks)
            {
                int remaining = amount;
                foreach (IInventoryCell cell in Cells)
                {
                    if (remaining <= 0)
                    {
                        break;
                    }
                    if (!cell.IsEmpty() && cell.Stack.Id == stackId)
                    {
                        int freeInCell = GetStackMaxAmountInCell(cell.Stack) - cell.Stack.GetAmount();
                        remaining -= Math.Min(remaining, freeInCell);
                    }
                }
                if (remaining > 0)
                {
                    IInventoryStack sampleStack = References.Instance.GetInventoryStack(stackId, 1);
                    int maxAmountInCell = GetStackMaxAmountInCell(stackId, sampleStack.DefaultMaxAmount());
                    if (maxAmountInCell < 1)
                    {
                        return false;
                    }
                    neededCells += (remaining + maxAmountInCell - 1) / maxAmountInCell;
                }
            }
            return neededCells <= CellsCount() - OccupiedCellsCount();
        }

        // PORTED_RVA: 0x5d58ce0
        public int GetStackMaxAmountInCell(IInventoryStack stack)
        {
            return GetStackMaxAmountInCell(stack.Id, stack.DefaultMaxAmount());
        }

        // PORTED_RVA: 0x5d58da0
        public int GetStackMaxAmountInCell(string stackId, int stackMaxAmount)
        {
            if (_onlyOneItemInCell)
            {
                return 1;
            }
            bool hasOverride = false;
            int maxOverride = 0;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                (bool has, int amount) = InventoryParts[i].Description.GetOverrideMaxAmountByStack(stackId, stackMaxAmount);
                if (has)
                {
                    if (!hasOverride || maxOverride < amount)
                    {
                        maxOverride = amount;
                    }
                    hasOverride = true;
                }
            }
            return hasOverride ? maxOverride : stackMaxAmount + _additionalCells.GetValue();
        }

        // PORTED_RVA: 0x5d58f24
        public int FreeCellsCount()
        {
            return CellsCount() - OccupiedCellsCount();
        }

        // PORTED_RVA: 0x5d58f50
        public bool CheckTheInteraction(IInventoryStack stack)
        {
            if (stack == null)
            {
                return false;
            }
            return InventoryParts.Any(inventoryPart => References.Instance.InventoriesChecker.Check(inventoryPart, stack));
        }

        // PORTED_RVA: 0x5d59050
        public bool CheckStackAmount(string stackId, int amount)
        {
            return GetStackAmount(stackId) >= amount;
        }

        // PORTED_RVA: 0x5d5906c
        public int GetStackAmount(string stackId)
        {
            int amount = 0;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                List<IInventoryCell> cells = InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    IInventoryCell cell = cells[j];
                    if (!cell.IsEmpty() && cell.Stack.Id == stackId)
                    {
                        amount += cell.Stack.GetAmount();
                    }
                }
            }
            return amount;
        }

        // PORTED_RVA: 0x5d5942c
        public bool CheckStackOrder(IInventoryItemOrder itemOrder)
        {
            return GetStackAmount(itemOrder) >= itemOrder.Amount;
        }

        // PORTED_RVA: 0x5d594e8
        public int GetStackAmount(IInventoryItemOrder itemOrder)
        {
            int amount = 0;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                List<IInventoryCell> cells = InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    IInventoryCell cell = cells[j];
                    if (!cell.IsEmpty() && itemOrder.CheckStackQuality(cell.Stack))
                    {
                        amount += cell.Stack.GetAmount();
                    }
                }
            }
            return amount;
        }

        // PORTED_RVA: 0x5d598a4
        public InventoriesAddInfo Add(IInventoryStack stack)
        {
            CallInventoriesChange();
            int initialAmount = stack.GetAmount();
            List<InventoryCellInfo> mergedCellInfos = new List<InventoryCellInfo>();
            int mergedCount = 0;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                IInventory part = InventoryParts[i];
                for (int j = 0; j < part.Cells.Count; j++)
                {
                    IInventoryCell cell = part.Cells[j];
                    if (!cell.IsEmpty() && cell.Check(stack) && CheckMerge(cell.Stack, stack))
                    {
                        mergedCount += Merge((LimitedInventoryStack)cell.Stack, (LimitedInventoryStack)stack);
                        mergedCellInfos.Add(new InventoryCellInfo(i, j, cell));
                    }
                    if (stack.IsEmpty())
                    {
                        break;
                    }
                }
                if (stack.IsEmpty())
                {
                    break;
                }
            }
            if (stack.IsEmpty())
            {
                CallInventoriesChanged();
                return new InventoriesAddInfo(true, mergedCount, mergedCellInfos, null);
            }
            InventoryCellInfo emptyCell = FindEmptyCell(stack);
            if (emptyCell == null)
            {
                CallInventoriesChanged();
                return new InventoriesAddInfo(false, mergedCount, mergedCellInfos, null);
            }
            if (stack.GetAmount() <= GetStackMaxAmountInCell(stack))
            {
                emptyCell.Cell.Add(stack);
                CallInventoriesChanged();
                return new InventoriesAddInfo(true, initialAmount, mergedCellInfos, emptyCell);
            }
            int remainingAmount = stack.GetAmount();
            int maxAmountInCell = GetStackMaxAmountInCell(stack);
            IInventoryStack clonedStack = stack.Clone();
            clonedStack.ChangeAmount(maxAmountInCell - remainingAmount);
            emptyCell.Cell.Add(clonedStack);
            stack.ChangeAmount(-maxAmountInCell);
            CallInventoriesChanged();
            return new InventoriesAddInfo(false, mergedCount + maxAmountInCell, mergedCellInfos, null);
        }

        // PORTED_RVA: 0x5d5a338
        public bool CheckMerge(IInventoryStack stack, IInventoryStack other)
        {
            if (stack is LimitedInventoryStack && other is LimitedInventoryStack)
            {
                return stack.Id == other.Id;
            }
            return false;
        }

        // PORTED_RVA: 0x5d5a4b4
        public int Merge(LimitedInventoryStack stack, LimitedInventoryStack other)
        {
            if (stack == other)
            {
                return 0;
            }
            int maxAmount = GetStackMaxAmountInCell(stack);
            int delta = Math.Min(maxAmount - stack.GetAmount(), other.GetAmount());
            other.ChangeAmount(-delta);
            stack.ChangeAmount(delta);
            return delta;
        }

        // PORTED_RVA: 0x5d5a5bc
        public InventoryCellInfo FindEmptyCell(IInventoryStack stack, int excludeInventoryIndex = -1)
        {
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                if (excludeInventoryIndex >= 0 && i == excludeInventoryIndex)
                {
                    continue;
                }
                List<IInventoryCell> cells = InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    IInventoryCell cell = cells[j];
                    if (cell.IsEmpty() && cell.Check(stack))
                    {
                        return new InventoryCellInfo(i, j, cell);
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5d5a860
        public bool RemoveStackAmount(string stackId, int amount)
        {
            CallInventoriesChange();
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                List<IInventoryCell> cells = InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    IInventoryCell cell = cells[j];
                    if (!cell.IsEmpty() && cell.Stack.Id == stackId)
                    {
                        int cellAmount = cell.Stack.GetAmount();
                        if (amount < cellAmount)
                        {
                            cell.Stack.ChangeAmount(-amount);
                            CallInventoriesChanged();
                            return true;
                        }
                        cell.Clear();
                        amount -= cellAmount;
                    }
                }
            }
            CallInventoriesChanged();
            return amount <= 0;
        }

        // PORTED_RVA: 0x5d5ada4
        public bool AddStackAmount(string stackId, int addAmount, int partId, int cellId)
        {
            CallInventoriesChange();
            IInventoryCell cell = InventoryParts[partId].Cells[cellId];
            bool result = false;
            if (!cell.IsEmpty() && cell.Stack.Id == stackId)
            {
                if (cell.Stack.GetAmount() + addAmount <= 0)
                {
                    cell.Clear();
                }
                else
                {
                    cell.Stack.ChangeAmount(addAmount);
                }
                result = true;
            }
            CallInventoriesChanged();
            return result;
        }

        // PORTED_RVA: 0x5d5b254
        public InventoriesAddInfo Add(IInventoryStack stack, int partId, int cellId)
        {
            CallInventoriesChange();
            IInventoryCell cell = InventoryParts[partId].Cells[cellId];
            bool added;
            int addedCount;
            if (cell.IsEmpty())
            {
                cell.Add(stack);
                addedCount = stack.GetAmount();
                added = true;
            }
            else if (CheckMerge(cell.Stack, stack))
            {
                addedCount = Merge((LimitedInventoryStack)cell.Stack, (LimitedInventoryStack)stack);
                added = true;
            }
            else
            {
                addedCount = 0;
                added = false;
            }
            CallInventoriesChanged();
            return new InventoriesAddInfo(added, addedCount, null, null);
        }

        // PORTED_RVA: 0x5d5b678
        public bool IsWritable()
        {
            return _isWritable;
        }

        // PORTED_RVA: 0x5d5b680
        public bool RemoveStackByOrder(IInventoryItemOrder itemOrder)
        {
            CallInventoriesChange();
            int amount = itemOrder.Amount;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                List<IInventoryCell> cells = InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    IInventoryCell cell = cells[j];
                    if (!cell.IsEmpty() && itemOrder.CheckStackQuality(cell.Stack))
                    {
                        int cellAmount = cell.Stack.GetAmount();
                        if (amount < cellAmount)
                        {
                            cell.Stack.ChangeAmount(-amount);
                            CallInventoriesChanged();
                            return true;
                        }
                        cell.Clear();
                        amount -= cellAmount;
                    }
                }
            }
            CallInventoriesChanged();
            return amount <= 0;
        }

        // PORTED_RVA: 0x5d5bc1c
        public bool CheckRemoveStack(int inventoryIndex, int cellIndex)
        {
            return GetCell(this, inventoryIndex, cellIndex)?.CheckRemove(null) ?? false;
        }

        // PORTED_RVA: 0x5d5bcf0
        private IInventoryCell GetCell(IInventories inventories, int inventoryIndex, int cellIndex)
        {
            if (inventories.InventoryParts.Count <= inventoryIndex)
            {
                return VoidInventoryCell.Instance;
            }
            return inventories.InventoryParts[inventoryIndex].Cells[cellIndex];
        }

        // PORTED_RVA: 0x5d5bf48
        public bool RemoveStack(int inventoryIndex, int cellIndex)
        {
            CallInventoriesChange();
            IInventoryCell cell = GetCell(this, inventoryIndex, cellIndex);
            if (!cell.IsEmpty() && cell.CheckRemove(null))
            {
                cell.Clear();
                CallInventoriesChanged();
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x5d5c118
        public bool RemoveStack(IInventoryStack stack)
        {
            CallInventoriesChange();
            IInventoryCell cell = FindCellWithStack(stack);
            if (cell != null && cell.CheckRemove(null))
            {
                cell.Clear();
                CallInventoriesChanged();
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x5d5c274
        private IInventoryCell FindCellWithStack(IInventoryStack stack)
        {
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                List<IInventoryCell> cells = InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    IInventoryCell cell = cells[j];
                    if (cell.Stack == stack)
                    {
                        return cell;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5d5c470
        public bool CheckSplit(int inventoryIndex, int cellIndex)
        {
            IInventoryCell cell = GetCell(this, inventoryIndex, cellIndex);
            if (!cell.IsEmpty() && cell.Description.Writable && cell.CheckRemove(null))
            {
                if (FindEmptyWritableCell(cell.Stack) == null)
                {
                    return false;
                }
                return cell.Stack.GetAmount() > 1;
            }
            return false;
        }

        // PORTED_RVA: 0x5d5c75c
        private IInventoryCell FindEmptyWritableCell(IInventoryStack stack, int excludeInventoryIndex = -1)
        {
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                if (i == excludeInventoryIndex)
                {
                    continue;
                }
                List<IInventoryCell> cells = InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    IInventoryCell cell = cells[j];
                    if (cell.IsEmpty() && cell.Description.Writable && cell.Check(stack))
                    {
                        return cells[j];
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5d5ca80
        public void Split(int inventoryIndex, int cellIndex)
        {
            CallInventoriesChange();
            IInventoryCell cell = GetCell(this, inventoryIndex, cellIndex);
            IInventoryCell emptyCell = FindEmptyWritableCell(cell.Stack);
            if (emptyCell != null)
            {
                int totalAmount = cell.Stack.GetAmount();
                int half = totalAmount / 2;
                IInventoryStack stack = cell.Stack;
                IInventoryStack cloned = cell.Stack.Clone();
                stack.ChangeAmount(-half);
                cloned.ChangeAmount(half - totalAmount);
                emptyCell.Add(cloned);
            }
            CallInventoriesChanged();
        }

        // PORTED_RVA: 0x5d5cef4
        public bool CheckDragItemTo(int fromInventoryIndex, int fromCellIndex, IInventories toInventories, int toInventoryIndex, int toCellIndex)
        {
            IInventoryCell cellFrom = GetCell(this, fromInventoryIndex, fromCellIndex);
            IInventoryCell cellTo = GetCell(toInventories, toInventoryIndex, toCellIndex);
            if (!toInventories.CheckTheInteraction(cellFrom.Stack))
            {
                return false;
            }
            return CheckDragItemTo(cellFrom, cellTo);
        }

        // PORTED_RVA: 0x5d5d088
        public bool CheckDragItemTo(IInventoryCell cellFrom, IInventoryCell cellTo)
        {
            if (cellFrom.IsEmpty())
            {
                return false;
            }
            bool canRemove = cellFrom.CheckRemove(cellTo);
            if (!cellTo.IsEmpty())
            {
                canRemove &= cellTo.CheckRemove(cellFrom);
            }
            if (!canRemove)
            {
                return false;
            }
            if (!cellTo.Description.Writable)
            {
                return false;
            }
            if (!cellTo.Check(cellFrom.Stack))
            {
                return false;
            }
            if (cellTo is TagInventoryCell tagTo && !cellFrom.Stack.GetDescription().Tags.Contains(tagTo.Tag))
            {
                return false;
            }
            if (!cellTo.IsEmpty())
            {
                if (!cellFrom.Check(cellTo.Stack))
                {
                    return false;
                }
                if (cellFrom is TagInventoryCell tagFrom && !cellTo.Stack.GetDescription().Tags.Contains(tagFrom.Tag))
                {
                    return false;
                }
                if (!CheckMerge(cellTo.Stack, cellFrom.Stack))
                {
                    return CheckExchange(this, cellFrom, cellTo);
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5d5d58c
        private bool CheckExchange(IInventories inventories, IInventoryCell cellFrom, IInventoryCell cellTo)
        {
            if (!cellFrom.Description.Writable)
            {
                return false;
            }
            return inventories.CheckTheInteraction(cellTo.Stack);
        }

        // PORTED_RVA: 0x5d5d738
        public void DragItemTo(int fromInventoryIndex, int fromCellIndex, IInventories toInventories, int toInventoryIndex, int toCellIndex)
        {
            CallInventoriesChange();
            if (this != toInventories)
            {
                toInventories.CallInventoriesChange();
            }
            IInventoryCell fromCell = GetCell(this, fromInventoryIndex, fromCellIndex);
            IInventoryCell toCell = GetCell(toInventories, toInventoryIndex, toCellIndex);
            if (fromCell == toCell)
            {
                CallInventoriesChanged();
                if (this != toInventories)
                {
                    toInventories.CallInventoriesChanged();
                }
                return;
            }
            if (!toCell.IsEmpty() && CheckMerge(toCell.Stack, fromCell.Stack))
            {
                LimitedInventoryStack toStack = (LimitedInventoryStack)toCell.Stack;
                LimitedInventoryStack fromStack = (LimitedInventoryStack)fromCell.Stack;
                toInventories.Merge(toStack, fromStack);
                if (toCell.IsEmpty() && !toStack.IsEmpty())
                {
                    toCell.Add(toStack);
                }
                if (fromCell.IsEmpty() || fromCell.Stack.GetAmount() == 0)
                {
                    RemoveStack(fromInventoryIndex, fromCellIndex);
                }
            }
            else
            {
                Exchange(fromCell, toCell, this, toInventories);
            }
            CallInventoriesChanged();
            if (this != toInventories)
            {
                toInventories.CallInventoriesChanged();
            }
        }

        // PORTED_RVA: 0x5d5de90
        private void Exchange(IInventoryCell from, IInventoryCell to, IInventories fromInventories, IInventories toInventories)
        {
            if (from.IsEmpty())
            {
                return;
            }
            if (to.IsEmpty())
            {
                IInventoryStack fromStack = from.Stack;
                if (from.Stack.GetAmount() <= toInventories.GetStackMaxAmountInCell(from.Stack))
                {
                    from.Clear();
                    to.Add(fromStack);
                    return;
                }
                int maxInTo = toInventories.GetStackMaxAmountInCell(fromStack);
                int fromAmount = fromStack.GetAmount();
                IInventoryStack cloned = fromStack.Clone();
                cloned.ChangeAmount(maxInTo - fromAmount);
                to.Add(cloned);
                fromStack.ChangeAmount(-maxInTo);
                return;
            }
            IInventoryStack stackFrom = from.Stack;
            IInventoryStack stackTo = to.Stack;
            int amountFrom = stackFrom.GetAmount();
            int maxFromInTo = toInventories.GetStackMaxAmountInCell(stackFrom);
            int amountTo = stackTo.GetAmount();
            int maxToInFrom = fromInventories.GetStackMaxAmountInCell(stackTo);
            if (amountFrom > maxFromInTo || amountTo > maxToInFrom)
            {
                return;
            }
            to.Exchange(from);
        }

        // PORTED_RVA: 0x5d5e7e8
        public bool CanPlaceAll(IInventoryStack stack)
        {
            if (!CheckTheInteraction(stack))
            {
                return false;
            }
            foreach (IInventoryCell cell in Cells)
            {
                if (!cell.Check(stack))
                {
                    continue;
                }
                if (cell.IsEmpty())
                {
                    return true;
                }
                IInventoryStack cellStack = cell.Stack;
                if (cellStack.Id == stack.Id && GetStackMaxAmountInCell(cellStack) - cellStack.GetAmount() >= stack.GetAmount())
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5d5ee1c
        public bool CanPlace(IInventoryStack stack)
        {
            if (!CheckTheInteraction(stack))
            {
                return false;
            }
            foreach (IInventoryCell cell in Cells)
            {
                if (!cell.Check(stack))
                {
                    continue;
                }
                if (cell.IsEmpty())
                {
                    return true;
                }
                IInventoryStack cellStack = cell.Stack;
                if (CheckMerge(stack, cellStack) && cellStack.GetAmount() < GetStackMaxAmountInCell(cellStack))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5d5f300
        public bool Contains(string stackId)
        {
            return InventoryParts.Any(part => part.Contains(stackId));
        }

        // PORTED_RVA: 0x5d5f3e8
        public bool CheckIsInventoryFull()
        {
            foreach (IInventoryCell cell in Cells)
            {
                if (cell.IsEmpty())
                {
                    return false;
                }
                IInventoryStack stack = cell.Stack;
                if (stack.GetAmount() < GetStackMaxAmountInCell(stack))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5d5f898
        public int CellsCount()
        {
            int count = 0;
            foreach (IInventory part in InventoryParts)
            {
                count += part.Description.Cells.Count;
            }
            return count;
        }

        // PORTED_RVA: 0x5d5fa98
        public int CellsCount(int inventoryIndex)
        {
            return InventoryParts[inventoryIndex].Description.Cells.Count;
        }

        // PORTED_RVA: 0x5d5fb90
        public int CellsCount(IInventoryStack stack)
        {
            int count = 0;
            foreach (IInventory part in InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (cell.Check(stack))
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        // PORTED_RVA: 0x5d5fef4
        public int OccupiedCellsCount()
        {
            int count = 0;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                count += OccupiedCellsCount(i);
            }
            return count;
        }

        // PORTED_RVA: 0x5d5ff6c
        public int FreeCellsCount(int inventoryIndex)
        {
            return CellsCount(inventoryIndex) - OccupiedCellsCount(inventoryIndex);
        }

        // PORTED_RVA: 0x5d5ffa0
        public int FreeCellsCount(IInventoryStack stack)
        {
            return CellsCount(stack) - OccupiedCellsCount(stack);
        }

        // PORTED_RVA: 0x5d5ffd4
        public int OccupiedCellsCount(IInventoryStack stack)
        {
            int count = 0;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                IInventory part = InventoryParts[i];
                for (int j = 0; j < part.Cells.Count; j++)
                {
                    IInventoryCell cell = part.Cells[j];
                    if (!cell.IsEmpty() && cell.Check(stack))
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        // PORTED_RVA: 0x5d60284
        public void SetAdditionalItemInCell(int value)
        {
            _additionalCells.SetValue(value);
        }

        // PORTED_RVA: 0x5d6029c
        public bool IsEmpty()
        {
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                if (!InventoryParts[i].IsEmpty())
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5d603b0
        public void ClearCells()
        {
            CallInventoriesChange();
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                List<IInventoryCell> cells = InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    if (!cells[j].IsEmpty())
                    {
                        cells[j].Clear();
                    }
                }
            }
            CallInventoriesChanged();
        }

        // PORTED_RVA: 0x5d60654
        public int StackAmountFreeSpace(IInventoryStack stack)
        {
            int freeSpace = GetStackMaxAmountInCell(stack) * (CellsCount(stack) - OccupiedCellsCount(stack));
            foreach (IInventory part in InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.Id == stack.Id && cell.Check(stack))
                    {
                        IInventoryStack cellStack = cell.Stack;
                        freeSpace += GetStackMaxAmountInCell(cellStack) - cellStack.GetAmount();
                    }
                }
            }
            return freeSpace;
        }

        // PORTED_RVA: 0x5d60ce0
        private void OnInventoryChanged(IInventory inventory)
        {
            CallInventoriesChanged();
        }

        // PORTED_RVA: 0x5d60d00
        private void OnCellStackAmountChanged(string stackId, int prevAmount, int newAmount)
        {
            StackAmountChanged?.Invoke(stackId, prevAmount, newAmount);
        }

        // PORTED_RVA: 0x5d60d1c
        private void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            StackRemoved?.Invoke(cell, stack);
        }

        // PORTED_RVA: 0x5d60d38
        private void OnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            StackAdded?.Invoke(cell, stack);
        }

        // PORTED_RVA: 0x5d60d54
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool nextValue = false;
            for (int i = 0; i < InventoryParts.Count; i++)
            {
                if (nextValue)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(BuilderGridModel.Digits[i], InventoryParts[i]);
                nextValue = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
