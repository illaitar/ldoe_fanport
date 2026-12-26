// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveEquipItemsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveEquipItemsMigration : Migration
    {
        private readonly HashSet<string> _equipSlots;
        private readonly List<EquipStackMigrationInfo> _items = new List<EquipStackMigrationInfo>();

        // PORTED_RVA: 0x6019998
        public RemoveEquipItemsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _equipSlots = node.GetHashSetString("equip_slots");
            var itemsList = node.GetNodeList("items");
            foreach (var itemNode in itemsList)
            {
                _items.Add(new EquipStackMigrationInfo(itemNode));
            }
        }

        // PORTED_RVA: 0x601a51c
        public override void Migrate(IDictionary<string, object> node)
        {
            MigrationHelper.ApplyToAllCharacters(node, MigrateEquipment);

            var playerNode = node.GetNode("player");
            var stashNode = playerNode.GetOrCreateNode("stash");
            foreach (var stashPair in stashNode)
            {
                var stashEntry = stashNode.GetNode(stashPair.Key);
                var itemsNode = stashEntry.GetOrCreateNode("items");
                foreach (var itemPair in itemsNode)
                {
                    var itemNode = itemsNode.GetNode(itemPair.Key).GetOrCreateNode("item");
                    MigrateStashedEquipment(itemNode);
                }
            }
        }

        // PORTED_RVA: 0x601a5ec
        private void MigrateEquipment(IDictionary<string, object> characterNode)
        {
            RemoveEquipItems(characterNode, true);
        }

        // PORTED_RVA: 0x601abbc
        private void MigrateStashedEquipment(IDictionary<string, object> characterNode)
        {
            RemoveEquipItems(characterNode, false);
        }

        // PORTED_RVA: 0x601a5f4
        private void RemoveEquipItems(IDictionary<string, object> characterNode, bool rollbackStats)
        {
            var statsNode = characterNode.TryGetNode("stats");
            var cellsNode = characterNode
                .GetOrCreateNode("equip")
                .GetOrCreateNode("0")
                .GetOrCreateNode("inventory")
                .GetOrCreateNode("cells");

            foreach (var cellPair in cellsNode)
            {
                var cellNode = cellsNode.GetNode(cellPair.Key);
                var stackId = cellNode.GetString("stack_id", "");
                foreach (var item in _items)
                {
                    if (item.Stack == stackId)
                    {
                        if (rollbackStats && _equipSlots.Contains(cellPair.Key))
                        {
                            RollbackStats(statsNode, item);
                        }

                        cellNode.Clear();
                        break;
                    }
                }
            }
        }

        // PORTED_RVA: 0x601abc4
        private static void RollbackStats(IDictionary<string, object> statsNode, EquipStackMigrationInfo item)
        {
            foreach (var addition in item.StatAdditions)
            {
                if (statsNode.ContainsKey(addition.Key))
                {
                    var statNode = statsNode.GetNode(addition.Key);
                    var amount = statNode.GetDouble("amount", 0.0);
                    statNode["amount"] = amount - addition.Value;
                }
            }

            foreach (var multiplier in item.StatMultipliers)
            {
                if (statsNode.ContainsKey(multiplier.Key))
                {
                    var statNode = statsNode.GetNode(multiplier.Key);
                    var amount = statNode.GetDouble("amount", 0.0);
                    statNode["amount"] = amount / multiplier.Value;
                }
            }
        }
    }
}
