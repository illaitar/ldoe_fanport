// PORTED_CLASS: Assets.Core.Models.Users.Migrations.CompensateEquipStatsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class CompensateEquipStatsMigration : Migration
    {
        private List<EquipStackMigrationInfo> Items { get; set; } = new List<EquipStackMigrationInfo>();

        // PORTED_RVA: 0x5fd2458
        public CompensateEquipStatsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            foreach (var itemNode in node.GetNodeList("items"))
            {
                Items.Add(new EquipStackMigrationInfo(itemNode));
            }
        }

        // PORTED_RVA: 0x5fd2840
        public override void Migrate(IDictionary<string, object> node)
        {
            Action<IDictionary<string, object>> compensate = CompensateStatsByEquipment;
            compensate(node.GetNode("player").GetOrCreateNode("character"));
            var locations = node.GetOrCreateNode("locations");
            foreach (var locKvp in locations)
            {
                var locNode = locations.GetNode(locKvp.Key);
                var characterItems = locNode.GetOrCreateNode("characters").GetOrCreateNode("items");
                foreach (var charKvp in characterItems)
                {
                    var charItem = characterItems.GetNode(charKvp.Key).GetOrCreateNode("item");
                    compensate(charItem);
                }
            }
        }

        // PORTED_RVA: 0x5fd28c8
        private void CompensateStatsByEquipment(IDictionary<string, object> characterNode)
        {
            var stats = characterNode.TryGetNode("stats");
            var cells = characterNode.GetOrCreateNode("equip").GetOrCreateNode("0").GetOrCreateNode("inventory").GetOrCreateNode("cells");
            foreach (var kvp in cells)
            {
                string stackId = cells.GetNode(kvp.Key).GetString("stack_id", "");
                var info = Items.FirstOrDefault(item => item.Stack == stackId);
                if (info == null)
                {
                    continue;
                }
                foreach (var addition in info.StatAdditions)
                {
                    var statNode = stats.GetOrCreateNode(addition.Key);
                    double amount = statNode.GetDouble("amount", 0d);
                    switch (info.Operation)
                    {
                        case EquipStackMigrationInfo.OperationType.Remove:
                            statNode["amount"] = amount - addition.Value;
                            break;
                        case EquipStackMigrationInfo.OperationType.Add:
                            statNode["amount"] = amount + addition.Value;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                    stats[addition.Key] = statNode;
                }
                foreach (var multiplier in info.StatMultipliers)
                {
                    var statNode = stats.GetOrCreateNode(multiplier.Key);
                    double amount = statNode.GetDouble("amount", 0d);
                    switch (info.Operation)
                    {
                        case EquipStackMigrationInfo.OperationType.Remove:
                            statNode["amount"] = amount / multiplier.Value;
                            break;
                        case EquipStackMigrationInfo.OperationType.Add:
                            statNode["amount"] = amount * multiplier.Value;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                    stats[multiplier.Key] = statNode;
                }
            }
        }
    }
}
