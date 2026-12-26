// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveSpikesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveSpikesMigration : Migration
    {
        // PORTED_RVA: 0x6021c04
        public RemoveSpikesMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x6021c34
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            var homeNode = locationsNode.GetOrCreateNode("home");
            var spikeKeys = new List<string>();
            var itemsNode = homeNode
                .GetOrCreateNode("builder")
                .GetOrCreateNode("furnitures")
                .GetOrCreateNode("items");

            foreach (var itemPair in itemsNode)
            {
                var itemNode = itemsNode.GetNode(itemPair.Key);
                if (itemNode.GetString("description_id", "") == "furniture_spikes")
                {
                    spikeKeys.Add(itemPair.Key);
                }
            }

            int toRemoveCount = spikeKeys.Count - 300;
            var random = new Random();
            while (toRemoveCount > 0)
            {
                int index = random.Next(0, spikeKeys.Count);
                var key = spikeKeys[index];
                spikeKeys.RemoveAt(index);

                var furnitureNode = itemsNode.GetNode(key);
                furnitureNode["description_id"] = "furniture_junk_heap";
                furnitureNode.GetOrCreateNode("building")["rotation"] = 0;
                toRemoveCount--;
            }
        }
    }
}
