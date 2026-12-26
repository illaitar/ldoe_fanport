// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RaidersQuestsExtensionMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RaidersQuestsExtensionMigration : Migration
    {
        // PORTED_RVA: 0x6007860
        public RaidersQuestsExtensionMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x6007890
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var resourcesNode = playerNode.GetOrCreateNode("resources");

            var q0 = resourcesNode.GetOrCreateNode("raid_quest_0_activate");
            q0["amount"] = 1;
            resourcesNode["raid_quest_0_activate"] = q0;

            var q1 = resourcesNode.GetOrCreateNode("raid_quest_1_activate");
            q1["amount"] = 1;
            resourcesNode["raid_quest_1_activate"] = q1;

            var q2 = resourcesNode.GetOrCreateNode("raid_quest_2_activate");
            q2["amount"] = 1;
            resourcesNode["raid_quest_2_activate"] = q2;

            var q3 = resourcesNode.GetOrCreateNode("raid_quest_3_activate");
            q3["amount"] = 1;
            resourcesNode["raid_quest_3_activate"] = q3;

            var q4 = resourcesNode.GetOrCreateNode("raid_quest_4_activate");
            q4["amount"] = 1;
            resourcesNode["raid_quest_4_activate"] = q4;

            playerNode["resources"] = resourcesNode;
        }
    }
}
