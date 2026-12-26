// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.OrMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public class OrMigrationRequirement : MigrationRequirement
    {
        private readonly List<IMigrationRequirement> _requirements;

        // PORTED_RVA: 0x6048f40
        public OrMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            IList<IDictionary<string, object>> reqNodes = descrNode.GetNodeList("requirements");
            _requirements = new List<IMigrationRequirement>(reqNodes.Count);
            foreach (IDictionary<string, object> reqNode in reqNodes)
            {
                _requirements.Add(BuildTyped<IMigrationRequirement>(reqNode));
            }
        }

        // PORTED_RVA: 0x6049378
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            return _requirements.Any(requirement => requirement.Check(context, node));
        }
    }
}
