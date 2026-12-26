// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ConvertDogsWorkbenchColorMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ConvertDogsWorkbenchColorMigration : Migration
    {
        private readonly string _furnitureDescriptionId = "workbench_dog_enclosure";
        private readonly Dictionary<string, Tuple<string, string>> _items;
        private readonly HashSet<string> _charactersDescriptions;

        // PORTED_RVA: 0x5fdc9ec
        public ConvertDogsWorkbenchColorMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            var itemsNode = node.TryGetNode("items");
            _items = new Dictionary<string, Tuple<string, string>>();
            foreach (var kvp in itemsNode)
            {
                var itemNode = (IDictionary<string, object>)kvp.Value;
                _items[kvp.Key] = new Tuple<string, string>(itemNode.GetString("old_color", ""), itemNode.GetString("new_color", ""));
            }
            _charactersDescriptions = node.GetHashSetString("dog_characters");
        }

        // PORTED_RVA: 0x5fdceec
        public override void Migrate(IDictionary<string, object> node)
        {
            MigratePlayerInventories(node);
            MigrateLocationsCharacters(node);
            MigrateWorkbench(node);
        }

        // PORTED_RVA: 0x5fdd364
        private void MigrateWorkbench(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            var home = locations.GetOrCreateNode("home");
            var builder = home.GetOrCreateNode("builder");
            var furnitures = builder.GetOrCreateNode("furnitures");
            var items = furnitures.GetOrCreateNode("items");
            foreach (var key in items.Keys)
            {
                var furniture = items.GetNode(key);
                if (furniture.GetString("description_id", "") == _furnitureDescriptionId)
                {
                    var building = furniture.GetOrCreateNode("building");
                    var workbench = building.GetOrCreateNode("workbench");
                    var inventories = workbench.GetOrCreateNode("inventories");
                    MigrateInventories(inventories);
                    workbench["inventories"] = inventories;
                    building["workbench"] = workbench;
                    furniture["building"] = building;
                    items[key] = furniture;
                    furnitures["items"] = items;
                    builder["furnitures"] = furnitures;
                    home["builder"] = builder;
                    locations["home"] = home;
                    node["locations"] = locations;
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5fdd004
        private void MigrateLocationsCharacters(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            foreach (var key in locations.Keys)
            {
                MigrateLocation(locations.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5fde6f0
        private void MigrateLocation(IDictionary<string, object> locationNode)
        {
            var items = locationNode.GetOrCreateNode("characters").GetOrCreateNode("items");
            foreach (var key in items.Keys)
            {
                var character = items.GetNode(key);
                string descriptionId = character.GetString("description_id", "");
                if (_charactersDescriptions.Contains(descriptionId))
                {
                    MigrateInventories(character.GetOrCreateNode("item").GetOrCreateNode("inventories"));
                }
            }
        }

        // PORTED_RVA: 0x5fdcf20
        private void MigratePlayerInventories(IDictionary<string, object> node)
        {
            var playerInventories = node.GetOrCreateNode("player").TryGetNode("player_inventories");
            MigrateInventories(playerInventories.TryGetNode("pets_walk_around"));
            var petsWithYou = playerInventories.TryGetNode("pets_with_you");
            MigrateInventories(petsWithYou);
        }

        // PORTED_RVA: 0x5fddce4
        private void MigrateInventories(IDictionary<string, object> inventoriesNode)
        {
            foreach (var key in inventoriesNode.Keys)
            {
                var invNode = inventoriesNode.GetNode(key);
                var inventory = invNode.GetOrCreateNode("inventory");
                var cells = inventory.GetOrCreateNode("cells");
                foreach (var cellKey in cells.Keys)
                {
                    var cellNode = cells.GetNode(cellKey);
                    string stackId = cellNode.GetString("stack_id", "");
                    var stackNode = cellNode.GetOrCreateNode("stack");
                    string color = stackNode.GetString("color", "");
                    if (_items.ContainsKey(stackId) && color == _items[stackId].Item1)
                    {
                        stackNode["color"] = _items[stackId].Item2;
                        cellNode["stack"] = stackNode;
                    }
                }
                inventory["cells"] = cells;
                invNode["inventory"] = inventory;
            }
        }
    }
}
