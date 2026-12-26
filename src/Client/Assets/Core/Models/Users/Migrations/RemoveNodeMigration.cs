// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveNodeMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveNodeMigration : Migration
    {
        // PORTED_RVA: 0x6020c7c
        private string _path { get; }

        // PORTED_RVA: 0x6020c84
        public RemoveNodeMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _path = node.GetString("path", "");
        }

        // PORTED_RVA: 0x6020d2c
        public override void Migrate(IDictionary<string, object> node)
        {
            var parts = _path.Split('/');
            var currentNode = node;
            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                if (i == parts.Length - 1)
                {
                    if (currentNode.ContainsKey(part))
                    {
                        currentNode.Remove(part);
                    }
                }
                else
                {
                    if (!currentNode.ContainsKey(part))
                    {
                        return;
                    }

                    currentNode = currentNode.GetNode(part);
                }
            }
        }
    }
}
