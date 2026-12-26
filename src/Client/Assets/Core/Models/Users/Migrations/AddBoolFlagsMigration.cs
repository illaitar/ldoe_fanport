// PORTED_CLASS: Assets.Core.Models.Users.Migrations.AddBoolFlagsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class AddBoolFlagsMigration : Migration
    {
        private readonly List<string> _boolFlagsToAdd;

        // PORTED_RVA: 0x5fb8b04
        public AddBoolFlagsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _boolFlagsToAdd = node.GetStringList("bool_flags");
        }

        // PORTED_RVA: 0x5fb8b84
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> playerNode = node.GetNode("player");
            HashSet<string> flags = playerNode.GetHashSetString("bool_flags");
            flags.UnionWith(_boolFlagsToAdd);
            playerNode["bool_flags"] = flags.ToList<object>();
        }
    }
}
