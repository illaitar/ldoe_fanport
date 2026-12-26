// PORTED_CLASS: Assets.Core.Models.Users.Migrations.TransportDragBoxMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class TransportDragBoxMigration : Migration
    {
        private readonly string _transportId;
        private readonly string _oldDragBoxCellIndex;
        private readonly string _newInventoryId;

        // PORTED_RVA: 0x60372d0
        public TransportDragBoxMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _transportId = node.GetString("transport_id", "");
            _oldDragBoxCellIndex = node.GetString("old_drag_box_cell_index", "2");
            _newInventoryId = node.GetString("new_inventory_id", "");
        }

        // PORTED_RVA: 0x60373fc
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> transportNode = node.GetOrCreateNode("player").GetOrCreateNode("transport");
            if (!transportNode.ContainsKey(_transportId))
            {
                return;
            }

            IDictionary<string, object> specificTransport = transportNode.GetNode(_transportId);
            IDictionary<string, object> slotsNode = specificTransport.GetOrCreateNode("slots");
            if (!slotsNode.ContainsKey("0"))
            {
                return;
            }

            IDictionary<string, object> cells = slotsNode.GetNode("0").GetOrCreateNode("inventory").GetOrCreateNode("cells");
            if (!cells.ContainsKey(_oldDragBoxCellIndex))
            {
                return;
            }

            IDictionary<string, object> cell = cells.GetNode(_oldDragBoxCellIndex);
            if (!string.IsNullOrEmpty(cell.GetString("stack_id", "")))
            {
                IDictionary<string, object> dragBoxInventories = specificTransport.GetOrCreateNode("drag_box_inventories");
                Dictionary<string, object> newEntry = new Dictionary<string, object>();
                newEntry["id"] = _newInventoryId;
                Dictionary<string, object> newCells = new Dictionary<string, object>();
                newCells["0"] = cell;
                Dictionary<string, object> newInventory = new Dictionary<string, object>();
                newInventory["cells"] = newCells;
                newEntry["inventory"] = newInventory;
                dragBoxInventories["0"] = newEntry;
                specificTransport["drag_box_inventories"] = dragBoxInventories;
                cells.Remove(_oldDragBoxCellIndex);
            }
        }
    }
}
