// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RepairHeavyloadMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RepairHeavyloadMigration : Migration
    {
        // PORTED_RVA: 0x60257ac
        public RepairHeavyloadMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x60257dc
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var characterNode = playerNode.GetOrCreateNode("character");
            var stackId = characterNode
                .GetOrCreateNode("equip")
                .GetOrCreateNode("0")
                .GetOrCreateNode("inventory")
                .GetOrCreateNode("cells")
                .GetOrCreateNode("0")
                .GetString("stack_id", "");

            var heavyloadNode = characterNode.GetOrCreateNode("states").GetOrCreateNode("heavyload");
            heavyloadNode["activated"] = stackId == "minigun";
        }
    }
}
