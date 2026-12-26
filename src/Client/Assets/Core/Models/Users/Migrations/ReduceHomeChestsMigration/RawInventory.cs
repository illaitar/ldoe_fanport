// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration.RawInventory
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.InventoryModels.Inventory;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration
{
    public class RawInventory : IDisposable
    {
        private readonly IDictionary<string, object> _inventoryCellsNode;
        private readonly IDictionary<string, RawInventoryCell> _cells;
        private readonly References _references;

        // PORTED_RVA: 0x603fde8
        public int Size => _cells.Count;

        // PORTED_RVA: 0x603f8f4
        public RawInventory(string inventoryId, IDictionary<string, object> inventoryCellsCellsNode, References references)
        {
            _inventoryCellsNode = inventoryCellsCellsNode;
            _references = references;
            InventoryDescription desc = _references.Inventories[inventoryId];
            _cells = new Dictionary<string, RawInventoryCell>();
            foreach (string key in desc.Cells.Keys)
            {
                IDictionary<string, object> cellNode = _inventoryCellsNode.TryGetNode(key, new Dictionary<string, object>(2));
                RawInventoryCell cell = AddCell(key, cellNode);
                _inventoryCellsNode[key] = cell.CellNode;
            }
        }

        // PORTED_RVA: 0x6040fc8
        private RawInventoryCell AddCell(string cellsKey, IDictionary<string, object> cellNode)
        {
            RawInventoryCell cell = new RawInventoryCell(cellsKey, cellNode, _references);
            cell.Changed += OnCellChanged;
            _cells[cellsKey] = cell;
            return cell;
        }

        // PORTED_RVA: 0x603fc34
        public void AddCells(int count)
        {
            int lastKey = Convert.ToInt32(_inventoryCellsNode.Last().Key);
            for (int i = 0; i < count; i++)
            {
                lastKey++;
                Dictionary<string, object> cellNode = new Dictionary<string, object>(2);
                string key = lastKey.ToString();
                _inventoryCellsNode[key] = cellNode;
                AddCell(key, cellNode);
            }
        }

        // PORTED_RVA: 0x604123c
        private void OnCellChanged(RawInventoryCell cell)
        {
            _inventoryCellsNode[cell.Id] = cell.CellNode;
        }

        // PORTED_RVA: 0x603fe88
        public int GetFilledSize()
        {
            int count = 0;
            foreach (RawInventoryCell cell in _cells.Values)
            {
                if (!cell.IsEmpty)
                {
                    count++;
                }
            }
            return count;
        }

        // PORTED_RVA: 0x6040268
        public IEnumerable<RawInventoryCell> GetCells(bool filled)
        {
            List<RawInventoryCell> result = new List<RawInventoryCell>();
            foreach (RawInventoryCell cell in _cells.Values)
            {
                if (filled)
                {
                    if (!cell.IsEmpty)
                    {
                        result.Add(cell);
                    }
                }
                else
                {
                    if (cell.IsEmpty)
                    {
                        result.Add(cell);
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x60401c4
        public IEnumerable<RawInventoryCell> GetAllCells()
        {
            return _cells.Values;
        }

        // PORTED_RVA: 0x60406f0
        public IEnumerable<RawInventoryCell> GetCellsWithStack(string stackId)
        {
            List<RawInventoryCell> result = new List<RawInventoryCell>();
            foreach (RawInventoryCell cell in _cells.Values)
            {
                if (!cell.IsEmpty && cell.Stack.GetDescription().Id == stackId)
                {
                    result.Add(cell);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x6040c4c
        public void Dispose()
        {
            if (_cells == null)
            {
                return;
            }
            foreach (RawInventoryCell cell in _cells.Values)
            {
                cell.Changed -= OnCellChanged;
                cell.Dispose();
            }
        }
    }
}
