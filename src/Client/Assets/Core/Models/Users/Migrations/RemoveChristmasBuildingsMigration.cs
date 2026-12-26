// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveChristmasBuildingsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveChristmasBuildingsMigration : Migration
    {
        private readonly HashSet<string> _items;

        // PORTED_RVA: 0x6015154
        public RemoveChristmasBuildingsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _items = node.GetHashSetString("items");
        }

        // PORTED_RVA: 0x60151dc
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                var locationNode = locationsNode.GetNode(locationKey);
                var itemsNode = locationNode
                    .GetOrCreateNode("builder")
                    .GetOrCreateNode("furnitures")
                    .GetOrCreateNode("items");

                foreach (var itemKey in itemsNode.Keys)
                {
                    var furnitureNode = itemsNode.GetNode(itemKey);
                    var descriptionId = furnitureNode.GetString("description_id", "");
                    if (_items.Contains(descriptionId))
                    {
                        furnitureNode["description_id"] = "furniture_junk_heap";
                        var oldBuilding = furnitureNode.GetOrCreateNode("building");
                        furnitureNode["building"] = new Dictionary<string, object>
                        {
                            ["x"] = oldBuilding["x"],
                            ["y"] = oldBuilding["y"],
                            ["rotation"] = 0
                        };
                    }
                }
            }
        }
    }
}
