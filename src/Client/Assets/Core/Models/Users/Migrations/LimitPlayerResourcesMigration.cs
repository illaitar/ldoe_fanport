// PORTED_CLASS: Assets.Core.Models.Users.Migrations.LimitPlayerResourcesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class LimitPlayerResourcesMigration : Migration
    {
        private readonly Dictionary<string, List<double>> _resourcesLimits = new Dictionary<string, List<double>>();

        // PORTED_RVA: 0x5ff636c
        public LimitPlayerResourcesMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            var resources = node.GetNode("resources");
            foreach (var kvp in resources)
            {
                _resourcesLimits[kvp.Key] = resources.GetDoubleList(kvp.Key);
            }
        }

        // PORTED_RVA: 0x5ff66f8
        public override void Migrate(IDictionary<string, object> node)
        {
            var player = node.GetNode("player");
            if (!player.ContainsKey("resources"))
            {
                return;
            }
            var resources = player.GetNode("resources");
            foreach (var kvp in _resourcesLimits)
            {
                if (resources.ContainsKey(kvp.Key))
                {
                    var resourceNode = resources.GetNode(kvp.Key);
                    double amount = resourceNode.GetDouble("amount", 0d);
                    resourceNode["amount"] = GetLimitedAmount(kvp.Value, amount);
                }
            }
        }

        // PORTED_RVA: 0x5ff6a90
        private double GetLimitedAmount(List<double> resourceLimit, double amount)
        {
            return Math.Max(Math.Min(amount, resourceLimit[1]), resourceLimit[0]);
        }
    }
}
