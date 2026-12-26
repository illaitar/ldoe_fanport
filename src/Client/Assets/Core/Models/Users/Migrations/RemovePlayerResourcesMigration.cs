// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemovePlayerResourcesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemovePlayerResourcesMigration : Migration
    {
        private readonly List<string> _resources;

        // PORTED_RVA: 0x6020f2c
        public RemovePlayerResourcesMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _resources = node.GetStringList("resources");
        }

        // PORTED_RVA: 0x6020fb4
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            if (!playerNode.ContainsKey("resources"))
            {
                return;
            }

            var resourcesNode = playerNode.GetNode("resources");
            foreach (var resource in _resources)
            {
                resourcesNode.Remove(resource);
            }
        }
    }
}
