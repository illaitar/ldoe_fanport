// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReplaceBrokenBuildingsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ReplaceBrokenBuildingsMigration : Migration
    {
        private readonly Dictionary<string, string> _replacedBuildings;
        private readonly List<string> _replacedBuildingsKeys;

        // PORTED_RVA: 0x6026320
        public ReplaceBrokenBuildingsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _replacedBuildings = new Dictionary<string, string>
            {
                { "broken_wall", "simple" },
                { "broken_door", "door" },
                { "furniture_junk_heap", "furniture_spikes" }
            };
            _replacedBuildingsKeys = _replacedBuildings.Keys.ToList();
        }

        // PORTED_RVA: 0x60264e4
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                var locationNode = locationsNode.GetNode(locationKey);
                var builderNode = locationNode.GetOrCreateNode("builder");
                ReplaceBuildingsInCollection(builderNode.GetOrCreateNode("walls").GetOrCreateNode("items"));
                ReplaceBuildingsInCollection(builderNode.GetOrCreateNode("furnitures").GetOrCreateNode("items"));
            }
        }

        // PORTED_RVA: 0x60268b4
        private void ReplaceBuildingsInCollection(IDictionary<string, object> items)
        {
            foreach (var itemKey in items.Keys)
            {
                var itemNode = items.GetNode(itemKey);
                var descriptionId = itemNode.GetString("description_id", "");
                if (_replacedBuildingsKeys.Contains(descriptionId))
                {
                    itemNode["description_id"] = _replacedBuildings[descriptionId];
                    var buildingNode = itemNode.GetOrCreateNode("building");
                    buildingNode["broken"] = true;
                }
            }
        }
    }
}
