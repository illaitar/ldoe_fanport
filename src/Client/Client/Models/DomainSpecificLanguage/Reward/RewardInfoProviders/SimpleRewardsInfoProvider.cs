// PORTED_CLASS: Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders.SimpleRewardsInfoProvider
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Extensions;
using Extensions;

namespace Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders
{
    public sealed class SimpleRewardsInfoProvider : Description, IRewardsInfoProvider
    {
        public IList<IReward> Rewards { get; }

        // PORTED_RVA: 0x4c76e88
        public SimpleRewardsInfoProvider(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Rewards = CreateTypedDescriptionList<IReward>(descrNode.GetNodeList("rewards"));
        }

        // PORTED_RVA: 0x4c76f30
        public IEnumerable<SingleRewardInfo> GetRewards(GameManager manager, string premiumCardRewardsGroupId)
        {
            return Rewards.SelectMany(reward =>
            {
                IRewardInfo rewardInfo = reward.AsRewardInfo(manager);
                GameManager.Instance.Player.RandomModels.ActivateTempState();
                IEnumerable<SingleRewardInfo> result = rewardInfo.ExctractInfo(false);
                GameManager.Instance.Player.RandomModels.DeactivateTempState();
                return result;
            });
        }
    }
}
