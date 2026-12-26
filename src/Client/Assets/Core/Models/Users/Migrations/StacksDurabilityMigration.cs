// PORTED_CLASS: Assets.Core.Models.Users.Migrations.StacksDurabilityMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class StacksDurabilityMigration : InventoriesMigration
    {
        // PORTED_RVA: 0x6033bac
        public StacksDurabilityMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x6033bb4
        protected override int MigrateCell(IDictionary<string, object> cellNode)
        {
            var stackNode = cellNode.GetOrCreateNode("stack");
            if (stackNode.ContainsKey("durability") && stackNode.GetInt("durability", 0) == 0)
            {
                stackNode["durability"] = 1;
                cellNode["stack"] = stackNode;
            }

            return 0;
        }

        // PORTED_RVA: 0x6033dc4
        protected override int MigrateInbox(IDictionary<string, object> node)
        {
            return 0;
        }

        // PORTED_RVA: 0x6033dcc
        protected override void Compensate(IDictionary<string, object> node, int migratedCellsCount)
        {
        }
    }
}
