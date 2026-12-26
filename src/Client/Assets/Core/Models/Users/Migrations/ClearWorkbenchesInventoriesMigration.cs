// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ClearWorkbenchesInventoriesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ClearWorkbenchesInventoriesMigration : Migration
    {
        private readonly ITsNow _tsNow;
        private readonly Dictionary<string, (bool, List<string>)> _workbenches;
        private readonly string _locationId;

        // PORTED_RVA: 0x5fcfe30
        public ClearWorkbenchesInventoriesMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _tsNow = context.TsNow;
            _workbenches = new Dictionary<string, (bool, List<string>)>();
            var workbenches = node.TryGetNode("workbenches");
            foreach (var key in workbenches.Keys)
            {
                var workbenchNode = workbenches.GetNode(key);
                bool clearAdditionalOnlyNoProgress = workbenchNode.GetBool("clear_additional_only_no_progress", false);
                var additionalNodes = workbenchNode.GetStringList("additional_inventories_nodes");
                _workbenches[key] = (clearAdditionalOnlyNoProgress, additionalNodes);
            }
            _locationId = node.GetString("location", "");
        }

        // PORTED_RVA: 0x5fd0328
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            var location = locations.GetOrCreateNode(_locationId);
            var player = node.GetOrCreateNode("player");
            var shopInbox = player.GetOrCreateNode("shop_inbox");
            var shopItems = shopInbox.GetObjectList("items");
            var furnitureItems = location.GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
            foreach (var kvp in furnitureItems)
            {
                var furniture = furnitureItems.GetNode(kvp.Key);
                string descriptionId = furniture.GetString("description_id", "");
                if (_workbenches.TryGetValue(descriptionId, out var rule))
                {
                    var workbench = furniture.GetOrCreateNode("building").GetOrCreateNode("workbench");
                    ClearInventories(workbench.GetOrCreateNode("input_inventories"), shopItems);
                    ClearInventories(workbench.GetOrCreateNode("output_inventories"), shopItems);
                    if (!rule.Item1 || !workbench.GetBool("is_working", false))
                    {
                        foreach (var additionalNode in rule.Item2)
                        {
                            ClearInventories(workbench.GetOrCreateNode(additionalNode), shopItems);
                        }
                    }
                }
            }
            if (shopItems.Count > 0)
            {
                shopInbox["items"] = shopItems;
                player["shop_inbox"] = shopInbox;
                node["player"] = player;
            }
        }

        // PORTED_RVA: 0x5fd0bd8
        private void ClearInventories(IDictionary<string, object> inventoriesNode, IList<object> itemsList)
        {
            foreach (var kvp in inventoriesNode)
            {
                MigrationHelper.MoveFromInventoryToInbox((IDictionary<string, object>)kvp.Value, itemsList, _tsNow);
            }
        }
    }
}
