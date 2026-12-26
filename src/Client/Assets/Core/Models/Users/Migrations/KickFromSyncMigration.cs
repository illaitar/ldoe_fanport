// PORTED_CLASS: Assets.Core.Models.Users.Migrations.KickFromSyncMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class KickFromSyncMigration : Migration
    {
        // PORTED_RVA: 0x5ff61dc
        public KickFromSyncMigration(IDictionary<string, object> migrationNode, MigrationContext context) : base(migrationNode, context)
        {
        }

        // PORTED_RVA: 0x5ff61e4
        public override void Migrate(IDictionary<string, object> saveNode)
        {
            saveNode.GetOrCreateNode("player")
                .GetOrCreateNode("character")
                .GetOrCreateNode("states")
                .GetOrCreateNode("is_sync")["activated"] = false;
        }
    }
}
