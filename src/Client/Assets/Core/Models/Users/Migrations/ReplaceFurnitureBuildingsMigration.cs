// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReplaceFurnitureBuildingsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ReplaceFurnitureBuildingsMigration : Migration
    {
        private readonly IDictionary<string, string> _buildings = new Dictionary<string, string>();

        // PORTED_RVA: 0x60279bc
        public ReplaceFurnitureBuildingsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var buildingsNode = node.GetNode("buildings");
            foreach (var key in buildingsNode.Keys)
            {
                _buildings[key] = buildingsNode.GetString(key, "");
            }
        }

        // PORTED_RVA: 0x6027e28
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.TryGetNode("locations");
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
                    if (_buildings.ContainsKey(descriptionId))
                    {
                        furnitureNode["description_id"] = _buildings[descriptionId];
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
