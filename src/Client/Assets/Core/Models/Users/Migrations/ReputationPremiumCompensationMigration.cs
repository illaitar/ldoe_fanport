// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReputationPremiumCompensationMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ReputationPremiumCompensationMigration : Migration
    {
        private readonly struct LevelCompensation
        {
            // PORTED_RVA: 0x602b3e8
            public IReadOnlyList<MigrationsInboxItemInfo> InboxItems { get; }
            // PORTED_RVA: 0x602b3f0
            public IDictionary<string, double> Resources { get; }

            // PORTED_RVA: 0x602a414
            public LevelCompensation(IDictionary<string, object> node)
            {
                var inboxItems = new List<MigrationsInboxItemInfo>();
                foreach (var itemNode in node.GetNodeList("shop_inbox_items"))
                {
                    inboxItems.Add(new MigrationsInboxItemInfo(itemNode));
                }

                InboxItems = inboxItems;
                Resources = node.GetDictionaryStringDouble("resources");
            }
        }

        private readonly string _eventModelId;
        private readonly Dictionary<int, LevelCompensation> _levels = new Dictionary<int, LevelCompensation>();

        // PORTED_RVA: 0x6029fdc
        public ReputationPremiumCompensationMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _eventModelId = node.GetString("event_model_id", "");
            var levelsNode = node.GetNode("levels");
            foreach (var pair in levelsNode)
            {
                _levels.Add(Convert.ToInt32(pair.Key), new LevelCompensation(pair.Value.AsNode()));
            }
        }

        // PORTED_RVA: 0x602a808
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var storagesNode = playerNode.TryGetNode("player_storages");
            var eventModelsNode = storagesNode.TryGetNode("event_models");
            if (!eventModelsNode.ContainsKey(_eventModelId))
            {
                return;
            }

            var modelNode = eventModelsNode.GetNode(_eventModelId).TryGetNode("model");
            if (modelNode.GetInt("has_premium", -1) <= 0)
            {
                return;
            }

            var claimedIndexes = new HashSet<int>(modelNode.GetIntList("claimed_regular_reward_indexes"));
            var inboxItems = new List<MigrationsInboxItemInfo>();
            var resources = new Dictionary<string, double>();

            foreach (var (levelIndex, levelCompensation) in _levels)
            {
                if (claimedIndexes.Add(levelIndex))
                {
                    inboxItems.AddRange(levelCompensation.InboxItems);
                    foreach (var (resourceId, resourceAmount) in levelCompensation.Resources)
                    {
                        resources[resourceId] = resourceAmount + resources.GetValue<double>(resourceId);
                    }
                }
            }

            modelNode["claimed_regular_reward_indexes"] = claimedIndexes.OrderBy(index => index).ToList();
            if (inboxItems.Count > 0)
            {
                MigrationHelper.AddToShopInboxItems(Context, node, inboxItems);
            }

            AddResources(playerNode, resources);
        }

        // PORTED_RVA: 0x602b110
        private static void AddResources(IDictionary<string, object> player, Dictionary<string, double> resources)
        {
            if (resources.Count == 0)
            {
                return;
            }

            var resourcesNode = player.GetOrCreateNode("resources", true);
            foreach (var (resourceId, resourceAmount) in resources)
            {
                var resourceNode = resourcesNode.GetOrCreateNode(resourceId, true);
                var currentAmount = resourceNode.GetDouble("amount", 0.0);
                resourceNode["amount"] = resourceAmount + currentAmount;
            }
        }
    }
}
