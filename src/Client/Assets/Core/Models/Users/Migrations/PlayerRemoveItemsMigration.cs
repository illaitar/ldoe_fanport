// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PlayerRemoveItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PlayerRemoveItemsMigration : Migration
    {
        private readonly HashSet<string> _items;

        // PORTED_RVA: 0x6004ab4
        public PlayerRemoveItemsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _items = new HashSet<string>(node.GetStringList("items"));
        }

        // PORTED_RVA: 0x6004b8c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var playerInventoriesNode = playerNode.GetOrCreateNode("player_inventories");
            foreach (var entry in playerInventoriesNode)
            {
                ClearInventories(playerInventoriesNode.GetNode(entry.Key));
            }

            MigrateTradersInventories(playerNode);

            var transportNode = playerNode.GetOrCreateNode("transport");
            foreach (var transportPair in transportNode)
            {
                if (transportPair.Value is IDictionary<string, object>)
                {
                    var transportItem = transportNode.GetNode(transportPair.Key);
                    ClearInventories(transportItem.GetOrCreateNode("inventories"));
                }
            }

            var characterNode = playerNode.GetOrCreateNode("character");
            ClearInventories(characterNode.GetOrCreateNode("inventories"));
            ClearInventories(characterNode.GetOrCreateNode("equip"));
        }

        // PORTED_RVA: 0x6005854
        private void MigrateTradersInventories(IDictionary<string, object> playerNode)
        {
            if (playerNode.ContainsKey("trader"))
            {
                MigrateOldTrader(playerNode);
                return;
            }

            MigrateNewTraders(playerNode);
        }

        // PORTED_RVA: 0x60059c4
        private void MigrateNewTraders(IDictionary<string, object> playerNode)
        {
            var tradersNode = playerNode.GetOrCreateNode("traders");
            foreach (var traderKey in tradersNode.Keys)
            {
                var traderNode = tradersNode.GetNode(traderKey);
                ClearInventories(traderNode.GetOrCreateNode("inventories"));
            }
        }

        // PORTED_RVA: 0x6005938
        private void MigrateOldTrader(IDictionary<string, object> playerNode)
        {
            var traderNode = playerNode.GetOrCreateNode("trader");
            ClearInventories(traderNode.GetOrCreateNode("inventories"));
        }

        // PORTED_RVA: 0x60051f0
        private void ClearInventories(IDictionary<string, object> inventories)
        {
            foreach (var inventoryPair in inventories)
            {
                var inventoryNode = inventories.GetNode(inventoryPair.Key);
                var cellsNode = inventoryNode.GetNode("inventory").GetNode("cells");
                foreach (var cellPair in cellsNode)
                {
                    var cellNode = cellsNode.GetNode(cellPair.Key);
                    var stackId = cellNode.GetString("stack_id", "");
                    if (!string.IsNullOrEmpty(stackId) && _items.Contains(stackId))
                    {
                        cellNode.Clear();
                    }
                }
            }
        }
    }
}
