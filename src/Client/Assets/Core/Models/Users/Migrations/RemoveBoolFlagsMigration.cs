// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveBoolFlagsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveBoolFlagsMigration : Migration
    {
        private List<string> _boolFlagsToRemove = new List<string>();
        private string _flagParameter = "bool_flags";

        // PORTED_RVA: 0x6014628
        public RemoveBoolFlagsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _boolFlagsToRemove = node.GetStringList("bool_flags");
        }

        // PORTED_RVA: 0x6014718
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            if (playerNode.ContainsKey(_flagParameter))
            {
                var flags = playerNode.GetStringList(_flagParameter);
                foreach (var flag in _boolFlagsToRemove)
                {
                    flags.Remove(flag);
                }

                playerNode[_flagParameter] = flags.ToList<object>();
            }
        }
    }
}
