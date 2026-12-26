// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PlayerInventoriesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PlayerInventoriesMigration : Migration
    {
        private readonly Descriptions<InventoryDescription> _inventoryDescriptions;
        private readonly ITsNow _tsNow;

        // PORTED_RVA: 0x6002f98
        public PlayerInventoriesMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _inventoryDescriptions = context.References.Inventories;
            _tsNow = context.TsNow;
        }

        // PORTED_RVA: 0x6002ff8
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var characterNode = playerNode.GetOrCreateNode("character");
            var inventoriesNode = characterNode.GetOrCreateNode("inventories");
            if (inventoriesNode.Count < 2)
            {
                return;
            }

            var keys = inventoriesNode.Keys.ToList();
            var secondInventory = inventoriesNode.GetNode(keys[1]);
            var secondInventoryNode = secondInventory.GetNode("inventory");
            var secondCellsNode = secondInventoryNode.GetNode("cells");

            var savedCells = new List<IDictionary<string, object>>();
            foreach (var cellPair in secondCellsNode)
            {
                var cellNode = secondCellsNode.GetNode(cellPair.Key);
                var stackId = cellNode.GetString("stack_id", "");
                if (!string.IsNullOrEmpty(stackId))
                {
                    savedCells.Add(cellNode);
                }
            }

            secondCellsNode.Clear();
            var smallBackpackDescription = _inventoryDescriptions["backpack_small"];
            secondInventory["id"] = smallBackpackDescription.Id;
            foreach (var cellPair in smallBackpackDescription.Cells)
            {
                if (savedCells.Count < 1)
                {
                    secondCellsNode[cellPair.Key] = new Dictionary<string, object>();
                }
                else
                {
                    secondCellsNode[cellPair.Key] = savedCells[0];
                    savedCells.RemoveAt(0);
                }
            }

            var firstInventory = inventoriesNode.GetNode(keys[0]);
            var firstInventoryId = firstInventory.GetString("id", "");
            var firstDescription = _inventoryDescriptions[firstInventoryId];
            var firstCellsKeys = firstDescription.Cells.Keys.ToList();
            var firstCellsNode = firstInventory.GetNode("inventory").GetNode("cells");
            for (int i = 0; i < firstCellsKeys.Count; i++)
            {
                if (savedCells.Count < 1)
                {
                    break;
                }

                var cellKey = firstCellsKeys[i];
                var stackId = firstCellsNode.GetOrCreateNode(cellKey).GetString("stack_id", "");
                if (string.IsNullOrEmpty(stackId))
                {
                    firstCellsNode[cellKey] = savedCells[0];
                    savedCells.RemoveAt(0);
                }
            }

            var shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            var shopItems = shopInboxNode.GetObjectList("items");
            while (savedCells.Count > 0)
            {
                var cellNode = savedCells[0];
                var stackId = cellNode.GetString("stack_id", "");
                var stackNode = cellNode.GetOrCreateNode("stack");
                var amount = stackNode.GetInt("amount", 1);

                var item = new Dictionary<string, object>();
                item["id"] = stackId;
                item["count"] = amount;
                item["start_ts"] = _tsNow.Now;
                shopItems.Add(item);
                savedCells.RemoveAt(0);
            }

            if (shopItems.Count < 1)
            {
                return;
            }

            shopInboxNode["items"] = shopItems;
            playerNode["shop_inbox"] = shopInboxNode;
        }
    }
}
