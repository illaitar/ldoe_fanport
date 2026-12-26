// PORTED_CLASS: Assets.Core.Models.Transport.InventoryCellBox
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Transport
{
    public class InventoryCellBox : IDisposable
    {
        private readonly IInventoryCell _first;
        private readonly IInventoryCell[] _cells;

        // PORTED_RVA: 0x5b82dd8
        // PORTED_RVA: 0x5b82e74
        public event InventoryCellAddStackHandler StackAdded;

        // PORTED_RVA: 0x5b82f10
        // PORTED_RVA: 0x5b82fac
        public event InventoryCellRemoveStackHandler StackRemoved;

        // PORTED_RVA: 0x5b83048
        public IInventoryCell Single => _first;

        // PORTED_RVA: 0x5b83050
        public IInventoryCell[] Cells => _cells;

        // PORTED_RVA: 0x5b83058
        public HashSet<string> Ids => _cells.Where(n => n.Stack != null).Select(n => n.Stack.Id).ToHashSet();

        // PORTED_RVA: 0x5b83238
        public InventoryCellBox(IInventoryCell[] cells)
        {
            _cells = cells;
            _first = cells[0];
            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i].StackAdded += OnStackAdded;
                _cells[i].StackRemoved += OnStackRemoved;
            }
        }

        // PORTED_RVA: 0x5b83488
        private void OnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            StackAdded?.Invoke(cell, stack);
        }

        // PORTED_RVA: 0x5b834a4
        private void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            StackRemoved?.Invoke(cell, stack);
        }

        // PORTED_RVA: 0x5b834c0
        public bool ContainsId(string id)
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                IInventoryStack stack = _cells[i].Stack;
                if (stack != null && stack.Id == id)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b83638
        public bool ContainsTag(string tag)
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                IInventoryStack stack = _cells[i].Stack;
                if (stack != null && stack.GetDescription().Tags.Contains(tag))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b837dc
        public bool ContainsAllIds(HashSet<string> ids)
        {
            foreach (string id in ids)
            {
                if (!ContainsId(id))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5b83920
        public bool ContainsAnyId(HashSet<string> ids)
        {
            foreach (string id in ids)
            {
                if (ContainsId(id))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b83a60
        public bool TryGetCell(IInventoryStack stack, out IInventoryCell cell)
        {
            cell = null;
            for (int i = 0; i < _cells.Length; i++)
            {
                if (_cells[i].Stack == stack)
                {
                    cell = _cells[i];
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b83ba8
        public bool TryGetCellByStackId(string stackId, out IInventoryCell cell)
        {
            cell = null;
            for (int i = 0; i < _cells.Length; i++)
            {
                IInventoryStack stack = _cells[i].Stack;
                if (stack != null && stack.GetDescription().Id == stackId)
                {
                    cell = _cells[i];
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b83d78
        public bool TryGetByTag(string tag, out IInventoryCell cell)
        {
            cell = null;
            for (int i = 0; i < _cells.Length; i++)
            {
                IInventoryStack stack = _cells[i].Stack;
                if (stack != null && stack.GetDescription().Tags.Contains(tag))
                {
                    cell = _cells[i];
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b83f68
        public bool TryGetByStackId(string stackId, out IInventoryStack outStack)
        {
            outStack = null;
            for (int i = 0; i < _cells.Length; i++)
            {
                IInventoryStack stack = _cells[i].Stack;
                if (stack != null && stack.GetDescription().Id == stackId)
                {
                    outStack = stack;
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b84118
        public void Dispose()
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                IInventoryCell cell = _cells[i];
                cell.StackAdded -= OnStackAdded;
                cell.StackRemoved -= OnStackRemoved;
            }
        }
    }
}
