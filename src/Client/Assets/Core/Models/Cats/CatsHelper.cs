// PORTED_CLASS: Assets.Core.Models.Cats.CatsHelper
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Cats.NewKitten;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.WeightAmount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Extensions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Utils;

namespace Assets.Core.Models.Cats
{
    public static class CatsHelper
    {
        private enum RewardState
        {
            Generated = 0,
            Locked = 1,
            NotGenerated = 2,
        }

        // PORTED_RVA: 0x5e65a60
        public static void InitCatRewards(GameManager manager, CatData catData, List<CatRewardItemContainer> rewardsContainersList, bool activeState = true)
        {
            if (manager == null || manager.Player == null || manager.Player.CatsModel == null)
            {
                return;
            }

            List<(bool, IWeightReward)> catRewards = manager.Player.CatsModel.GetCatRewards(catData);
            if (catRewards == null)
            {
                return;
            }

            for (int i = 0; i < catRewards.Count; i++)
            {
                InitSingleCatReward(manager, catRewards, rewardsContainersList[i], i, activeState);
            }

            if (rewardsContainersList == null)
            {
                return;
            }

            for (int i = catRewards.Count; i < rewardsContainersList.Count; i++)
            {
                CatRewardItemContainer container = rewardsContainersList[i];
                container.RewardRankState.State = i + 1;
                container.RewardState.State = (int)RewardState.Locked;
            }
        }

        // PORTED_RVA: 0x5e66110
        public static void InitSingleCatReward(GameManager manager, IReadOnlyList<(bool, IWeightReward)> rewards, CatRewardItemContainer container, int rewardIndex, bool activeState = true)
        {
            (bool generated, IWeightReward weightReward) = rewards[rewardIndex];
            container.RewardState.State = generated ? (int)RewardState.Generated : (int)RewardState.NotGenerated;
            container.RewardRankState.State = rewardIndex + 1;
            container.IconActiveState.State = activeState ? 0 : 1;

            if (!generated)
            {
                return;
            }

            if (weightReward != null && weightReward.Reward != null)
            {
                SingleRewardInfo info = weightReward.Reward.AsRewardInfo(manager).GetInfo(false).First();
                container.RewardCell.Init(manager, info);
                container.RewardCell.Draw();
            }
        }

        // PORTED_RVA: 0x5e6653c
        public static void DisposeCatRewards(List<CatRewardItemContainer> rewardsList)
        {
            foreach (CatRewardItemContainer container in rewardsList)
            {
                container.RewardCell.Dispose();
            }
        }

        // PORTED_RVA: 0x5e66680
        public static void InitCatPendingRewards(GameManager manager, MultiCatHouseWorkbench workbench, List<CatRewardItemContainer> rewardCellsList)
        {
            int catRewardsCount;
            if (workbench.CatIndex < 0)
            {
                catRewardsCount = rewardCellsList.Count;
            }
            else
            {
                catRewardsCount = manager.Player.CatsModel.GetCat(workbench.CatIndex).Rewards.Count;
            }

            if (workbench.FoundRewardsCount > 0)
            {
                InitFoundRewardsByRank();
            }
            else
            {
                int nextCellIndex = InitPendingRewardsWithoutRanks();
                HideRewardsFrom(nextCellIndex);
            }

            void InitFoundRewardsByRank()
            {
                for (int i = 0; i < rewardCellsList.Count; i++)
                {
                    int rank = i + 1;
                    if (!workbench.FoundRewards.TryGetValue(rank, out AwardedReward foundReward) ||
                        !TryBuildFoundRewardInfo(foundReward, out SingleRewardInfo info))
                    {
                        HideReward(i);
                    }
                    else
                    {
                        CatRewardItemContainer container = rewardCellsList[i];
                        container.RewardRankState.State = rank;
                        container.RewardState.State = (int)RewardState.Generated;
                        container.RewardCell.Init(manager, info);
                        container.RewardCell.Draw();
                    }
                }
            }

            bool TryBuildFoundRewardInfo(AwardedReward foundReward, out SingleRewardInfo info)
            {
                if (foundReward.IsResource)
                {
                    info = foundReward.Id.BuildResourceRewardInfo(manager, foundReward.Amount);
                    return true;
                }

                IInventoryStack stack = workbench.OutputInventories.Stacks.FirstOrDefault(outputStack => outputStack.Id == foundReward.Id);
                info = stack != null ? stack.BuildRewardInfo(manager) : null;
                if (info != null)
                {
                    info.AddAmount(foundReward.Amount - info.Amount);
                }

                return info != null;
            }

            void HideRewardsFrom(int firstCellIndex)
            {
                for (int i = firstCellIndex; i < rewardCellsList.Count; i++)
                {
                    HideReward(i);
                }
            }

            void HideReward(int index)
            {
                CatRewardItemContainer container = rewardCellsList[index];
                container.RewardState.State = (int)(index < catRewardsCount ? RewardState.NotGenerated : RewardState.Locked);
                container.RewardRankState.State = index + 1;
                container.RewardCell.Hide();
            }

            int InitPendingRewardsWithoutRanks()
            {
                int cellIndex = 0;
                foreach (IInventoryStack stack in workbench.OutputInventories.Stacks)
                {
                    CatRewardItemContainer container = rewardCellsList[cellIndex];
                    container.RewardState.State = (int)RewardState.Generated;
                    cellIndex++;
                    container.RewardRankState.State = cellIndex;
                    SingleRewardInfo info = stack.BuildRewardInfo(manager);
                    container.RewardCell.Init(manager, info);
                    container.RewardCell.Draw();
                }

                foreach (KeyValuePair<string, double> pair in workbench.PendingResources.OrderBy(p => p.Key))
                {
                    CatRewardItemContainer container = rewardCellsList[cellIndex];
                    container.RewardState.State = (int)RewardState.Generated;
                    cellIndex++;
                    container.RewardRankState.State = cellIndex;
                    SingleRewardInfo info = pair.Key.BuildResourceRewardInfo(manager, pair.Value);
                    container.RewardCell.Init(manager, info);
                    container.RewardCell.Draw();
                }

                return cellIndex;
            }
        }

