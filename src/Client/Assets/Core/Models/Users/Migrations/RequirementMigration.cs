// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RequirementMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Users.Migrations.MigrationsRequirements;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RequirementMigration : Migration
    {
        private readonly IMigrationRequirement _requirement;
        private readonly IMigration _migration;

        // PORTED_RVA: 0x602b470
        public RequirementMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var requirementNode = node.GetNode("requirement");
            _requirement = Context.Factory.Build<IMigrationRequirement>(requirementNode.GetString("type", ""), requirementNode);
            var migrationNode = node.GetNode("migration");
            _migration = Context.Factory.Build<IMigration>(migrationNode.GetString("type", ""), migrationNode, Context);
        }

        // PORTED_RVA: 0x602b6f0
        public override void Migrate(IDictionary<string, object> node)
        {
            if (_requirement.Check(Context, node))
            {
                _migration.Migrate(node);
            }
        }
    }
}
