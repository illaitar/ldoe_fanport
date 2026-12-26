// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MoveItemsFromPlayerInventoryToInbox
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class MoveItemsFromPlayerInventoryToInbox : Migration
    {
        private readonly HashSet<string> _inventories;
        private readonly HashSet<string> _excludedTags;

        // PORTED_RVA: 0x5ffd798
        public MoveItemsFromPlayerInventoryToInbox(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _inventories = node.GetHashSetString("inventories");
            _excludedTags = node.GetHashSetString("excluded_tags");
        }

        // PORTED_RVA: 0x5ffd85c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var playerInventoriesNode = playerNode.GetOrCreateNode("player_inventories");
            var inboxItems = new List<MigrationsInboxItemInfo>();

            foreach (var inventoryId in _inventories)
            {
                var inventoryGroupNode = playerInventoriesNode.TryGetNode(inventoryId);
                if (inventoryGroupNode == null)
                {
                    continue;
                }

                foreach (var entry in inventoryGroupNode)
                {
                    var inventoryEntryNode = inventoryGroupNode.GetOrCreateNode(entry.Key);
                    var inventoryNode = inventoryEntryNode.GetOrCreateNode("inventory");
                    var cellsNode = inventoryNode.GetOrCreateNode("cells");

                    foreach (var cellPair in cellsNode)
                    {
                        var cellNode = cellsNode.GetOrCreateNode(cellPair.Key);
                        var stackId = cellNode.GetString("stack_id", "");
                        if (IsMigratedStack(stackId))
                        {
                            inboxItems.Add(GetMigrationsInboxItemInfo(cellNode, stackId));
                            cellNode.Clear();
                        }
                    }
                }
            }

            MigrationHelper.AddToShopInboxItems(Context, node, inboxItems);
        }

        // PORTED_RVA: 0x5ffe208
        private bool IsMigratedStack(string stackId)
        {
            if (string.IsNullOrEmpty(stackId))
            {
                return false;
            }

            return !Context.References.InventoryStacks[stackId].Tags.Any(stackTag => _excludedTags.Contains(stackTag));
        }

        // PORTED_RVA: 0x5ffe304
        private MigrationsInboxItemInfo GetMigrationsInboxItemInfo(IDictionary<string, object> cellNode, string stackId)
        {
            var stackNode = cellNode.GetOrCreateNode("stack");
            return new MigrationsInboxItemInfo(
                stackId,
                stackNode.GetInt("amount", 1),
                stackNode.GetString("slots", ""),
                stackNode.GetString("generation_data", ""));
        }
    }
}
