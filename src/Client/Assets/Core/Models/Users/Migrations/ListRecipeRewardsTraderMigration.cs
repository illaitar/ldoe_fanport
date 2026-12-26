// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ListRecipeRewardsTraderMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ListRecipeRewardsTraderMigration : Migration
    {
        // PORTED_RVA: 0x5ff6b50
        public ListRecipeRewardsTraderMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5ff6b58
        public override void Migrate(IDictionary<string, object> node)
        {
            MigrateTraders(node.GetNode("player"));
        }

        // PORTED_RVA: 0x5ff6bbc
        private void MigrateTraders(IDictionary<string, object> playerNode)
        {
            if (playerNode.ContainsKey("trader"))
            {
                MigrateOldTrader(playerNode);
            }
            else
            {
                MigrateNewTraders(playerNode);
            }
        }

        // PORTED_RVA: 0x5ff6ce0
        private void MigrateNewTraders(IDictionary<string, object> playerNode)
        {
            var traders = playerNode.GetOrCreateNode("traders");
            foreach (var key in traders.Keys)
            {
                MigrateTrader(traders.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5ff6c90
        private void MigrateOldTrader(IDictionary<string, object> playerNode)
        {
            MigrateTrader(playerNode.TryGetNode("trader"));
        }

        // PORTED_RVA: 0x5ff7028
        private static void MigrateTrader(IDictionary<string, object> traderNode)
        {
            if (traderNode.Count == 0)
            {
                return;
            }
            if (!traderNode.TryGetValue("recipe_rewards", out var rewardsObj) || !(rewardsObj is IList<object> rewards))
            {
                rewards = new List<object>();
                traderNode["recipe_rewards"] = rewards;
            }
            if (traderNode.TryGetValue("recipe_reward", out var rewardObj) && rewardObj is IDictionary<string, object> rewardDict)
            {
                rewards.Add(rewardDict);
                traderNode.Remove("recipe_reward");
            }
        }
    }
}
