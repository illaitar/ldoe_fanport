// PORTED_CLASS: Assets.Core.Models.Extensions.RewardsExtensions
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Models.Extensions
{
    public static class RewardsExtensions
    {
        private static HashSet<string> _visitedExternalRewards;

        // PORTED_RVA: 0x5dd48dc
        public static IRewardInfo AsRewardInfo(this IReward reward, GameManager manager)
        {
            return FactoryManager.Factory.Build<IRewardInfo>(reward.Type, new object[] { manager, reward });
        }

        // PORTED_RVA: 0x681f74c
        public static IEnumerable<TReward> ExtractReward<TReward>(this IReward reward, References references) where TReward : IReward
        {
            _visitedExternalRewards ??= new HashSet<string>();
            _visitedExternalRewards.Clear();
            return reward.InnerExtractReward<TReward>(references, _visitedExternalRewards);
        }

        // PORTED_RVA: 0x5dd4a84
        public static SingleRewardInfo BuildResourceRewardInfo(this string resourceId, GameManager manager, double amount)
        {
            ResourceViewDescription descr = manager.References.ResourceViewDescriptions[resourceId];
            return new SingleRewardInfo(descr.Id, descr.Icon, amount, descr.Name, descr.Description, descr.Material, true, descr.AmountFormatter);
        }

        // PORTED_RVA: 0x681f960
        private static IEnumerable<TReward> InnerExtractReward<TReward>(this IReward reward, References references, HashSet<string> visitedExternalRewards) where TReward : IReward
        {
            if (reward is TReward typedReward)
            {
                yield return typedReward;
                yield break;
            }

            if (reward is ProbabilityReward probabilityReward)
            {
                foreach (TReward item in probabilityReward.Reward.InnerExtractReward<TReward>(references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
            else if (reward is RandomWeightReward randomWeightReward)
            {
                foreach (TReward item in ExtractRandomWeightReward<TReward>(randomWeightReward, references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
            else if (reward is RequirementReward requirementReward)
            {
                foreach (TReward item in requirementReward.Reward.InnerExtractReward<TReward>(references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
            else if (reward is RequirementElseReward requirementElseReward)
            {
                foreach (TReward item in ExtractRequirementElseReward<TReward>(requirementElseReward, references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
            else if (reward is FrozenReward frozenReward)
            {
                foreach (TReward item in ExtractFrozenRewardOutcomes<TReward>(frozenReward.GetPossibleOutcomes(references), references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
            else if (reward is FrozenRewardFirst frozenRewardFirst)
            {
                foreach (TReward item in ExtractFrozenRewardOutcomes<TReward>(frozenRewardFirst.GetPossibleOutcomes(references), references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
            else if (reward is RepeatedReward repeatedReward)
            {
                foreach (TReward item in repeatedReward.Reward.InnerExtractReward<TReward>(references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
            else if (reward is CompositeReward compositeReward)
            {
                foreach (TReward item in ExtractCompositeReward<TReward>(compositeReward, references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
            else if (reward is ExternalReward externalReward)
            {
                if (visitedExternalRewards.Add(externalReward.Id))
                {
                    foreach (TReward item in references.Rewards[externalReward.Id].Reward.InnerExtractReward<TReward>(references, visitedExternalRewards))
                    {
                        yield return item;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5dd4b78
        public static void FillActualRewardsRecursive(this IReward reward, List<IReward> actualRewards, IPlayer player, IArguments arguments = null, FillActualRewardsStrategy strategy = FillActualRewardsStrategy.None)
        {
            _visitedExternalRewards ??= new HashSet<string>();
            _visitedExternalRewards.Clear();
            InnerFillActualRewardsRecursive(actualRewards, reward, player, arguments, strategy, _visitedExternalRewards);
        }

        // PORTED_RVA: 0x5dd4c90
        private static void InnerFillActualRewardsRecursive(List<IReward> actualRewards, IReward outerReward, IPlayer player, IArguments arguments, FillActualRewardsStrategy strategy, HashSet<string> visitedExternalRewards)
        {
            while (outerReward != null)
            {
                if (outerReward is ProbabilityReward probabilityReward)
                {
                    player.RandomModels.ActivateTempState();
                    outerReward = probabilityReward.CalculateRandomReward<IReward>(player, arguments);
                    player.RandomModels.DeactivateTempState();
                }
                else if (outerReward is RandomWeightReward randomWeightReward)
                {
                    player.RandomModels.ActivateTempState();
                    IWeightReward weightReward = randomWeightReward.CalculateRandomReward<IWeightReward>(player, arguments);
                    outerReward = weightReward?.Reward;
                    player.RandomModels.DeactivateTempState();
                }
                else if (outerReward is RequirementReward requirementReward)
                {
                    if ((strategy & FillActualRewardsStrategy.IgnoreRequirements) == 0 && !requirementReward.Requirement.Check(player, arguments))
                    {
                        return;
                    }
                    outerReward = requirementReward.Reward;
                }
                else if (outerReward is RequirementElseReward requirementElseReward)
                {
                    if ((strategy & FillActualRewardsStrategy.IgnoreRequirements) == 0)
                    {
                        outerReward = requirementElseReward.Requirement.Check(player, arguments) ? requirementElseReward.Reward : requirementElseReward.ElseReward;
                    }
                    else
                    {
                        InnerFillActualRewardsRecursive(actualRewards, requirementElseReward.Reward, player, arguments, strategy, visitedExternalRewards);
                        outerReward = requirementElseReward.ElseReward;
                    }
                }
                else if (outerReward is FrozenReward frozenReward)
                {
                    if ((strategy & FillActualRewardsStrategy.IgnoreRequirements) != 0)
                    {
                        foreach (FrozenRewardOutcomeDescription outcome in frozenReward.GetPossibleOutcomes(player.References))
                        {
                            InnerFillActualRewardsRecursive(actualRewards, outcome.Reward, player, arguments, strategy, visitedExternalRewards);
                        }
                        return;
                    }
                    InnerFillActualRewardsRecursive(actualRewards, frozenReward.GetOutcome(player).Reward, player, arguments, strategy, visitedExternalRewards);
                    return;
                }
                else if (outerReward is FrozenRewardFirst frozenRewardFirst)
                {
                    if ((strategy & FillActualRewardsStrategy.IgnoreRequirements) != 0)
                    {
                        foreach (FrozenRewardOutcomeDescription outcome in frozenRewardFirst.GetPossibleOutcomes(player.References))
                        {
                            InnerFillActualRewardsRecursive(actualRewards, outcome.Reward, player, arguments, strategy, visitedExternalRewards);
                        }
                        return;
                    }
                    InnerFillActualRewardsRecursive(actualRewards, frozenRewardFirst.GetOutcome(player).Reward, player, arguments, strategy, visitedExternalRewards);
                    return;
                }
                else if (outerReward is CompositeReward compositeReward)
                {
                    foreach (IReward reward in compositeReward.Rewards)
                    {
                        InnerFillActualRewardsRecursive(actualRewards, reward, player, arguments, strategy, visitedExternalRewards);
                    }
                    return;
                }
                else if (outerReward is ExternalReward externalReward)
                {
                    if (!visitedExternalRewards.Add(externalReward.Id))
                    {
                        return;
                    }
                    outerReward = player.References.Rewards[externalReward.Id].Reward;
                }
                else
                {
                    actualRewards.Add(outerReward);
                    return;
                }
            }
        }

        // PORTED_RVA: 0x681f45c
        private static IEnumerable<TReward> ExtractRandomWeightReward<TReward>(RandomWeightReward randomWeightReward, References references, HashSet<string> visitedExternalRewards) where TReward : IReward
        {
            for (int i = 0; i < randomWeightReward.Rewards.Count; i++)
            {
                foreach (TReward item in randomWeightReward.Rewards[i].Reward.InnerExtractReward<TReward>(references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
        }

        // PORTED_RVA: 0x681f5d4
        private static IEnumerable<TReward> ExtractRequirementElseReward<TReward>(RequirementElseReward requirementElseReward, References references, HashSet<string> visitedExternalRewards) where TReward : IReward
        {
            foreach (TReward item in requirementElseReward.Reward.InnerExtractReward<TReward>(references, visitedExternalRewards))
            {
                yield return item;
            }
            foreach (TReward item in requirementElseReward.ElseReward.InnerExtractReward<TReward>(references, visitedExternalRewards))
            {
                yield return item;
            }
        }

        // PORTED_RVA: 0x681f2e4
        private static IEnumerable<TReward> ExtractFrozenRewardOutcomes<TReward>(IEnumerable<FrozenRewardOutcomeDescription> outcomes, References references, HashSet<string> visitedExternalRewards) where TReward : IReward
        {
            foreach (FrozenRewardOutcomeDescription outcome in outcomes)
            {
                foreach (TReward item in outcome.Reward.InnerExtractReward<TReward>(references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
        }

        // PORTED_RVA: 0x681f16c
        private static IEnumerable<TReward> ExtractCompositeReward<TReward>(CompositeReward compositeReward, References references, HashSet<string> visitedExternalRewards) where TReward : IReward
        {
            for (int i = 0; i < compositeReward.Rewards.Count; i++)
            {
                foreach (TReward item in compositeReward.Rewards[i].InnerExtractReward<TReward>(references, visitedExternalRewards))
                {
                    yield return item;
                }
            }
        }

        // PORTED_RVA: 0x5dd5878
        private static void ResetStatics()
        {
            _visitedExternalRewards = null;
        }
    }
}
