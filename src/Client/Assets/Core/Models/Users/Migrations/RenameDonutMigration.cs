// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RenameDonutMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RenameDonutMigration : Migration
    {
        // PORTED_RVA: 0x602524c
        public RenameDonutMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x602527c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var resourcesNode = playerNode.GetNode("resources");
            var donutNode = resourcesNode.GetOrCreateNode("donut");
            resourcesNode.Remove("donut");
            resourcesNode["temp_coins"] = donutNode;
        }
    }
}
