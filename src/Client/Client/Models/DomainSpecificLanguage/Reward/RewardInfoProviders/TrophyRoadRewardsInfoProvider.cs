// PORTED_CLASS: Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders.TrophyRoadRewardsInfoProvider
using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Extensions;

namespace Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders
{
    public sealed class TrophyRoadRewardsInfoProvider : Description, IRewardsInfoProvider
    {
        private enum AvailableRewardSelector
        {
            OnlyAvailable = 0,
            OnlyUnavailable = 1,
            Both = 2,
        }

        private readonly AvailableRewardSelector _rewardSelector;

        // PORTED_RVA: 0x4c77048
        public TrophyRoadRewardsInfoProvider(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            string rewardSelector = descrNode.GetString("reward_selector", "only_available");
            _rewardSelector = rewardSelector switch
            {
                "only_available" => AvailableRewardSelector.OnlyAvailable,
                "only_unavailable" => AvailableRewardSelector.OnlyUnavailable,
                "both" => AvailableRewardSelector.Both,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        // PORTED_RVA: 0x4c77190
        public IEnumerable<SingleRewardInfo> GetRewards(GameManager manager, string premiumCardRewardsGroupId)
        {
            List<SingleRewardInfo> result = new List<SingleRewardInfo>();
            if (!manager.Player.TrophyRoad.TryGetChapter(premiumCardRewardsGroupId, out ITrophyRoadChapter chapter))
            {
                return result;
            }

            foreach (PartRewardsInfo partInfo in chapter.GetChapterRewardsInfo(manager, true))
            {
                foreach (SingleRewardInfo rewardInfo in partInfo.GetPremiumRewardsInfo())
                {
                    switch (_rewardSelector)
                    {
                        case AvailableRewardSelector.OnlyAvailable:
                            if (partInfo.ClaimAvailable)
                            {
                                result.Add(rewardInfo);
                            }
                            break;
                        case AvailableRewardSelector.OnlyUnavailable:
                            if (!partInfo.ClaimAvailable)
                            {
                                result.Add(rewardInfo);
                            }
                            break;
                        case AvailableRewardSelector.Both:
                            result.Add(rewardInfo);
                            break;
                    }
                }
            }

            return result;
        }
    }
}
