// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.AndMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class AndMigrationRequirement : MigrationRequirement
    {
        private readonly List<IMigrationRequirement> _requirements;

        // PORTED_RVA: 0x6047ad8
        public AndMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            IList<IDictionary<string, object>> reqNodes = descrNode.GetNodeList("requirements");
            _requirements = new List<IMigrationRequirement>(reqNodes.Count);
            foreach (IDictionary<string, object> reqNode in reqNodes)
            {
                _requirements.Add(BuildTyped<IMigrationRequirement>(reqNode));
            }
        }

        // PORTED_RVA: 0x6047f9c
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            return _requirements.All(requirement => requirement.Check(context, node));
        }
    }
}
