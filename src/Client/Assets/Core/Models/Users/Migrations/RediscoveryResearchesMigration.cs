// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RediscoveryResearchesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Users.Migrations.MigrationsRequirements;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class RediscoveryResearchesMigration : Migration
    {
        public class ResearchRediscoveryItem
        {
            // PORTED_RVA: 0x6011a40
            public IMigrationRequirement Requirement { get; }
            // PORTED_RVA: 0x6011a48
            public List<string> Researches { get; }

            // PORTED_RVA: 0x60102c4
            public ResearchRediscoveryItem(IDictionary<string, object> itemRaw, MigrationContext context)
            {
                var reqNode = itemRaw.GetNode("requirement");
                Requirement = context.Factory.Build<IMigrationRequirement>(reqNode.GetString("type", ""), reqNode);
                Researches = itemRaw.GetStringList("researches");
            }
        }

        private readonly List<ResearchRediscoveryItem> _items = new List<ResearchRediscoveryItem>();

        // PORTED_RVA: 0x6010c64
        public RediscoveryResearchesMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var itemsList = node.GetNodeList("items");
            foreach (var itemNode in itemsList)
            {
                _items.Add(new ResearchRediscoveryItem(itemNode, context));
            }
        }

        // PORTED_RVA: 0x6011058
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            if (!playerNode.ContainsKey("researches"))
            {
                return;
            }

            var researchesRoot = playerNode.TryGetNode("researches");
            if (!researchesRoot.ContainsKey("researches"))
            {
                return;
            }

            var researchesNode = researchesRoot.TryGetNode("researches");
            var discoveredStates = new Dictionary<string, bool>();

            foreach (var item in _items)
            {
                var requirementMet = item.Requirement.Check(Context, node);
                foreach (var researchId in item.Researches)
                {
                    discoveredStates[researchId] = requirementMet;
                }
            }

            var updatedResearches = new Dictionary<string, object>();
            foreach (var key in researchesNode.Keys)
            {
                var researchNode = researchesNode.GetNode(key);
                if (discoveredStates.ContainsKey(key))
                {
                    researchNode["discovered"] = discoveredStates[key];
                }

                updatedResearches[key] = researchNode;
            }

            playerNode["researches"] = new Dictionary<string, object>
            {
                ["researches"] = updatedResearches
            };
        }
    }
}
