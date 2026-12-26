// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ChangeWorkbenchesInventoryMigrationItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ChangeWorkbenchesInventoryMigrationItem
    {
        private readonly string _type;
        private readonly IDictionary<string, IDictionary<string, object>> _inventories;
        private readonly IDictionary<string, object> _outputInventories;

        // PORTED_RVA: 0x5fcba4c
        public ChangeWorkbenchesInventoryMigrationItem(string type, IDictionary<string, object> descrNode)
        {
            _type = type;
            _inventories = new Descriptions<IDictionary<string, object>>();
            foreach (var key in descrNode.Keys)
            {
                _inventories[key] = descrNode.GetNode(key);
            }
        }

        // PORTED_RVA: 0x5fcc6dc
        public IDictionary<string, object> Migrate(IDictionary<string, object> workbenchNode)
        {
            foreach (var inventoryKey in _inventories.Keys)
            {
                var inventoryDescr = _inventories[inventoryKey];
                var inventoryNode = workbenchNode.GetOrCreateNode(inventoryKey);
                foreach (var cellKey in inventoryDescr.Keys)
                {
                    var cellNode = inventoryNode.GetOrCreateNode(cellKey);
                    cellNode["id"] = inventoryDescr.GetString(cellKey, "");
                    inventoryNode[cellKey] = cellNode;
                }
                workbenchNode[inventoryKey] = inventoryNode;
            }
            return workbenchNode;
        }
    }
}
