// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.ResourcesMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Comprasion;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class ResourcesMigrationRequirement : MigrationRequirement
    {
        private readonly string _resourceId;
        private readonly double _amount;
        private readonly IComparison _comparison;

        // PORTED_RVA: 0x6049760
        public ResourcesMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _resourceId = descrNode.GetString("resource_id", "");
            _amount = descrNode.GetDouble("amount", 0d);
            _comparison = BuildTyped<IComparison>(descrNode.GetNode("operation"));
        }

        // PORTED_RVA: 0x6049880
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            double value = MigrationHelper.GetResourceValue(node, _resourceId);
            return _comparison.Check(value, _amount);
        }
    }
}
