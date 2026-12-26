// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RebaseDynamicStatsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Equip;
using Assets.Core.Models.Items;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class RebaseDynamicStatsMigration : Migration
    {
        private List<string> Stats { get; }

        // PORTED_RVA: 0x60087b4
        public RebaseDynamicStatsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            Stats = node.GetStringList("stats");
        }

        // PORTED_RVA: 0x600883c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var playerCharacterNode = playerNode.TryGetNode("character");
            ResetStats(playerCharacterNode);

            var locationsNode = node.TryGetNode("locations");
            foreach (var locationPair in locationsNode)
            {
                var locationNode = locationsNode.GetNode(locationPair.Key);
                var charactersNode = locationNode.TryGetNode("characters");
                var itemsNode = charactersNode.TryGetNode("items");
                foreach (var itemPair in itemsNode)
                {
                    var itemEntryNode = itemsNode.GetNode(itemPair.Key);
                    var characterNode = itemEntryNode.TryGetNode("item");
                    SubtractEquipContribution(characterNode);
                }
            }

            var mercenariesNode = playerNode.TryGetNode("mercenaries");
            var currentMercenary = mercenariesNode.TryGetNode("current");
            SubtractEquipContribution(currentMercenary.TryGetNode("character"));

            var collection = mercenariesNode.GetTypedList<IDictionary<string, object>>("collection");
            foreach (var mercenaryItem in collection)
            {
                foreach (var pair in mercenaryItem)
                {
                    var mercenaryNode = mercenaryItem.TryGetNode(pair.Key);
                    SubtractEquipContribution(mercenaryNode.TryGetNode("character"));
                }
            }
        }

        // PORTED_RVA: 0x600923c
        private void ResetStats(IDictionary<string, object> characterNode)
        {
            var statsNode = characterNode.TryGetNode("stats");
            foreach (var stat in Stats)
            {
                statsNode.Remove(stat);
            }
        }

        // PORTED_RVA: 0x6009410
        private void SubtractEquipContribution(IDictionary<string, object> characterNode)
        {
            var statsNode = characterNode.TryGetNode("stats");
            var equipNode = characterNode.TryGetNode("equip");
            var slot0Node = equipNode.TryGetNode("0");
            var inventoryNode = slot0Node.TryGetNode("inventory");
            var cellsNode = inventoryNode.TryGetNode("cells");

            foreach (var stat in Stats)
            {
                var statNode = statsNode.TryGetNode(stat);
                if (statNode.Count == 0)
                {
                    continue;
                }

                var amount = statNode.GetDouble("amount", 0.0);
                var equipContribution = GetEquipContribution(cellsNode, stat);
                var remaining = Math.Max(amount - equipContribution, 0.0);
                if (remaining > 0.0)
                {
                    statNode["amount"] = remaining;
                    statsNode[stat] = statNode;
                }
                else
                {
                    statsNode.Remove(stat);
                }
            }
        }

        // PORTED_RVA: 0x60098cc
        private double GetEquipContribution(IDictionary<string, object> cellsNode, string stat)
        {
            double total = 0.0;
            foreach (var cellPair in cellsNode)
            {
                var cellNode = cellsNode.GetNode(cellPair.Key);
                var stackId = cellNode.GetString("stack_id", "");
                if (string.IsNullOrEmpty(stackId))
                {
                    continue;
                }

                if (Context.References.Items.TryGetValue(stackId, out var itemDescription)
                    && itemDescription is EquipItemDescription equipItemDescription
                    && equipItemDescription.EquipBehaviour.ExtractEquipBehaviour(out StatesEquipBehaviour statesEquipBehaviour))
                {
                    if (statesEquipBehaviour.AddModifiers.TryGetValue(stat, out var statModifier))
                    {
                        total += statModifier;
                    }
                }
            }

            return total;
        }
    }
}
