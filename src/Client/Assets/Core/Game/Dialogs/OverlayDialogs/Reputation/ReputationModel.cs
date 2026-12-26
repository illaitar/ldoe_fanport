// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Extensions;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Client.Models.Users.EventModel;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationModel : IEventModel, IModel, ISerializableObject, IIdentified
    {
        public enum PremiumRewardSelector
        {
            OnlyNonPremium = 0,
            OnlyPremium = 1,
            Both = 2,
        }

        public enum RewardSelector
        {
            OnlyRegular = 0,
            OnlyInfinite = 1,
            Both = 2,
        }

        private readonly IntPrivate _hasPremium;
        private readonly HashSet<int> _claimedRegularRewardIndexes;
        private readonly HashSet<int> _regularRewardIfBranchClaimedIndexes;
        private int _claimedInfinityRewardsCount;
        private readonly HashSet<int> _claimedSpecialRewardIndexes;
        private long _adsWatchedLastResetTs;

        // PORTED_RVA: 0x4f52f44
        // PORTED_RVA: 0x4f53268
        public event Action PremiumUnlocked = delegate { };

        // PORTED_RVA: 0x4f58658
        // PORTED_RVA: 0x4f586f4
        public event Action Changed = delegate { };

        // PORTED_RVA: 0x4f574d0
        public string Id => Description.Id;

        // PORTED_RVA: 0x4f58790
        public ReputationDescription Description { get; }

        // PORTED_RVA: 0x4f58798
        public IExperienceResource ReputationLevelResource { get; }

        // PORTED_RVA: 0x4f587a0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x4f587a8
        public ValueTuple<int, int> FreeLevel { get; }

        // PORTED_RVA: 0x4f587b0
        public int MaxLevelIncludeInfiniteReward => Description.MaxLevel - FreeLevel.Item1 + 1;

        // PORTED_RVA: 0x4f587e0
        public bool Available => Context.AvailabilityObserver.Check();

        // PORTED_RVA: 0x4f5888c
        public bool HasLeftoverState => false;

        // PORTED_RVA: 0x4f58894
        public EventModelContext Context { get; }

        // PORTED_RVA: 0x4f5297c
        public bool HasPremium => _hasPremium.GetValue() > 0;

        // PORTED_RVA: 0x4f56854
        public bool CanWatchAds
        {
            get
            {
                int dailyLimit = Description.AdsRewardDailyLimit;
                return dailyLimit <= 0 || AdsWatchedCount < dailyLimit;
            }
        }

        // PORTED_RVA: 0x4f5889c
        // PORTED_RVA: 0x4f588a4
        public int AdsWatchedCount { get; private set; }

        // PORTED_RVA: 0x4f588ac
        public ReputationModel(EventModelContext context, IDictionary<string, object> initNode, ReputationDescription description)
        {
            Context = context;
            Description = description;
            bool hasNoFreeReward = !Description.FirstRewardIsFree;
            FreeLevel = (hasNoFreeReward ? 0 : 1, hasNoFreeReward ? 1 : 0);
            ReputationLevelResource = Context.Player.Get<IResourceCollection>("resources").Get<IExperienceResource>(Description.ReputationExperienceResource);
            _hasPremium = new IntPrivate(initNode.GetInt("has_premium", -1));
            _claimedRegularRewardIndexes = new HashSet<int>(initNode.GetIntList("claimed_regular_reward_indexes"));
            _regularRewardIfBranchClaimedIndexes = new HashSet<int>(initNode.GetIntList("regular_reward_if_branch_claimed_indexes"));
            _claimedInfinityRewardsCount = initNode.GetInt("claimed_infinity_rewards_count", 0);
            _claimedSpecialRewardIndexes = new HashSet<int>(initNode.GetIntList("claimed_special_reward_indexes"));
            AdsWatchedCount = initNode.GetInt("ads_watched_count", 0);
            _adsWatchedLastResetTs = initNode.GetLong("ads_watched_last_reset_ts", 0L);
            if (_adsWatchedLastResetTs <= 0L && AdsWatchedCount > 0)
            {
                _adsWatchedLastResetTs = (long)context.Player.Context.TsNow.Now;
            }
            TryResetAdsWatchedCount();
        }

        // PORTED_RVA: 0x4f59118
        void IEventModel.Reset()
        {
            if (Description.SendUnclaimedRewardsToInboxOnReset)
            {
                SendUnclaimedRewardsToInbox();
            }
            _claimedRegularRewardIndexes.Clear();
            _regularRewardIfBranchClaimedIndexes.Clear();
            _claimedInfinityRewardsCount = 0;
            _claimedSpecialRewardIndexes.Clear();
            AdsWatchedCount = 0;
            _adsWatchedLastResetTs = (long)Context.Player.Context.TsNow.Now;
            if (Description.AutoResetPremium)
            {
                DeactivatePremium();
            }
            ReputationLevelResource.SetAmount(0.0);
            ReputationLevelResource.LevelUp(Context.Player, ReputationLevelResource.CurrentLevelIndex);
        }

        // PORTED_RVA: 0x4f593bc
        private void SendUnclaimedRewardsToInbox()
        {
            foreach (ReputationRewardInfo rewardInfo in GetUnclaimedRewards().ToList())
            {
                rewardInfo.Reward.Award(Context.Player, Context.Player.Context.Arguments);
            }
        }

        // PORTED_RVA: 0x4f5963c
        void IEventModel.Init()
        {
            Context.Player.Context.GlobalTimersModelView.AddCompletionCallback("single_daily_reset_timer", OnDailyResetTimerCompleted);
            ReputationLevelResource.LevelChanged += OnReputationLevelChanged;
        }

        // PORTED_RVA: 0x4f597b8
        void IEventModel.Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4f597bc
        void IEventModel.Dispose()
        {
            Context.Player.Context.GlobalTimersModelView.RemoveCompletionCallback("single_daily_reset_timer", OnDailyResetTimerCompleted);
            ReputationLevelResource.LevelChanged -= OnReputationLevelChanged;
        }

        // PORTED_RVA: 0x4f5993c
        private void OnReputationLevelChanged(IResource resource, int oldValue, int newValue)
        {
            if (newValue <= oldValue || !Description.SendLevelUpAnalytics)
            {
                return;
            }
            Context.Player.Context.AnalyticsManager.CustomTrack(
                true,
                true,
                Description.AnalyticsCategory,
                Description.ClaimAnalyticsAction,
                "complete",
                newValue + 1,
                string.Empty,
                GetSeasonAdditionalFields());
        }

        // PORTED_RVA: 0x4f59b10
        public void ActivatePremium()
        {
            _hasPremium.SetValue(UnityEngine.Random.Range(1, int.MaxValue));
            PremiumUnlocked();
            Changed();
        }

        // PORTED_RVA: 0x4f595e4
        public void DeactivatePremium()
        {
            _hasPremium.SetValue(UnityEngine.Random.Range(int.MinValue, 0));
            Changed();
        }

        // PORTED_RVA: 0x4f50a60
        public int GetCurrentExperience()
        {
            int currentExperience = (int)ReputationLevelResource.GetAmount();
            if (!TryGetFirstLimitedRewardLevelIndex(out int limitedLevelIndex))
            {
                return currentExperience;
            }
            ReputationSpecialRewardDescription specialRewardDescription = Description.SpecialRewards[limitedLevelIndex];
            int targetLevel = specialRewardDescription.BeforeRegularRewards ? limitedLevelIndex - 2 : limitedLevelIndex - 1;
            int limitedExperience = ReputationLevelResource.GetExperienceAmount(targetLevel);
            return currentExperience < limitedExperience ? currentExperience : limitedExperience;
        }

        // PORTED_RVA: 0x4f52098
        public bool IsRewardLimited(ReputationRewardType selectionType, int rewardLevelIndex)
        {
            return selectionType switch
            {
                ReputationRewardType.Regular => IsRegularOrInfiniteRewardLimited(rewardLevelIndex),
                ReputationRewardType.Special => IsSpecialRewardLimited(rewardLevelIndex),
                ReputationRewardType.Infinite => IsRegularOrInfiniteRewardLimited(rewardLevelIndex),
                _ => throw new ArgumentOutOfRangeException(nameof(selectionType), selectionType, null)
            };
        }

        // PORTED_RVA: 0x4f59c34
        private bool IsRegularOrInfiniteRewardLimited(int rewardLevelIndex)
        {
            if (!TryGetFirstLimitedRewardLevelIndex(out int limitedLevelIndex))
            {
                return false;
            }
            ReputationSpecialRewardDescription specialRewardDescription = Description.SpecialRewards[limitedLevelIndex];
            if (limitedLevelIndex < rewardLevelIndex)
            {
                return true;
            }
            return limitedLevelIndex == rewardLevelIndex && specialRewardDescription.BeforeRegularRewards;
        }

        // PORTED_RVA: 0x4f59d30
        private bool IsSpecialRewardLimited(int specialRewardLevelIndex)
        {
            return TryGetFirstLimitedRewardLevelIndex(out int limitedLevelIndex) && limitedLevelIndex < specialRewardLevelIndex;
        }

        // PORTED_RVA: 0x4f59ba0
        public bool TryGetFirstLimitedRewardLevelIndex(out int limitedLevelIndex)
        {
            limitedLevelIndex = 0;
            List<int> limitedLevelIndexes = GetSpecialRewardLevelIndexesWithQuestState(false).ToList();
            if (limitedLevelIndexes.Count != 0)
            {
                limitedLevelIndex = limitedLevelIndexes.Min();
            }
            return limitedLevelIndexes.Count != 0;
        }

        // PORTED_RVA: 0x4f59d64
        private IEnumerable<int> GetSpecialRewardLevelIndexesWithQuestState(bool isCompletedQuest)
        {
            foreach ((int levelIndex, ReputationSpecialRewardDescription specialRewardDescription) in Description.SpecialRewards)
            {
                if (Context.Player.QuestsCollection.IsQuestComplete(specialRewardDescription.Quest) == isCompletedQuest)
                {
                    yield return levelIndex;
                }
            }
        }

        // PORTED_RVA: 0x4f59e2c
        public bool IsNextLevelRegularReward(int rewardLevelIndex)
        {
            if (ReputationLevelResource.AvailableLevelIndex + 1 == rewardLevelIndex)
            {
                return !IsRegularOrInfiniteRewardLimited(rewardLevelIndex);
            }
            return false;
        }

        // PORTED_RVA: 0x4f59f00
        public bool IsRegularRewardAvailable(int regularRewardLevelIndex)
        {
            return IsRegularRewardAvailable(ReputationLevelResource.AvailableLevelIndex, regularRewardLevelIndex);
        }

        // PORTED_RVA: 0x4f59fd8
        private bool IsRegularRewardAvailable(int currentLevelIndex, int regularRewardLevelIndex)
        {
            return IsRewardClaimableAtLevel(currentLevelIndex, regularRewardLevelIndex) && !IsRegularOrInfiniteRewardLimited(regularRewardLevelIndex);
        }

        // PORTED_RVA: 0x4f5a020
        public bool IsRegularRewardUnlockedByPremium(int regularRewardLevelIndex)
        {
            return !Description.RegularRewards[regularRewardLevelIndex].IsPremium || HasPremium;
        }

        // PORTED_RVA: 0x4f5a0f4
        public bool IsInfiniteRewardUnlockedByPremium()
        {
            return !Description.InfiniteReward.IsPremium || HasPremium;
        }

        // PORTED_RVA: 0x4f5a128
        public (bool, QuestNodeState) IsSpecialRewardAvailable(int specialRewardLevelIndex)
        {
            int currentLevelIndex = ReputationLevelResource.AvailableLevelIndex;
            bool hasLimited = TryGetFirstLimitedRewardLevelIndex(out int limitedLevelIndex);
            ReputationSpecialRewardDescription specialRewardDescription = Description.SpecialRewards[specialRewardLevelIndex];
            QuestNodeState questState = Context.Player.QuestsCollection.GetQuestInfo(specialRewardDescription.Quest).QuestState;
            return (FreeLevel.Item2 + specialRewardLevelIndex <= currentLevelIndex && (!hasLimited || specialRewardLevelIndex <= limitedLevelIndex), questState);
        }

        // PORTED_RVA: 0x4f5a37c
        public bool IsInfiniteRewardAvailable()
        {
            return IsInfiniteRewardAvailable(ReputationLevelResource.AvailableLevelIndex).Item1;
        }

        // PORTED_RVA: 0x4f5a434
        private (bool, int) IsInfiniteRewardAvailable(int currentLevelIndex)
        {
            int maxLevel = Description.MaxLevel;
            int count = FreeLevel.Item1 - maxLevel + currentLevelIndex;
            bool available = count > 0 && !IsRegularOrInfiniteRewardLimited(maxLevel);
            return (available, count);
        }

        // PORTED_RVA: 0x4f4b02c
        public IEnumerable<ReputationRewardInfo> GetUnclaimedRewards()
        {
            return GetUnclaimedRegularRewards()
                .Concat(GetUnclaimedSpecialRewards())
                .Concat(GetUnclaimedInfiniteRewards());
        }

        // PORTED_RVA: 0x4f4a1d0
        public int GetAllUnclaimedRewardsCount(GameManager manager)
        {
            int count = 0;
            foreach (ReputationRewardInfo rewardInfo in GetUnclaimedRewards())
            {
                count += rewardInfo.GetSingleRewardInfos(manager).Count();
            }
            return count;
        }

        // PORTED_RVA: 0x4f5a5f0
        public bool IsRegularRewardClaimedAtLevel(int rewardLevelIndex)
        {
            return _claimedRegularRewardIndexes.Contains(rewardLevelIndex);
        }

        // PORTED_RVA: 0x4f5a648
        public bool IsSpecialRewardClaimedAtLevel(int rewardLevelIndex)
        {
            return _claimedSpecialRewardIndexes.Contains(rewardLevelIndex);
        }

        // PORTED_RVA: 0x4f5a6a0
        public bool IsRegularRewardIfBranchClaimedAtLevel(int rewardLevelIndex)
        {
            return _regularRewardIfBranchClaimedIndexes.Contains(rewardLevelIndex);
        }

        // PORTED_RVA: 0x4f5a6f8
        public IAwaiter<(IEither<IValue, IValue>, IReadOnlyList<ReputationRewardInfo>)> ClaimAllUnclaimedRewards(GameManager manager)
        {
            return ClaimFirstUnclaimedRewardsAsync(manager, GetUnclaimedRewards().Count());
        }

        // PORTED_RVA: 0x4f4b0c0
        // PORTED_RVA: 0x4f5b754
        // PORTED_RVA: 0x4f5c0f0
        public async IAwaiter<(IEither<IValue, IValue>, IReadOnlyList<ReputationRewardInfo>)> ClaimFirstUnclaimedRewardsAsync(GameManager manager, int rewardsCount)
        {
            List<ReputationRewardInfo> firstClaimedRewards = new List<ReputationRewardInfo>(rewardsCount);
            IEither<IValue, IValue> result = await ClaimRewards(manager, firstClaimedRewards, GetUnclaimedRegularRewards(), rewardsCount);
            if (result.IsLeft)
            {
                return (result, firstClaimedRewards);
            }
            await ClaimRewards(manager, firstClaimedRewards, GetUnclaimedSpecialRewards(), rewardsCount);
            await ClaimRewards(manager, firstClaimedRewards, GetUnclaimedInfiniteRewards(), rewardsCount);
            return (global::Models.Extensions.ValueExtensions.Consts.EmptyRight, firstClaimedRewards);
        }

        // PORTED_RVA: 0x4f5a760
        // PORTED_RVA: 0x4f5c148
        // PORTED_RVA: 0x4f5cf2c
        private async IAwaiter<IEither<IValue, IValue>> ClaimRewards(
            GameManager manager,
            List<ReputationRewardInfo> firstClaimedRewards,
            IEnumerable<ReputationRewardInfo> unclaimedRewards,
            int rewardsCount)
        {
            int totalCount = 0;
            int failCount = 0;
            IEither<IValue, IValue> failResult = global::Models.Extensions.ValueExtensions.Consts.EmptyRight;
            foreach (ReputationRewardInfo unclaimedReward in unclaimedRewards)
            {
                totalCount++;
                if (firstClaimedRewards.Count >= rewardsCount)
                {
                    break;
                }
                RequirementElseReward reqElse = unclaimedReward.Reward.ExtractReward<RequirementElseReward>(manager.References).FirstOrDefault();
                bool isIfBranch = reqElse != null && reqElse.Requirement.Check(Context.Player, Context.Player.Context.Arguments);
                IRewardResult awardResult = await unclaimedReward.Reward.AwardAsync(Context.Player, Context.Player.Context.Arguments);
                if (awardResult.Success.IsLeft)
                {
                    failCount++;
                    failResult = awardResult.Success;
                    continue;
                }
                switch (unclaimedReward.TargetType)
                {
                    case ReputationRewardInfo.Type.Regular:
                        _claimedRegularRewardIndexes.Add(unclaimedReward.LevelIndex);
                        if (isIfBranch)
                        {
                            _regularRewardIfBranchClaimedIndexes.Add(unclaimedReward.LevelIndex);
                        }
                        break;
                    case ReputationRewardInfo.Type.Special:
                        _claimedSpecialRewardIndexes.Add(unclaimedReward.LevelIndex);
                        break;
                    case ReputationRewardInfo.Type.Infinite:
                        _claimedInfinityRewardsCount++;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                SendClaimAnalytics(manager, unclaimedReward);
                manager.GameEventsManager?.TriggerEvent(new ReputationRewardClaimedEventData(Id, unclaimedReward.TargetType, unclaimedReward.LevelIndex));
                firstClaimedRewards.Add(unclaimedReward);
                Changed();
            }
            return failCount == totalCount ? failResult : global::Models.Extensions.ValueExtensions.Consts.EmptyRight;
        }

        // PORTED_RVA: 0x4f5a88c
        private void SendClaimAnalytics(GameManager manager, ReputationRewardInfo unclaimedReward)
        {
            foreach (SingleRewardInfo singleRewardInfo in unclaimedReward.Reward.GetInfo(manager))
            {
                Context.Player.Context.AnalyticsManager.CustomTrack(
                    true,
                    true,
                    Description.AnalyticsCategory,
                    Description.ClaimAnalyticsAction,
                    "claim",
                    unclaimedReward.LevelIndex + 1,
                    singleRewardInfo.AnalyticsId,
                    GetSeasonAdditionalFields());
                Context.Player.Companions.Analytics.GetStripes(singleRewardInfo.Id, "event", singleRewardInfo.Amount);
            }
        }

        // PORTED_RVA: 0x4f59a28
        private Dictionary<string, object> GetSeasonAdditionalFields()
        {
            return new Dictionary<string, object>
            {
                { "sublabel_3", BattlePassHelper.GetCurrentSeasonNumber(Context.Player) }
            };
        }

        // PORTED_RVA: 0x4f52174
        public (bool, int) GetLastPassedLevel()
        {
            int level = ReputationLevelResource.AvailableLevelIndex - FreeLevel.Item2;
            return (level >= 0, Math.Max(0, level));
        }

        // PORTED_RVA: 0x4f5a00c
        private bool IsRewardClaimableAtLevel(int currentLevelIndex, int rewardIndex)
        {
            return FreeLevel.Item2 + rewardIndex <= currentLevelIndex;
        }

        // PORTED_RVA: 0x4f5ac7c
        public IEnumerable<ReputationRewardInfo> GetRewards(
            int beginLevelIndex = 0,
            int? endLevelIndex = null,
            PremiumRewardSelector premiumRewardSelector = PremiumRewardSelector.Both,
            RewardSelector rewardSelector = RewardSelector.Both)
        {
            return GetRewards(beginLevelIndex, endLevelIndex, premiumRewardSelector, rewardSelector, false);
        }

        // PORTED_RVA: 0x4f5ac7c
        private IEnumerable<ReputationRewardInfo> GetRewards(
            int beginLevelIndex,
            int? endLevelIndex,
            PremiumRewardSelector premiumRewardSelector,
            RewardSelector rewardSelector,
            bool onlyUnlockedByPremium)
        {
            IEnumerable<ReputationRewardInfo> regularRewards = GetRegularRewards(beginLevelIndex, endLevelIndex, premiumRewardSelector, onlyUnlockedByPremium);
            IEnumerable<ReputationRewardInfo> infiniteRewards = GetInfiniteRewards(endLevelIndex, premiumRewardSelector, onlyUnlockedByPremium);
            return rewardSelector switch
            {
                RewardSelector.OnlyRegular => regularRewards,
                RewardSelector.OnlyInfinite => infiniteRewards,
                RewardSelector.Both => regularRewards.Concat(infiniteRewards),
                _ => throw new ArgumentOutOfRangeException(nameof(rewardSelector), rewardSelector, null)
            };
        }

        // PORTED_RVA: 0x4f5adc4
        private IEnumerable<ReputationRewardInfo> GetRegularRewards(
            int beginLevelIndex,
            int? endLevelIndex,
            PremiumRewardSelector premiumRewardSelector,
            bool onlyUnlockedByPremium)
        {
            int currentLevelIndex = endLevelIndex ?? ReputationLevelResource.AvailableLevelIndex;
            foreach ((int levelIndex, ReputationRegularRewardDescription regularRewardDescription) in Description.RegularRewards)
            {
                if (!IsRegularRewardAvailable(currentLevelIndex, levelIndex))
                {
                    yield break;
                }
                if (levelIndex < beginLevelIndex)
                {
                    continue;
                }
                bool matchesPremiumSelector = premiumRewardSelector switch
                {
                    PremiumRewardSelector.OnlyNonPremium => !regularRewardDescription.IsPremium,
                    PremiumRewardSelector.OnlyPremium => regularRewardDescription.IsPremium,
                    PremiumRewardSelector.Both => true,
                    _ => throw new ArgumentOutOfRangeException(nameof(premiumRewardSelector), premiumRewardSelector, null)
                };
                if (!matchesPremiumSelector)
                {
                    continue;
                }
                if (onlyUnlockedByPremium && !IsRegularRewardUnlockedByPremium(levelIndex))
                {
                    continue;
                }
                if (!IsRegularRewardClaimedAtLevel(levelIndex))
                {
                    yield return new ReputationRewardInfo(regularRewardDescription.Reward, regularRewardDescription.IsPremium, levelIndex, ReputationRewardInfo.Type.Regular);
                }
            }
        }

        // PORTED_RVA: 0x4f5ae78
        private IEnumerable<ReputationRewardInfo> GetInfiniteRewards(
            int? targetLevelIndex,
            PremiumRewardSelector premiumRewardSelector,
            bool onlyUnlockedByPremium)
        {
            int currentLevelIndex = targetLevelIndex ?? ReputationLevelResource.AvailableLevelIndex;
            bool available = IsInfiniteRewardAvailable(currentLevelIndex).Item1;
            bool matchesPremiumSelector = premiumRewardSelector switch
            {
                PremiumRewardSelector.OnlyNonPremium => !Description.InfiniteReward.IsPremium,
                PremiumRewardSelector.OnlyPremium => Description.InfiniteReward.IsPremium,
                PremiumRewardSelector.Both => true,
                _ => throw new ArgumentOutOfRangeException(nameof(premiumRewardSelector), premiumRewardSelector, null)
            };
            bool unlocked = !onlyUnlockedByPremium || IsInfiniteRewardUnlockedByPremium();
            if (available && matchesPremiumSelector && unlocked)
            {
                yield return new ReputationRewardInfo(Description.InfiniteReward.Reward, Description.InfiniteReward.IsPremium, -1, ReputationRewardInfo.Type.Infinite);
            }
        }

        // PORTED_RVA: 0x4f5a4dc
        private IEnumerable<ReputationRewardInfo> GetUnclaimedRegularRewards()
        {
            return GetRegularRewards(0, null, PremiumRewardSelector.Both, true);
        }

        // PORTED_RVA: 0x4f5a4f0
        private IEnumerable<ReputationRewardInfo> GetUnclaimedSpecialRewards()
        {
            foreach ((int levelIndex, ReputationSpecialRewardDescription specialRewardDescription) in Description.SpecialRewards)
            {
                (bool available, QuestNodeState state) = IsSpecialRewardAvailable(levelIndex);
                if (!available)
                {
                    yield break;
                }
                if (state == QuestNodeState.Completed && !IsSpecialRewardClaimedAtLevel(levelIndex))
                {
                    yield return new ReputationRewardInfo(specialRewardDescription.Reward, false, levelIndex, ReputationRewardInfo.Type.Special);
                }
            }
        }

        // PORTED_RVA: 0x4f5a570
        private IEnumerable<ReputationRewardInfo> GetUnclaimedInfiniteRewards()
        {
            int availableLevelIndex = ReputationLevelResource.AvailableLevelIndex;
            IEnumerable<ReputationRewardInfo> infiniteRewards = GetInfiniteRewards(availableLevelIndex, PremiumRewardSelector.Both, true);
            if (!infiniteRewards.Any())
            {
                yield break;
            }
            ReputationRewardInfo rewardInfo = infiniteRewards.Single();
            int availableCount = IsInfiniteRewardAvailable(availableLevelIndex).Item2 - _claimedInfinityRewardsCount;
            for (int i = 0; i < availableCount; i++)
            {
                yield return rewardInfo;
            }
        }

        // PORTED_RVA: 0x4f574e8
        public void IncrementAdsWatchedCount()
        {
            if (_adsWatchedLastResetTs <= 0L)
            {
                _adsWatchedLastResetTs = (long)Context.Player.Context.TsNow.Now;
            }
            AdsWatchedCount++;
            Changed();
        }

        // PORTED_RVA: 0x4f58eb8
        private void TryResetAdsWatchedCount()
        {
            if (_adsWatchedLastResetTs <= 0L)
            {
                return;
            }
            if (Context.Player.Context.GlobalTimersModelView.GlobalTimers["single_daily_reset_timer"].GetCompletionInfo(TimeSpan.FromSeconds(_adsWatchedLastResetTs)).Item1)
            {
                AdsWatchedCount = 0;
                _adsWatchedLastResetTs = (long)Context.Player.Context.TsNow.Now;
            }
        }

        // PORTED_RVA: 0x4f5aff4
        private void OnDailyResetTimerCompleted()
        {
            AdsWatchedCount = 0;
            _adsWatchedLastResetTs = (long)Context.Player.Context.TsNow.Now;
            Changed();
        }

        // PORTED_RVA: 0x4f59b80
        public void CallChanged()
        {
            Changed();
        }

        // PORTED_RVA: 0x4f5b0e4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializationUtils.WriteCustomKeyValue(writer, "claimed_regular_reward_indexes", _claimedRegularRewardIndexes.ToList());
            writer.NextValue();
            SerializationUtils.WriteCustomKeyValue(writer, "regular_reward_if_branch_claimed_indexes", _regularRewardIfBranchClaimedIndexes.ToList());
            writer.NextValue();
            writer.WriteKeyValue("claimed_infinity_rewards_count", _claimedInfinityRewardsCount);
            writer.NextValue();
            SerializationUtils.WriteCustomKeyValue(writer, "claimed_special_reward_indexes", _claimedSpecialRewardIndexes.ToList());
            writer.NextValue();
            writer.WriteKeyValue("has_premium", _hasPremium.GetValue());
            writer.NextValue();
            writer.WriteKeyValue("ads_watched_count", AdsWatchedCount);
            writer.NextValue();
            writer.WriteKeyValue("ads_watched_last_reset_ts", _adsWatchedLastResetTs);
            writer.WriteDictionaryEnd();
        }
    }
}
