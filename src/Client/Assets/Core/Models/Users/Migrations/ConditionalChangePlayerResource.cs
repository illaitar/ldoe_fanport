// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ConditionalChangePlayerResource
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ConditionalChangePlayerResource : Migration
    {
        private readonly string _resourceId;
        private readonly double _setResourceAmount;
        private readonly double _minResourceAmount;
        private readonly double _maxResourceAmount;

        // PORTED_RVA: 0x5fd7b34
        public ConditionalChangePlayerResource(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _resourceId = node.GetString("resource", "");
            _setResourceAmount = node.GetDouble("set_resource_amount", 0d);
            var checkerNode = node.GetNode("resource_checker");
            _minResourceAmount = checkerNode.GetDouble("min", 0d);
            _maxResourceAmount = checkerNode.GetDouble("max", 0d);
        }

        // PORTED_RVA: 0x5fd7c90
        public override void Migrate(IDictionary<string, object> node)
        {
            var resourceNode = node.GetNode("player").GetOrCreateNode("resources").GetOrCreateNode(_resourceId);
            double amount = resourceNode.GetDouble("amount", 0d);
            if (amount < _minResourceAmount || amount > _maxResourceAmount)
            {
                resourceNode["amount"] = _setResourceAmount;
            }
        }
    }
}
