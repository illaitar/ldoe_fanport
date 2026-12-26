// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveChristmasItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveChristmasItemsMigration : Migration
    {
        private readonly Descriptions<IFurnitureBuildingDescription> _furnitureDescriptions;
        private readonly HashSet<string> _items;

        // PORTED_RVA: 0x6015b34
        public RemoveChristmasItemsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _furnitureDescriptions = context.References.BuilderFurnitures;
            _items = new HashSet<string>(node.GetStringList("items"));
        }

        // PORTED_RVA: 0x6015c24
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                var locationNode = locationsNode.GetNode(locationKey);
                var charItems = locationNode.GetOrCreateNode("characters").GetOrCreateNode("items");
                foreach (var charKey in charItems.Keys)
                {
                    var charNode = charItems.GetNode(charKey).GetOrCreateNode("item");
                    ClearInventories(charNode.GetOrCreateNode("inventories"));
                    ClearInventories(charNode.GetOrCreateNode("equip"));
                }

                var furnitureItems = locationNode.GetOrCreateNode("builder").GetOrCreateNode("furnitures").GetOrCreateNode("items");
                foreach (var furnitureKey in furnitureItems.Keys)
                {
                    var furnitureNode = furnitureItems.GetNode(furnitureKey);
                    var descriptionId = furnitureNode.GetString("description_id", "");
                    if (_furnitureDescriptions.TryGetValue(descriptionId, out var furnitureDescription))
                    {
                        if (furnitureDescription.Type == "container")
                        {
                            ClearInventories(furnitureNode.GetOrCreateNode("building").GetOrCreateNode("inventories"));
                        }
                        else if (furnitureDescription.Type == "workbench")
                        {
                            var workbenchNode = furnitureNode.GetOrCreateNode("building").GetOrCreateNode("workbench");
                            ClearInventories(workbenchNode.GetOrCreateNode("input_inventories"));
                            ClearInventories(workbenchNode.GetOrCreateNode("output_inventories"));
                            ClearInventories(workbenchNode.GetOrCreateNode("fuel_inventories"));
                        }
                    }
                }

                var transportItems = locationNode.GetOrCreateNode("transports").GetOrCreateNode("items");
                foreach (var transportKey in transportItems.Keys)
                {
                    var transportNode = transportItems.GetNode(transportKey).GetOrCreateNode("item");
                    ClearInventories(transportNode.GetOrCreateNode("inventories"));
                    ClearInventories(transportNode.GetOrCreateNode("slots"));
                }

                var lootItems = locationNode.GetOrCreateNode("loot_objects").GetOrCreateNode("items");
                foreach (var lootKey in lootItems.Keys)
                {
                    var lootNode = lootItems.GetNode(lootKey).GetOrCreateNode("item");
                    ClearInventories(lootNode.GetOrCreateNode("inventories"));
                }
            }
        }

        // PORTED_RVA: 0x6016da0
        private void ClearInventories(IDictionary<string, object> inventories)
        {
            foreach (var inventoryPair in inventories)
            {
                var inventoryEntry = inventories.GetNode(inventoryPair.Key);
                var cellsNode = inventoryEntry.GetNode("inventory").GetNode("cells");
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
