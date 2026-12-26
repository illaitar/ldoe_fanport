// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.NotMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class NotMigrationRequirement : MigrationRequirement
    {
        private readonly IMigrationRequirement _requirement;

        // PORTED_RVA: 0x6048de4
        public NotMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IMigrationRequirement>(descrNode.GetNode("requirement"));
        }

        // PORTED_RVA: 0x6048e7c
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            return !_requirement.Check(context, node);
        }
    }
}
