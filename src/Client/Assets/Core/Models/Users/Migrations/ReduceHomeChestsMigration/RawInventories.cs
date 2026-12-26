// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration.RawInventories
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration
{
    public class RawInventories
    {
        private readonly IDictionary<string, object> _inventoriesNode;
        private readonly IDictionary<string, RawInventory> _inventories;

        // PORTED_RVA: 0x603d048
        public RawInventories(IDictionary<string, object> inventoriesNode, References references)
        {
            _inventoriesNode = inventoriesNode;
            _inventories = new Dictionary<string, RawInventory>();
            foreach (KeyValuePair<string, object> kvp in _inventoriesNode)
            {
                IDictionary<string, object> invNode = (IDictionary<string, object>)kvp.Value;
                string invId = invNode.GetString("id", "");
                IDictionary<string, object> cellsNode = invNode.GetOrCreateNode("inventory").GetOrCreateNode("cells");
                _inventories[kvp.Key] = new RawInventory(invId, cellsNode, references);
            }
        }

        // PORTED_RVA: 0x603dc74
        public void AddCells(string nextInventoryDescriptionId, int count)
        {
            _inventoriesNode.GetOrCreateNode("0")["id"] = nextInventoryDescriptionId;
            _inventories.GetFirst().Value.AddCells(count);
        }

        // PORTED_RVA: 0x603d940
        public int GetSize()
        {
            int size = 0;
            foreach (RawInventory inv in _inventories.Values)
            {
                size += inv.Size;
            }
            return size;
        }

        // PORTED_RVA: 0x603f284
        public int GetFilledSize()
        {
            int size = 0;
            foreach (RawInventory inv in _inventories.Values)
            {
                size += inv.GetFilledSize();
            }
            return size;
        }

        // PORTED_RVA: 0x603e4c0
        public IEnumerable<RawInventoryCell> GetAllCells()
        {
            List<RawInventoryCell> cells = new List<RawInventoryCell>();
            foreach (RawInventory inv in _inventories.Values)
            {
                cells.AddRange(inv.GetAllCells());
            }
            return cells;
        }

        // PORTED_RVA: 0x603e86c
        public IEnumerable<RawInventoryCell> GetCells(bool filled)
        {
            List<RawInventoryCell> cells = new List<RawInventoryCell>();
            foreach (RawInventory inv in _inventories.Values)
            {
                cells.AddRange(inv.GetCells(filled));
            }
            return cells;
        }

        // PORTED_RVA: 0x603ec1c
        public int GetStackAmount(string stackId)
        {
            int amount = 0;
            foreach (RawInventory inv in _inventories.Values)
            {
                foreach (RawInventoryCell cell in inv.GetCellsWithStack(stackId))
                {
                    amount += cell.Stack.GetAmount();
                }
            }
            return amount;
        }

        // PORTED_RVA: 0x603df20
        public void Clear()
        {
            foreach (RawInventory inv in _inventories.Values)
            {
                foreach (RawInventoryCell cell in inv.GetCells(true))
                {
                    cell.Clear();
                }
            }
        }

        // PORTED_RVA: 0x603f5dc
        public void Dispose()
        {
            foreach (RawInventory inv in _inventories.Values)
            {
                inv.Dispose();
            }
        }
    }
}
