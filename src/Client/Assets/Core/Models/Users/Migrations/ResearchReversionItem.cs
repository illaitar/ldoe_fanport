// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ResearchReversionItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ResearchReversionItem
    {
        private string _isBoughtParameterName = "is_bought";
        private string _researchId;
        private string _resourceId;
        private int _resourceAmount;

        // PORTED_RVA: 0x602c628
        public ResearchReversionItem(string researchId, IDictionary<string, object> researchData)
        {
            _researchId = researchId;
            _resourceId = researchData.GetString("resource", "");
            _resourceAmount = researchData.GetInt("amount", 0);
        }

        // PORTED_RVA: 0x602c894
        public void MigratePlayer(IDictionary<string, object> playerNode)
        {
            var researchesRoot = playerNode.GetOrCreateNode("researches");
            if (!researchesRoot.ContainsKey("researches"))
            {
                return;
            }

            var researchesNode = researchesRoot.GetOrCreateNode("researches");
            if (!researchesNode.ContainsKey(_researchId))
            {
                return;
            }

            var researchNode = researchesNode.TryGetNode(_researchId);
            if (!researchNode.ContainsKey(_isBoughtParameterName))
            {
                return;
            }

            researchNode.Remove(_isBoughtParameterName);
            var resourcesNode = playerNode.GetOrCreateNode("resources");
            var resourceNode = resourcesNode.GetOrCreateNode(_resourceId);
            var amount = resourceNode.GetInt("amount", 0);
            resourceNode["amount"] = amount + _resourceAmount;
            resourcesNode[_resourceId] = resourceNode;
            playerNode["resources"] = resourcesNode;
        }
    }
}
