// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ResearchMigrationItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ResearchMigrationItem
    {
        private readonly string _researchId;
        private readonly List<string> _states;
        private readonly string _statesChecker;
        private readonly List<string> _resources;

        // PORTED_RVA: 0x602d0f0
        public ResearchMigrationItem(string researchId, IDictionary<string, object> node)
        {
            _researchId = researchId;
            _states = node.GetStringList("states");
            _statesChecker = node.GetString("states_checker", "");
            _resources = node.GetStringList("resources");
        }

        // PORTED_RVA: 0x602d418
        public IDictionary<string, object> MigratePlayerNode(IDictionary<string, object> playerNode)
        {
            var resourcesNode = playerNode.TryGetNode("resources");
            var researchesRoot = playerNode.TryGetNode("researches");
            var researchesNode = researchesRoot.TryGetNode("researches");
            var researchNode = researchesNode.TryGetNode(_researchId);

            if (CheckResearchNode(researchNode))
            {
                SetResources(resourcesNode);
            }

            researchesRoot["researches"] = researchesNode;
            playerNode["resources"] = resourcesNode;
            playerNode["researches"] = researchesRoot;
            return playerNode;
        }

        // PORTED_RVA: 0x602d6c4
        private void SetResources(IDictionary<string, object> resourcesNode)
        {
            foreach (var resourceId in _resources)
            {
                var resourceNode = resourcesNode.GetOrCreateNode(resourceId);
                resourceNode["amount"] = 1;
                resourcesNode[resourceId] = resourceNode;
            }
        }

        // PORTED_RVA: 0x602d644
        private bool CheckResearchNode(IDictionary<string, object> researchNode)
        {
            return _statesChecker == "or" ? CheckOr(researchNode) : CheckAnd(researchNode);
        }

        // PORTED_RVA: 0x602d960
        private bool CheckAnd(IDictionary<string, object> researchNode)
        {
            foreach (var state in _states)
            {
                if (!researchNode.GetBool(state, false))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x602daac
        private bool CheckOr(IDictionary<string, object> researchNode)
        {
            foreach (var state in _states)
            {
                if (researchNode.GetBool(state, false))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
