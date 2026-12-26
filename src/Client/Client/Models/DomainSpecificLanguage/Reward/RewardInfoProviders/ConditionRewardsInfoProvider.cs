// PORTED_CLASS: Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders.ConditionRewardsInfoProvider
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders
{
    public sealed class ConditionRewardsInfoProvider : Description, IRewardsInfoProvider
    {
        public IRequirement Requirement { get; }
        public IRewardsInfoProvider TrueRewardsProvider { get; }
        public IRewardsInfoProvider FalseRewardsProvider { get; }

        // PORTED_RVA: 0x4c75688
        public ConditionRewardsInfoProvider(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            TrueRewardsProvider = BuildTypedDescription<IRewardsInfoProvider>(descrNode.TryGetNode("true_rewards_provider"));
            FalseRewardsProvider = BuildTypedDescription<IRewardsInfoProvider>(descrNode.TryGetNode("false_rewards_provider"));
        }

        // PORTED_RVA: 0x4c757cc
        public IEnumerable<SingleRewardInfo> GetRewards(GameManager manager, string premiumCardRewardsGroupId)
        {
            return Requirement.Check(manager.Player, manager.EntityContext.Arguments)
                ? TrueRewardsProvider.GetRewards(manager, premiumCardRewardsGroupId)
                : FalseRewardsProvider.GetRewards(manager, premiumCardRewardsGroupId);
        }
    }
}
