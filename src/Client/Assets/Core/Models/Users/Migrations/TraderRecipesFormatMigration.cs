// PORTED_CLASS: Assets.Core.Models.Users.Migrations.TraderRecipesFormatMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class TraderRecipesFormatMigration : Migration
    {
        // PORTED_RVA: 0x60364f0
        public TraderRecipesFormatMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x60364f8
        public override void Migrate(IDictionary<string, object> node)
        {
            MigrateTraders(node.GetNode("player"));
        }

        // PORTED_RVA: 0x6036560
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

        // PORTED_RVA: 0x603669c
        private void MigrateNewTraders(IDictionary<string, object> playerNode)
        {
            IDictionary<string, object> traders = playerNode.GetOrCreateNode("traders");
            foreach (string key in traders.Keys)
            {
                MigrateTrader(traders.GetNode(key));
            }
        }

        // PORTED_RVA: 0x6036644
        private void MigrateOldTrader(IDictionary<string, object> playerNode)
        {
            MigrateTrader(playerNode.GetOrCreateNode("trader"));
        }

        // PORTED_RVA: 0x60369ec
        private void MigrateTrader(IDictionary<string, object> traderNode)
        {
            if (traderNode.Count < 1)
            {
                return;
            }

            IList<object> prices = traderNode.GetArray("recipe_prices");
            for (int i = 0; i < prices.Count; i++)
            {
                IList<object> oldPrice = (IList<object>)prices[i];
                prices[i] = new Dictionary<string, object>
                {
                    { "type", "durability" },
                    { "stack_id", oldPrice[0] },
                    { "amount", oldPrice[1] },
                    { "durability", 0 }
                };
            }

            IList<object> oldReward = traderNode.GetArray("recipe_reward");
            traderNode["recipe_reward"] = new Dictionary<string, object>
            {
                { "type", "durability" },
                { "stack_id", oldReward[0] },
                { "amount", oldReward[1] },
                { "durability", 0 }
            };
        }
    }
}
