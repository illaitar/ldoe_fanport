// PORTED_CLASS: Assets.Core.Models.Users.Migrations.DurabilityRebalanceMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Users.Migrations.MigrationReferences;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class DurabilityRebalanceMigration : InventoriesMigration
    {
        private readonly Dictionary<string, DurabilityRebalanceChange> _stacks = new Dictionary<string, DurabilityRebalanceChange>();

        // PORTED_RVA: 0x5fe4b60
        public DurabilityRebalanceMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            var stacks = node.TryGetNode("stacks");
            foreach (var kvp in stacks)
            {
                var stackNode = stacks.GetNode(kvp.Key);
                _stacks[kvp.Key] = new DurabilityRebalanceChange(stackNode.GetInt("from", 0), stackNode.GetInt("to", 0));
            }
        }

        // PORTED_RVA: 0x5fe4f6c
        protected override int MigrateCell(IDictionary<string, object> cellNode)
        {
            string stackId = cellNode.GetString("stack_id", "");
            if (_stacks.TryGetValue(stackId, out var change) &&
                cellNode.TryGetValue("stack", out var stackObj) &&
                stackObj is IDictionary<string, object> stackNode)
            {
                DurabilityRebalanceHelper.RescaleStack(stackNode, change);
            }
            return 0;
        }

        // PORTED_RVA: 0x5fe5408
        protected override int MigrateInbox(IDictionary<string, object> node)
        {
            return 0;
        }

        // PORTED_RVA: 0x5fe5410
        protected override void Compensate(IDictionary<string, object> node, int migratedCellsCount)
        {
        }
    }
}