        // PORTED_RVA: 0x5e6754c
        public static void DisposeCatPendingRewards(List<CatRewardItemContainer> rewardCellsList)
        {
            foreach (CatRewardItemContainer container in rewardCellsList)
            {
                container.RewardCell.Dispose();
            }
        }

        // PORTED_RVA: 0x5e67690
        public static string FormatRankRange(CatsDescription description, string generationDataKey, IEntity entity)
        {
            if (!description.GenerationData.TryGetValue(generationDataKey, out CatGenerationData generationData))
            {
                generationData = description.GenerationData["generation_data_default"];
            }

            if (generationData.Rank == null)
            {
                return string.Empty;
            }

            (int min, int max) = GetRankRange(generationData.Rank, entity);
            int maxPossibleRank = description.RankExperienceRanges.Length;
            int clampedMin = Math.Clamp(min, 1, maxPossibleRank);
            int clampedMax = Math.Clamp(max, 1, maxPossibleRank);

            if (clampedMin == clampedMax)
            {
                return TextHelper.ArabicToRoman(clampedMin);
            }

            return TextHelper.ArabicToRoman(clampedMin) + "-" + TextHelper.ArabicToRoman(clampedMax);
        }

        // PORTED_RVA: 0x5e67830
        private static (int, int) GetRankRange(IAmount rank, IEntity entity)
        {
            if (rank != null)
            {
                if (rank is RandomWeightAmount randomWeightAmount)
                {
                    int min = int.MaxValue;
                    int max = int.MinValue;
                    foreach (WeightAmount weightAmount in randomWeightAmount.Amounts)
                    {
                        if (weightAmount.Weight > 0f)
                        {
                            (int curMin, int curMax) = GetRankRange(weightAmount.Amount, entity);
                            if (curMin <= min)
                            {
                                min = curMin;
                            }
                            if (max <= curMax)
                            {
                                max = curMax;
                            }
                        }
                    }

                    if (min <= max)
                    {
                        return (min, max);
                    }

                    return (1, 1);
                }

                if (rank is BaseAmountRange rangeAmount)
                {
                    (int minVal, _) = GetRankRange(rangeAmount.Min, entity);
                    (_, int maxVal) = GetRankRange(rangeAmount.Max, entity);
                    return (minVal, maxVal);
                }

                int value = (int)rank.Generate(entity, null);
                return (value, value);
            }

            return (1, 1);
        }

        // PORTED_RVA: 0x5e67cd8
        public static CatGenerationData GetGenerationDataOrDefault(CatsDescription cats, KittenBoxInventoryStack stack)
        {
            if (!cats.GenerationData.TryGetValue(stack.GenerationDataKey, out CatGenerationData generationData))
            {
                generationData = cats.GenerationData["generation_data_default"];
            }
            return generationData;
        }
    }
}
