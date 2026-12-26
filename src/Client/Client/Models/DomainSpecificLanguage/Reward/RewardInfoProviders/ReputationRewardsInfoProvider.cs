// PORTED_CLASS: Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders.ReputationRewardsInfoProvider
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Extensions;

namespace Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders
{
    public sealed class ReputationRewardsInfoProvider : Description, IRewardsInfoProvider
    {
        public string ReputationId { get; }
        public int ForwardLevelOffset { get; }
        public ReputationModel.PremiumRewardSelector RewardSelector { get; }

        // PORTED_RVA: 0x4c75b58
        public ReputationRewardsInfoProvider(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            ReputationId = descrNode.GetString("reputation_id", "");
            ForwardLevelOffset = descrNode.GetInt("forward_level_offset", 0);
            string rewardSelector = descrNode.GetString("reward_selector", "only_non_premium");
            RewardSelector = rewardSelector switch
            {
                "only_non_premium" => ReputationModel.PremiumRewardSelector.OnlyNonPremium,
                "only_premium" => ReputationModel.PremiumRewardSelector.OnlyPremium,
                "both" => ReputationModel.PremiumRewardSelector.Both,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        // PORTED_RVA: 0x4c75d28
        public IEnumerable<SingleRewardInfo> GetRewards(GameManager manager, string premiumCardRewardsGroupId)
        {
            return GetOriginalOrderRewards(manager)
                .Where(rewardInfo => rewardInfo.RewardType == RewardType.Premium)
                .Reverse();
        }

        // PORTED_RVA: 0x4c75e60
        private IEnumerable<SingleRewardInfo> GetOriginalOrderRewards(GameManager manager)
        {
            ReputationModel model = manager.Player.EventModelStorage.GetModel<ReputationModel>(ReputationId);
            int endLevel = model.ReputationLevelResource.CurrentLevelIndex + ForwardLevelOffset;
            bool hasRewards = false;
            foreach (ReputationRewardInfo rewardInfo in model.GetRewards(0, endLevel, RewardSelector, ReputationModel.RewardSelector.Both))
            {
                foreach (SingleRewardInfo singleRewardInfo in rewardInfo.GetSingleRewardInfos(manager))
                {
                    hasRewards = true;
                    yield return singleRewardInfo;
                }
            }

            if (hasRewards)
            {
                yield break;
            }

            foreach (ReputationRewardInfo rewardInfo in model.GetRewards(0, model.MaxLevelIncludeInfiniteReward, ReputationModel.PremiumRewardSelector.OnlyPremium, ReputationModel.RewardSelector.Both))
            {
                foreach (SingleRewardInfo singleRewardInfo in rewardInfo.GetSingleRewardInfos(manager))
                {
                    yield return singleRewardInfo;
                }
            }
        }
    }
}
