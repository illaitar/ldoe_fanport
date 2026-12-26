// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ConvertDogBoxStackMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ConvertDogBoxStackMigration : Migration
    {
        private readonly Dictionary<string, DogBoxConvertingItemRules> _dogBoxes;
        private readonly FurnitureInventoriesMigrationData _migrationReferences;

        // PORTED_RVA: 0x5fd7ff4
        public ConvertDogBoxStackMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _dogBoxes = new Dictionary<string, DogBoxConvertingItemRules>();
            var stacks = node.TryGetNode("stacks");
            foreach (var key in stacks.Keys)
            {
                _dogBoxes[key] = new DogBoxConvertingItemRules(stacks.GetNode(key));
            }
            string migrationDataKey = node.GetString("migration_data_key", "");
            _migrationReferences = context.References.MigrationData.Get<FurnitureInventoriesMigrationData>(migrationDataKey);
        }

        // PORTED_RVA: 0x5fd84b0
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            var playerInventories = player.GetOrCreateNode("player_inventories");
            foreach (var kvp in playerInventories)
            {
                MigrateInventories(playerInventories.GetNode(kvp.Key));
            }
            MigrateTradersInventories(player);
            var transport = player.GetOrCreateNode("transport");
            foreach (var kvp in transport)
            {
                if (kvp.Value is IDictionary<string, object>)
                {
                    MigrateInventories(transport.GetOrCreateNode(kvp.Key).GetOrCreateNode("inventories"));
                }
            }
            MigrateInventories(player.GetOrCreateNode("character").GetOrCreateNode("inventories"));
            var locations = node.GetOrCreateNode("locations");
            foreach (var locKvp in locations)
            {
                var locNode = locations.GetNode(locKvp.Key);
                var characterItems = locNode.GetOrCreateNode("characters").GetOrCreateNode("items");
                foreach (var charKvp in characterItems)
                {
                    MigrateInventories(characterItems.GetNode(charKvp.Key).GetOrCreateNode("item").GetOrCreateNode("inventories"));
                }
                var furnitureItems = locNode.GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
                foreach (var furnKvp in furnitureItems)
                {
                    var furniture = furnitureItems.GetNode(furnKvp.Key);
                    string descriptionId = furniture.GetString("description_id", "");
                    if (_migrationReferences.IsContainer(descriptionId))
                    {
                        MigrateInventories(furniture.GetOrCreateNode("building").GetOrCreateNode("inventories"));
                    }
                    else if (_migrationReferences.IsWorkbench(descriptionId))
                    {
                        var workbench = furniture.GetOrCreateNode("building").GetOrCreateNode("workbench");
                        MigrateInventories(workbench.GetOrCreateNode("input_inventories"));
                        MigrateInventories(workbench.GetOrCreateNode("output_inventories"));
                        MigrateInventories(workbench.GetOrCreateNode("fuel_inventories"));
                    }
                }
                var transportItems = locNode.GetOrCreateNode("transports").GetOrCreateNode("items");
                foreach (var trKvp in transportItems)
                {
                    var item = transportItems.GetNode(trKvp.Key).GetOrCreateNode("item");
                    MigrateInventories(item.GetOrCreateNode("inventories"));
                    MigrateInventories(item.GetOrCreateNode("slots"));
                }
                var lootItems = locNode.GetOrCreateNode("loot_objects").GetOrCreateNode("items");
                foreach (var lootKvp in lootItems)
                {
                    MigrateInventories(lootItems.GetNode(lootKvp.Key).GetOrCreateNode("item").GetOrCreateNode("inventories"));
                }
            }
        }

        // PORTED_RVA: 0x5fd9fe8
        private void MigrateTradersInventories(IDictionary<string, object> playerNode)
        {
            if (playerNode.ContainsKey("trader"))
            {
                MigrateOldTrader(playerNode);
            }
            else
            {
                MigrateNewTraders(playerNode);
            }
        }

        // PORTED_RVA: 0x5fda158
        private void MigrateNewTraders(IDictionary<string, object> playerNode)
        {
            var traders = playerNode.GetOrCreateNode("traders");
            foreach (var key in traders.Keys)
            {
                MigrateInventories(traders.GetNode(key).GetOrCreateNode("inventories"));
            }
        }

        // PORTED_RVA: 0x5fda0cc
        private void MigrateOldTrader(IDictionary<string, object> playerNode)
        {
            MigrateInventories(playerNode.GetOrCreateNode("trader").GetOrCreateNode("inventories"));
        }

        // PORTED_RVA: 0x5fd9a90
        private void MigrateInventories(IDictionary<string, object> inventoriesNode)
        {
            foreach (var invKvp in inventoriesNode)
            {
                var cells = inventoriesNode.GetNode(invKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    MigrateCell(cells.GetNode(cellKvp.Key));
                }
            }
        }

        // PORTED_RVA: 0x5fda4e0
        private void MigrateCell(IDictionary<string, object> cellNode)
        {
            string stackId = cellNode.GetString("stack_id", "");
            if (_dogBoxes.TryGetValue(stackId, out var rules) && rules.Check(cellNode))
            {
                rules.Migrate(cellNode);
            }
        }
    }
}
