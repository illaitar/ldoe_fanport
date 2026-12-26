// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RecountDogEnclosureConsumptionMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RecountDogEnclosureConsumptionMigration : Migration
    {
        private readonly ITsNow _tsNow;

        // PORTED_RVA: 0x600b0e8
        public RecountDogEnclosureConsumptionMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _tsNow = context.TsNow;
        }

        // PORTED_RVA: 0x600b130
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            var homeNode = locationsNode.GetOrCreateNode("home");
            var builderNode = homeNode.GetOrCreateNode("builder");
            var furnituresNode = builderNode.GetOrCreateNode("furnitures");
            var itemsNode = furnituresNode.GetOrCreateNode("items");

            foreach (var itemPair in itemsNode)
            {
                var itemNode = itemsNode.GetNode(itemPair.Key);
                if (itemNode.GetString("description_id", "") == "workbench_dog_enclosure")
                {
                    var buildingNode = itemNode.GetOrCreateNode("building");
                    var workbenchNode = buildingNode.GetOrCreateNode("workbench");
                    var inventoriesNode = workbenchNode.GetOrCreateNode("inventories");
                    var inEnclosure = GetInventoryStacksAmount(inventoriesNode);

                    var playerNode = node.GetOrCreateNode("player");
                    var playerInventoriesNode = playerNode.GetOrCreateNode("player_inventories");
                    var petsWalkAround = playerInventoriesNode.GetOrCreateNode("pets_walk_around");
                    var walkAroundCount = GetInventoryStacksAmount(petsWalkAround);
                    var petsWithYou = playerInventoriesNode.GetOrCreateNode("pets_with_you");
                    var withYouCount = GetInventoryStacksAmount(petsWithYou);

                    var resourcesNode = playerNode.GetOrCreateNode("resources");
                    var feedTsNode = resourcesNode.GetOrCreateNode("dog_enclosure_feed_ts");
                    var feedTsAmount = feedTsNode.GetDouble("amount", 0.0);
                    var consumptionPerkNode = resourcesNode.GetOrCreateNode("dog_consumption_perk");
                    var perkAmount = consumptionPerkNode.GetDouble("amount", 0.0);

                    double multiplier = feedTsAmount <= _tsNow.Now ? 1.0 : 1.0 - perkAmount;
                    double consumption = multiplier * (walkAroundCount + inEnclosure + withYouCount);
                    workbenchNode["consumption"] = consumption;

                    var ts = workbenchNode.GetLong("ts", 0L);
                    var feed = workbenchNode.GetDouble("feed", 0.0);
                    double newFeedTs = consumption > 0.0 ? feed / consumption + ts : 0.0;
                    feedTsNode["amount"] = newFeedTs;
                    resourcesNode["dog_enclosure_feed_ts"] = feedTsNode;
                    playerNode["resources"] = resourcesNode;
                }
            }
        }

        // PORTED_RVA: 0x600bac0
        private int GetInventoryStacksAmount(IDictionary<string, object> inventoriesNode)
        {
            int total = 0;
            foreach (var inventoryPair in inventoriesNode)
            {
                var inventoryEntry = inventoriesNode.GetNode(inventoryPair.Key);
                var inventoryNode = inventoryEntry.GetOrCreateNode("inventory");
                var cellsNode = inventoryNode.GetOrCreateNode("cells");
                foreach (var cellPair in cellsNode)
                {
                    var cellNode = cellsNode.GetNode(cellPair.Key);
                    var stackId = cellNode.GetString("stack_id", "");
                    if (!string.IsNullOrEmpty(stackId))
                    {
                        total++;
                    }
                }
            }

            return total;
        }
    }
}
