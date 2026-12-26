// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RecountPetPerkBoostsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RecountPetPerkBoostsMigration : Migration
    {
        private readonly IList<string> _resources;
        private readonly IDictionary<string, IDictionary<string, double>> _perks = new Dictionary<string, IDictionary<string, double>>();

        // PORTED_RVA: 0x600d710
        public RecountPetPerkBoostsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _resources = node.GetStringList("resources");
            var perksNode = node.GetOrCreateNode("perks");
            foreach (var perkId in perksNode.Keys)
            {
                var perkNode = perksNode.GetNode(perkId);
                var modifiers = new Dictionary<string, double>();
                foreach (var resourceId in perkNode.Keys)
                {
                    modifiers[resourceId] = perkNode.GetDouble(resourceId, 0.0);
                }

                _perks[perkId] = modifiers;
            }
        }

        // PORTED_RVA: 0x600dee8
        public override void Migrate(IDictionary<string, object> node)
        {
            var resourceAmounts = new Dictionary<string, double>();
            foreach (var resource in _resources)
            {
                resourceAmounts[resource] = 0.0;
            }

            var playerNode = node.GetOrCreateNode("player");
            var playerInventoriesNode = playerNode.GetOrCreateNode("player_inventories");
            var petsWalkAround = playerInventoriesNode.GetOrCreateNode("pets_walk_around");
            CalculateResourceModifiersForPetsInCells(petsWalkAround, resourceAmounts);
            var petsWithYou = playerInventoriesNode.GetOrCreateNode("pets_with_you");
            CalculateResourceModifiersForPetsInCells(petsWithYou, resourceAmounts);

            var resourcesNode = playerNode.GetOrCreateNode("resources");
            foreach (var resourceId in resourceAmounts.Keys)
            {
                var resourceNode = resourcesNode.GetOrCreateNode(resourceId);
                resourceNode["amount"] = resourceAmounts[resourceId];
                resourcesNode[resourceId] = resourceNode;
            }

            playerNode["resources"] = resourcesNode;
        }

        // PORTED_RVA: 0x600e5f4
        private void CalculateResourceModifiersForPetsInCells(IDictionary<string, object> inventoriesNode, Dictionary<string, double> resourceAmounts)
        {
            foreach (var invKey in inventoriesNode.Keys)
            {
                var invEntry = inventoriesNode.GetNode(invKey);
                var cellsNode = invEntry.GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (var cellKey in cellsNode.Keys)
                {
                    var cellNode = cellsNode.GetNode(cellKey);
                    var stackNode = cellNode.GetOrCreateNode("stack");
                    var perks = stackNode.GetStringList("perks");
                    foreach (var perkId in perks)
                    {
                        if (_perks.ContainsKey(perkId))
                        {
                            foreach (var modifierPair in _perks[perkId])
                            {
                                resourceAmounts[modifierPair.Key] = resourceAmounts[modifierPair.Key] + modifierPair.Value;
                            }
                        }
                    }
                }
            }
        }
    }
}
