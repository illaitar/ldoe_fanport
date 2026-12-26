// PORTED_CLASS: Assets.Core.Models.Users.Migrations.SetTransportResourcesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class SetTransportResourcesMigration : Migration
    {
        private readonly string _transportId;
        private readonly Dictionary<string, double> _resources = new Dictionary<string, double>();

        // PORTED_RVA: 0x6032b54
        public SetTransportResourcesMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _transportId = node.GetString("transport_id", "");
            var resourcesNode = node.GetNode("resources");
            foreach (var resourceKey in resourcesNode.Keys)
            {
                _resources[resourceKey] = resourcesNode.GetDouble(resourceKey, 0.0);
            }
        }

        // PORTED_RVA: 0x6032f2c
        public override void Migrate(IDictionary<string, object> node)
        {
            var resourcesNode = node
                .GetOrCreateNode("player")
                .GetOrCreateNode("transport")
                .GetOrCreateNode(_transportId)
                .GetOrCreateNode("resources");

            foreach (var (resourceId, amount) in _resources)
            {
                resourcesNode[resourceId] = new Dictionary<string, object>
                {
                    { "amount", amount }
                };
            }
        }
    }
}
