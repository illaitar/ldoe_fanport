// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.InfoRewardsDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class InfoRewardsDialogDescription : Description
    {
        public string Title;
        public string GroupTerm;
        public IList<IReward> Rewards;

        // PORTED_RVA: 0x51625bc
        public InfoRewardsDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Title = descrNode.GetString("title", string.Empty);
            GroupTerm = descrNode.GetString("group_term", string.Empty);
            Rewards = new List<IReward>();
            foreach (IDictionary<string, object> rewardNode in descrNode.GetNodeList("rewards"))
            {
                Rewards.Add(BuildTypedDescription<IReward>(rewardNode));
            }
        }
    }
}
