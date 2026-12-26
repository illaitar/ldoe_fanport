// PORTED_CLASS: Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders.CompositeRewardsInfoProvider
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Extensions;

namespace Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders
{
    public sealed class CompositeRewardsInfoProvider : Description, IRewardsInfoProvider
    {
        public IList<IRewardsInfoProvider> RewardsProviders { get; }

        // PORTED_RVA: 0x4c75418
        public CompositeRewardsInfoProvider(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            RewardsProviders = CreateTypedDescriptionList<IRewardsInfoProvider>(descrNode.GetNodeList("rewards_providers"));
        }

        // PORTED_RVA: 0x4c754c0
        public IEnumerable<SingleRewardInfo> GetRewards(GameManager manager, string premiumCardRewardsGroupId)
        {
            return RewardsProviders.SelectMany(rewardsProvider => rewardsProvider.GetRewards(manager, premiumCardRewardsGroupId));
        }
    }
}
