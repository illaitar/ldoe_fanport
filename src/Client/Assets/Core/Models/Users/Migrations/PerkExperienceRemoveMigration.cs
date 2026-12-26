// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PerkExperienceRemoveMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PerkExperienceRemoveMigration : Migration
    {
        // PORTED_RVA: 0x6000364
        public PerkExperienceRemoveMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x6000394
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var resourcesNode = playerNode.GetOrCreateNode("resources");
            var perkBoostNode = resourcesNode.GetOrCreateNode("perk_experience_boost_ts");
            var now = Context.TsNow.Now;
            var perkBoostTs = perkBoostNode.GetDouble("amount", 0.0);
            if (now < perkBoostTs)
            {
                var expBoostNode = resourcesNode.GetOrCreateNode("experience_boost_ts");
                var expBoostTs = expBoostNode.GetDouble("amount", 0.0);
                if (expBoostTs <= now)
                {
                    expBoostTs = now;
                }

                expBoostTs = perkBoostTs - now + expBoostTs;
                expBoostNode["amount"] = expBoostTs;
                resourcesNode["experience_boost_ts"] = expBoostNode;
            }

            resourcesNode.Remove("perk_experience_boost_ts");
        }
    }
}
