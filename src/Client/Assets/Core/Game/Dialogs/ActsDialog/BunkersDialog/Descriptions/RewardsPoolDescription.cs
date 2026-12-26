// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions.RewardsPoolDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions
{
    public class RewardsPoolDescription : Description
    {
        // PORTED_RVA: 0x52fedc0
        public IList<IReward> ViewRewardsPool { get; }

        // PORTED_RVA: 0x52fedc8
        public IList<IReward> Rewards { get; }

        // PORTED_RVA: 0x52fe5a8
        public RewardsPoolDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ViewRewardsPool = new List<IReward>();
            Rewards = new List<IReward>();

            foreach (IDictionary<string, object> node in descrNode.GetNodeList("view_rewards_pools"))
            {
                ViewRewardsPool.Add(BuildTypedDescription<IReward>(node));
            }

            foreach (IDictionary<string, object> node in descrNode.GetNodeList("rewards"))
            {
                Rewards.Add(BuildTypedDescription<IReward>(node));
            }
        }
    }
}
