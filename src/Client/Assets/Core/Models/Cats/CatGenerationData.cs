// PORTED_CLASS: Assets.Core.Models.Cats.CatGenerationData
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Cats
{
    public class CatGenerationData
    {
        public readonly IAmount Gender;
        public readonly IAmount Breed;
        public readonly IAmount Color;
        public readonly IAmount Rank;
        public readonly List<List<CatRewardChance>> RewardOverrides;
        public readonly int SortOrder;

        // PORTED_RVA: 0x5e629cc
        public CatGenerationData(IDictionary<string, object> node)
        {
            if (node.ContainsKey("gender"))
            {
                Gender = FactoryManager.Factory.Build<IAmount>(node.TryGetNode("gender"));
            }

            if (node.ContainsKey("breed"))
            {
                Breed = FactoryManager.Factory.Build<IAmount>(node.TryGetNode("breed"));
            }

            if (node.ContainsKey("color"))
            {
                Color = FactoryManager.Factory.Build<IAmount>(node.TryGetNode("color"));
            }

            if (node.ContainsKey("rank"))
            {
                Rank = FactoryManager.Factory.Build<IAmount>(node.TryGetNode("rank"));
            }

            if (node.ContainsKey("rewards"))
            {
                RewardOverrides = new List<List<CatRewardChance>>();
                foreach (IDictionary<string, object> rewardGroupNode in node.GetNodeList("rewards"))
                {
                    List<CatRewardChance> groupList = new List<CatRewardChance>();
                    foreach (IDictionary<string, object> rewardChanceNode in rewardGroupNode.GetNodeList("rewards"))
                    {
                        groupList.Add(new CatRewardChance(rewardChanceNode));
                    }

                    RewardOverrides.Add(groupList);
                }
            }

            SortOrder = node.GetInt("sort_order", 0);
        }
    }
}
