// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.MigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public abstract class MigrationRequirement : IMigrationRequirement
    {
        // PORTED_RVA: 0x6048dd0
        public string Type { get; }

        // PORTED_RVA: 0x6047f10
        protected MigrationRequirement(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", "");
        }

        // PORTED_RVA: 0x6048dd8
        public bool Check(MigrationContext context, IDictionary<string, object> node)
        {
            return OnCheck(context, node);
        }

        protected abstract bool OnCheck(MigrationContext context, IDictionary<string, object> node);

        // PORTED_RVA: 0x67402d8
        protected T BuildTyped<T>(IDictionary<string, object> rawData)
        {
            return FactoryManager.Factory.Build<T>(rawData.GetString("type", ""), rawData);
        }
    }
}
