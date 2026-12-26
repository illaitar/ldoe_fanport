// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReputationClaimedRegularRewardsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ReputationClaimedRegularRewardsMigration : Migration
    {
        // PORTED_RVA: 0x6029aac
        public ReputationClaimedRegularRewardsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x6029ab4
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var playerStoragesNode = playerNode.GetOrCreateNode("player_storages");
            var eventModelsNode = playerStoragesNode.GetOrCreateNode("event_models");

            foreach (var eventModelKey in eventModelsNode.Keys)
            {
                var eventModelNode = eventModelsNode.GetNode(eventModelKey);
                var modelNode = eventModelNode.GetNode("model");
                if (modelNode.ContainsKey("claimed_regular_rewards_count"))
                {
                    var count = modelNode.GetInt("claimed_regular_rewards_count", 0);
                    modelNode["claimed_regular_reward_indexes"] = Enumerable.Range(0, count).ToList();
                }
            }
        }
    }
}
