// PORTED_CLASS: Assets.Core.Models.Users.Migrations.InventoriesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public abstract class InventoriesMigration : Migration
    {
        private readonly FurnitureInventoriesMigrationData _migrationReferences;
        private readonly bool _removeFromInbox;
        private int _itemsCountToCompensate;

        // PORTED_RVA: 0x5fe3ccc
        protected InventoriesMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            string migrationDataKey = node.GetString("migration_data_key", "furniture_inventories");
            _removeFromInbox = node.GetBool("remove_from_inbox", false);
            _migrationReferences = context.References.MigrationData.Get<FurnitureInventoriesMigrationData>(migrationDataKey);
        }

        // PORTED_RVA: 0x5ff3878
        public override void Migrate(IDictionary<string, object> node)
        {
            _itemsCountToCompensate = 0;
            var player = node.GetNode("player");
            var playerInventories = player.GetOrCreateNode("player_inventories");
            foreach (var kvp in playerInventories)
            {
                MigrateInventories(playerInventories.GetNode(kvp.Key));
            }
            var playerWorkbenches = player.GetOrCreateNode("player_workbenches");
            foreach (var kvp in playerWorkbenches)
            {
                if (_migrationReferences.IsWorkbench(kvp.Key))
                {
                    var wbNode = playerWorkbenches.GetNode(kvp.Key);
                    MigrateInventories(wbNode.GetOrCreateNode("input_inventories"));
                    MigrateInventories(wbNode.GetOrCreateNode("output_inventories"));
                    MigrateInventories(wbNode.GetOrCreateNode("fuel_inventories"));
                }
            }
            MigrateTradersInventories(player);
            var transport = player.GetOrCreateNode("transport");
            foreach (var kvp in transport)
            {
                if (kvp.Value is IDictionary<string, object>)
                {
                    var tNode = transport.GetNode(kvp.Key);
                    MigrateInventories(tNode.GetOrCreateNode("inventories"));
                    MigrateInventories(tNode.GetOrCreateNode("slots"));
                }
            }
            var character = player.GetOrCreateNode("character");
            MigrateInventories(character.GetOrCreateNode("inventories"));
            MigrateEquipment(character);
            MigrationHelper.ApplyToStashedCharacters(node, MigrateCharacter);
            var locations = node.GetOrCreateNode("locations");
            foreach (var locKvp in locations)
            {
                var locNode = locations.GetNode(locKvp.Key);
                MigrateCharacters(locNode.GetOrCreateNode("characters").GetOrCreateNode("items"));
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
            var dogs = player.GetOrCreateNode("dogs");
            foreach (var dogKvp in dogs)
            {
                var dogChar = dogs.GetNode(dogKvp.Key).GetOrCreateNode("character");
                MigrateInventories(dogChar.GetOrCreateNode("inventories"));
                MigrateEquipment(dogChar);
            }
            if (player.ContainsKey("robodog"))
            {
                var robodogChar = player.GetOrCreateNode("robodog").GetOrCreateNode("character");
                MigrateInventories(robodogChar.GetOrCreateNode("inventories"));
                MigrateEquipment(robodogChar);
            }
            if (_removeFromInbox)
            {
                _itemsCountToCompensate += MigrateInbox(node);
            }
            if (_itemsCountToCompensate > 0)
            {
                Compensate(node, _itemsCountToCompensate);
            }
        }

        // PORTED_RVA: 0x5ff5914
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

        // PORTED_RVA: 0x5ff5d70
        private void MigrateNewTraders(IDictionary<string, object> playerNode)
        {
            var traders = playerNode.GetOrCreateNode("traders");
            foreach (var key in traders.Keys)
            {
                MigrateInventories(traders.GetNode(key).GetOrCreateNode("inventories"));
            }
        }

        // PORTED_RVA: 0x5ff5ce4
        private void MigrateOldTrader(IDictionary<string, object> playerNode)
        {
            MigrateInventories(playerNode.GetOrCreateNode("trader").GetOrCreateNode("inventories"));
        }

        // PORTED_RVA: 0x5ff59f8
        private void MigrateCharacters(IDictionary<string, object> charactersItemsNode)
        {
            foreach (var kvp in charactersItemsNode)
            {
                MigrateCharacter(charactersItemsNode.GetNode(kvp.Key).GetOrCreateNode("item"));
            }
        }

        // PORTED_RVA: 0x5ff60f8
        private void MigrateCharacter(IDictionary<string, object> characterNode)
        {
            MigrateInventories(characterNode.GetOrCreateNode("inventories"));
            MigrateEquipment(characterNode);
        }

        // PORTED_RVA: 0x5ff53a0
        private void MigrateInventories(IDictionary<string, object> inventoriesNode)
        {
            foreach (var invKvp in inventoriesNode)
            {
                var cells = inventoriesNode.GetNode(invKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    _itemsCountToCompensate += MigrateCell(cells.GetNode(cellKvp.Key));
                }
            }
        }

        // PORTED_RVA: 0x5ff6174
        protected virtual void MigrateEquipment(IDictionary<string, object> characterNode)
        {
            var equip = characterNode.GetOrCreateNode("equip");
            foreach (var equipKvp in equip)
            {
                var cells = equip.GetNode(equipKvp.Key).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKvp in cells)
                {
                    _itemsCountToCompensate += MigrateCell(cells.GetNode(cellKvp.Key));
                }
            }
        }

        protected abstract int MigrateCell(IDictionary<string, object> cellNode);

        protected abstract int MigrateInbox(IDictionary<string, object> node);

        protected abstract void Compensate(IDictionary<string, object> node, int migratedCellsCount);
    }
}
