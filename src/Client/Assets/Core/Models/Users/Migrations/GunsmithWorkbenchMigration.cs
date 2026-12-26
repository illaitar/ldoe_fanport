// PORTED_CLASS: Assets.Core.Models.Users.Migrations.GunsmithWorkbenchMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class GunsmithWorkbenchMigration : Migration
    {
        private readonly ITsNow _tsNow;

        // PORTED_RVA: 0x5fec278
        public GunsmithWorkbenchMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _tsNow = context.TsNow;
        }

        // PORTED_RVA: 0x5fec2b0
        public override void Migrate(IDictionary<string, object> node)
        {
            var home = node.GetOrCreateNode("locations").GetOrCreateNode("home");
            var player = node.GetOrCreateNode("player");
            var shopInbox = player.GetOrCreateNode("shop_inbox");
            var shopItems = shopInbox.GetObjectList("items");
            var furnitureItems = home.GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
            foreach (var kvp in furnitureItems)
            {
                var furniture = furnitureItems.GetNode(kvp.Key);
                if (furniture.GetString("description_id", "") == "workbench_gunsmith")
                {
                    var workbench = furniture.GetOrCreateNode("building").GetOrCreateNode("workbench");
                    ClearInventories(workbench.GetOrCreateNode("input_inventories"), shopItems);
                    ClearInventories(workbench.GetOrCreateNode("output_inventories"), shopItems);
                }
            }
            if (shopItems.Count > 0)
            {
                shopInbox["items"] = shopItems;
                player["shop_inbox"] = shopInbox;
                node["player"] = player;
            }
        }

        // PORTED_RVA: 0x5fec9f4
        private void ClearInventories(IDictionary<string, object> inventoriesNode, IList<object> itemsList)
        {
            foreach (var invKvp in inventoriesNode)
            {
                var cells = inventoriesNode.GetNode(invKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    var cellNode = cells.GetNode(cellKvp.Key);
                    string stackId = cellNode.GetString("stack_id", "");
                    if (!string.IsNullOrEmpty(stackId))
                    {
                        int amount = cellNode.GetOrCreateNode("stack").GetInt("amount", 1);
                        var inboxItem = new Dictionary<string, object>();
                        inboxItem["id"] = stackId;
                        inboxItem["count"] = amount;
                        inboxItem["start_ts"] = _tsNow.Now;
                        itemsList.Add(inboxItem);
                        cellNode.Clear();
                    }
                }
            }
        }
    }
}
