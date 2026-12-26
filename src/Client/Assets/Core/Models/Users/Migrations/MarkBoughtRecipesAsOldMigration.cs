// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MarkBoughtRecipesAsOldMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class MarkBoughtRecipesAsOldMigration : Migration
    {
        // PORTED_RVA: 0x5ff9658
        public MarkBoughtRecipesAsOldMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5ff9660
        public override void Migrate(IDictionary<string, object> node)
        {
            var researches = node.TryGetNode("player").TryGetNode("researches").TryGetNode("researches");
            foreach (var key in researches.Keys)
            {
                var research = researches.GetNode(key);
                if (research.GetBool("is_bought", false))
                {
                    research["is_new"] = false;
                }
            }
        }
    }
}
