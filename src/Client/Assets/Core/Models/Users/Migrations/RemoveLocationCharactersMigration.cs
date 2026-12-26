// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveLocationCharactersMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveLocationCharactersMigration : Migration
    {
        private readonly HashSet<string> _descriptionIds;
        private readonly HashSet<string> _locations;

        // PORTED_RVA: 0x601ee20
        public RemoveLocationCharactersMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _descriptionIds = node.GetHashSetString("description_ids");
            _locations = node.GetHashSetString("locations");
        }

        // PORTED_RVA: 0x601eee4
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.TryGetNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                if (_locations.Count >= 1 && !_locations.Contains(locationKey))
                {
                    continue;
                }

                var locationNode = locationsNode.GetNode(locationKey);
                var itemsNode = locationNode.TryGetNode("characters").TryGetNode("items");
                var keysToRemove = new List<string>();
                foreach (var itemKey in itemsNode.Keys)
                {
                    var itemNode = itemsNode.GetNode(itemKey);
                    var descriptionId = itemNode.GetString("description_id", "");
                    if (_descriptionIds.Contains(descriptionId))
                    {
                        keysToRemove.Add(itemKey);
                    }
                }

                foreach (var key in keysToRemove)
                {
                    itemsNode.Remove(key);
                }
            }
        }
    }
}
