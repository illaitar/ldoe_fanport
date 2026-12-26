// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RewardInfoUtility
using System.Collections.Generic;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public static class RewardInfoUtility
    {
        // PORTED_RVA: 0x48ceb40
        public static List<SingleRewardInfo> MergeRewardsInList(List<SingleRewardInfo> rewards)
        {
            List<SingleRewardInfo> mergedRewards = new List<SingleRewardInfo>();
            List<string> mergedIds = new List<string>();
            for (int i = 0; i < rewards.Count; i++)
            {
                if (mergedIds.Contains(rewards[i].Id))
                {
                    continue;
                }

                double amountSum = 0.0;
                for (int j = 0; j < rewards.Count; j++)
                {
                    if (rewards[i].Id == rewards[j].Id)
                    {
                        amountSum += rewards[j].Amount;
                    }
                }

                SingleRewardInfo merged = new SingleRewardInfo(
                    rewards[i].Id,
                    rewards[i].SpriteId,
                    amountSum,
                    rewards[i].Name,
                    rewards[i].Description,
                    rewards[i].Material,
                    rewards[i].ShowAmount,
                    rewards[i].AmountFormat);

                if (!string.IsNullOrEmpty(rewards[i].ViewId))
                {
                    merged.SetViewId(rewards[i].ViewId);
                }
                merged.SetRarity(rewards[i].Rarity);
                merged.SetWeight(rewards[i].Weight);
                mergedRewards.Add(merged);
                mergedIds.Add(rewards[i].Id);
            }
            return mergedRewards;
        }
    }
}
