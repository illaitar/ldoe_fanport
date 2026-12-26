// PORTED_CLASS: Assets.Core.Models.Users.Migrations.SetPlayerResourcesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class SetPlayerResourcesMigration : Migration
    {
        private readonly Dictionary<string, double> _resources = new Dictionary<string, double>();

        // PORTED_RVA: 0x60324d0
        public SetPlayerResourcesMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var resourcesNode = node.GetNode("resources");
            foreach (var resourceKey in resourcesNode.Keys)
            {
                _resources[resourceKey] = resourcesNode.GetDouble(resourceKey, 0.0);
            }
        }

        // PORTED_RVA: 0x603285c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            if (!playerNode.ContainsKey("resources"))
            {
                return;
            }

            var resourcesNode = playerNode.GetNode("resources");
            foreach (var (resourceId, amount) in _resources)
            {
                var resourceNode = resourcesNode.GetOrCreateNode(resourceId, true);
                resourceNode["amount"] = amount;
            }
        }
    }
}
