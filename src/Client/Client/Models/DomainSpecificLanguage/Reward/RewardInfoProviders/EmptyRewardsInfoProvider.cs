// PORTED_CLASS: Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders.EmptyRewardsInfoProvider
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;

namespace Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders
{
    public sealed class EmptyRewardsInfoProvider : Description, IRewardsInfoProvider
    {
        // PORTED_RVA: 0x4c75a90
        public static EmptyRewardsInfoProvider Instance { get; } = new EmptyRewardsInfoProvider(Consts.EmptyNode);

        // PORTED_RVA: 0x4c759d8
        private EmptyRewardsInfoProvider(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x4c759fc
        public IEnumerable<SingleRewardInfo> GetRewards(GameManager manager, string premiumCardRewardsGroupId)
        {
            return Enumerable.Empty<SingleRewardInfo>();
        }
    }
}
