// PORTED_CLASS: Assets.Core.Models.Users.Migrations.CleanupMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class CleanupMigration : Migration
    {
        private delegate bool FilterDelegate(IDictionary<string, object> node, HashSet<string> items);

        private readonly HashSet<string> _lootObjects;
        private readonly HashSet<string> _resourceObjects;
        private readonly HashSet<string> _avatars;
        private readonly HashSet<string> _stacks;

        // PORTED_RVA: 0x5fccf30
        public CleanupMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _lootObjects = new HashSet<string>(node.GetStringList("loot_objects"));
            _resourceObjects = new HashSet<string>(node.GetStringList("resource_objects"));
            _avatars = new HashSet<string>(node.GetStringList("avatars"));
            _stacks = new HashSet<string>(node.GetStringList("stacks"));
        }

        // PORTED_RVA: 0x5fcd10c
        public override void Migrate(IDictionary<string, object> node)
        {
            if (_stacks.Count > 0)
            {
                var player = node.GetOrCreateNode("player");
                RemoveFromInventory(player.GetOrCreateNode("character").GetOrCreateNode("inventories"));
                var transport = player.GetOrCreateNode("transport");
                foreach (var key in transport.Keys)
                {
                    var transportNode = transport.GetNode(key);
                    RemoveFromInventory(transportNode.GetOrCreateNode("slots"));
                    RemoveFromInventory(transportNode.GetOrCreateNode("inventories"));
                }
                var playerInventories = player.GetOrCreateNode("player_inventories");
                foreach (var key in playerInventories.Keys)
                {
                    RemoveFromInventory(playerInventories.GetNode(key));
                }
            }
            var locations = node.GetOrCreateNode("locations");
            foreach (var key in locations.Keys)
            {
                var locationNode = locations.GetNode(key);
                if (_lootObjects.Count > 0)
                {
                    RemoveFromIndexedCollection(locationNode, "loot_objects", _lootObjects, DescriptionIdFilter);
                }
                if (_resourceObjects.Count > 0)
                {
                    RemoveFromIndexedCollection(locationNode, "resource_objects", _resourceObjects, DescriptionIdFilter);
                }
                if (_avatars.Count > 0)
                {
                    RemoveFromIndexedCollection(locationNode, "characters", _avatars, AvatarIdFilter);
                }
                if (_stacks.Count > 0)
                {
                    RemoveFromInventories(locationNode);
                }
            }
        }

        // PORTED_RVA: 0x5fcec00
        private void RemoveFromInventories(IDictionary<string, object> locationNode)
        {
            var lootItems = locationNode.GetNode("loot_objects").GetNode("items");
            foreach (var key in lootItems.Keys)
            {
                RemoveFromInventory(lootItems.GetNode(key).GetNode("item").GetNode("inventories"));
            }
            var furnitureItems = locationNode.GetNode("builder").GetNode("furnitures").GetNode("items");
            foreach (var key in furnitureItems.Keys)
            {
                var building = furnitureItems.GetNode(key).GetNode("building");
                if (building.ContainsKey("inventories"))
                {
                    RemoveFromInventory(building.GetNode("inventories"));
                }
                if (building.ContainsKey("workbench"))
                {
                    var workbench = building.GetNode("workbench");
                    RemoveFromInventory(workbench.GetNode("input_inventories"));
                    RemoveFromInventory(workbench.GetNode("output_inventories"));
                    RemoveFromInventory(workbench.GetOrCreateNode("fuel_inventories"));
                }
            }
            var characterItems = locationNode.GetNode("characters").GetNode("items");
            foreach (var key in characterItems.Keys)
            {
                RemoveFromInventory(characterItems.GetNode(key).GetNode("item").GetNode("inventories"));
            }
            var transportItems = locationNode.GetOrCreateNode("transports").GetOrCreateNode("items");
            foreach (var key in transportItems.Keys)
            {
                var item = transportItems.GetNode(key).GetNode("item");
                RemoveFromInventory(item.GetNode("slots"));
                RemoveFromInventory(item.GetNode("inventories"));
            }
        }

        // PORTED_RVA: 0x5fcdc70
        private void RemoveFromInventory(IDictionary<string, object> inventoryNode)
        {
            foreach (var key in inventoryNode.Keys)
            {
                var cells = inventoryNode.GetNode(key).GetNode("inventory").GetNode("cells");
                var toClear = new List<string>();
                foreach (var cellKey in cells.Keys)
                {
                    string stackId = cells.GetNode(cellKey).GetString("stack_id", "");
                    if (_stacks.Contains(stackId))
                    {
                        toClear.Add(cellKey);
                    }
                }
                foreach (var cellKey in toClear)
                {
                    cells[cellKey] = new Dictionary<string, object>();
                }
            }
        }

        // PORTED_RVA: 0x5fce6b8
        private void RemoveFromIndexedCollection(IDictionary<string, object> node, string collectionId, HashSet<string> items, FilterDelegate filter)
        {
            var collectionItems = node.TryGetNode(collectionId).TryGetNode("items");
            var toRemove = new HashSet<string>();
            foreach (var key in collectionItems.Keys)
            {
                if (filter(collectionItems.GetNode(key), items))
                {
                    toRemove.Add(key);
                }
            }
            foreach (var key in toRemove)
            {
                collectionItems.Remove(key);
            }
        }

        // PORTED_RVA: 0x5fcfb00
        private bool DescriptionIdFilter(IDictionary<string, object> node, HashSet<string> items)
        {
            return items.Contains(node.GetString("description_id", ""));
        }

        // PORTED_RVA: 0x5fcfb9c
        private bool AvatarIdFilter(IDictionary<string, object> node, HashSet<string> items)
        {
            return items.Contains(node.GetNode("item").GetString("avatar_id", ""));
        }
    }
}
