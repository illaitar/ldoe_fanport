// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RediscoveryResearchesAndCreateNodeIfNecessaryMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class RediscoveryResearchesAndCreateNodeIfNecessaryMigration : Migration
    {
        private readonly List<RediscoveryResearchesMigration.ResearchRediscoveryItem> _items = new List<RediscoveryResearchesMigration.ResearchRediscoveryItem>();

        // PORTED_RVA: 0x600fed0
        public RediscoveryResearchesAndCreateNodeIfNecessaryMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var itemsList = node.GetNodeList("items");
            foreach (var itemNode in itemsList)
            {
                _items.Add(new RediscoveryResearchesMigration.ResearchRediscoveryItem(itemNode, context));
            }
        }

        // PORTED_RVA: 0x601045c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var researchesRoot = playerNode.GetOrCreateNode("researches");
            var researchesNode = researchesRoot.GetOrCreateNode("researches");
            var discoveredStates = new Dictionary<string, bool>();

            foreach (var item in _items)
            {
                var requirementMet = item.Requirement.Check(Context, node);
                foreach (var researchId in item.Researches)
                {
                    discoveredStates[researchId] = requirementMet;
                }
            }

            foreach (var statePair in discoveredStates)
            {
                var researchNode = GetOrCreateResearchNode(statePair.Key, researchesNode);
                researchNode["discovered"] = statePair.Value;
                researchesNode[statePair.Key] = researchNode;
            }
        }

        // PORTED_RVA: 0x6010ac0
        private IDictionary<string, object> GetOrCreateResearchNode(string id, IDictionary<string, object> researchNodes)
        {
            if (researchNodes.ContainsKey(id))
            {
                return researchNodes.GetNode(id);
            }

            return new Dictionary<string, object>
            {
                ["is_new"] = false,
                ["discovered"] = false
            };
        }
    }
}
