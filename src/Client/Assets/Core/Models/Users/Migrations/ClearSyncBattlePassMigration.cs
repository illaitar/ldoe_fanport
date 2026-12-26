// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ClearSyncBattlePassMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ClearSyncBattlePassMigration : Migration
    {
        // PORTED_RVA: 0x5fcfcc4
        public ClearSyncBattlePassMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5fcfccc
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            if (player.ContainsKey("sync_battle_pass"))
            {
                player.Remove("sync_battle_pass");
            }
        }
    }
}
