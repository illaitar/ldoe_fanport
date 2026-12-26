// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PostHaloweenMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PostHaloweenMigration : Migration
    {
        // PORTED_RVA: 0x60066d8
        public PostHaloweenMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x6006708
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var globalMapNode = playerNode.GetOrCreateNode("global_map");
            if (!globalMapNode.GetBool("inside_location", false))
            {
                return;
            }

            var locationId = globalMapNode.GetString("global_map_location_id", "");
            var locationsNode = node.GetOrCreateNode("locations");
            var locationNode = locationsNode.GetOrCreateNode(locationId);
            var keysToRemove = new List<string>();
            var lootObjectsNode = locationNode.GetOrCreateNode("loot_obejcts");
            var itemsNode = lootObjectsNode.GetOrCreateNode("items");

            foreach (var itemPair in itemsNode)
            {
                var itemNode = itemsNode.GetNode(itemPair.Key);
                var descriptionId = itemNode.GetString("description_id", "");
                if (descriptionId == "halloween_chest" || descriptionId == "fake_chest")
                {
                    keysToRemove.Add(itemPair.Key);
                }
            }

            foreach (var key in keysToRemove)
            {
                itemsNode.Remove(key);
            }
        }
    }
}
