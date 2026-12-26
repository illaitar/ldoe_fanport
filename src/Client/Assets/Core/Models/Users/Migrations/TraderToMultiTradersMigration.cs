// PORTED_CLASS: Assets.Core.Models.Users.Migrations.TraderToMultiTradersMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class TraderToMultiTradersMigration : Migration
    {
        // PORTED_RVA: 0x6037038
        public TraderToMultiTradersMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x6037040
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> playerNode = node.GetNode("player");
            if (!playerNode.ContainsKey("trader"))
            {
                return;
            }

            IDictionary<string, object> traderNode = playerNode.GetOrCreateNode("trader");
            playerNode.Remove("trader");
            IDictionary<string, object> tradersNode = playerNode.GetOrCreateNode("traders");
            playerNode["traders"] = tradersNode;
            tradersNode["common"] = traderNode;
        }
    }
}
