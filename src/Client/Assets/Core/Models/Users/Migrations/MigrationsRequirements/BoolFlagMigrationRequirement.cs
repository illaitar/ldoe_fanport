// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.BoolFlagMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class BoolFlagMigrationRequirement : MigrationRequirement
    {
        private readonly string _flagId;

        // PORTED_RVA: 0x6048350
        public BoolFlagMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _flagId = descrNode.GetString("flag", "");
        }

        // PORTED_RVA: 0x60483dc
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            return MigrationHelper.GetBoolFlagValue(node, _flagId);
        }
    }
}
