// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationRewardsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description;
using Assets.Core.Game.Dialogs.Seasons.BattlePass.LineRewardsPanel;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.QuestsNew.Nodes;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationRewardsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly ReputationDescription _description;
        private readonly ReputationDialogContainer _container;
        private readonly ReputationModel _model;
        private readonly RewardsScrollAnimationController _rewardsScrollAnimationController;
        private ReputationExperienceAnimationController _experienceAnimationController;
        private ReputationRewardCellsGroupContainer _rewardCellGroupPrefab;

        // PORTED_RVA: 0x4f62334
        // PORTED_RVA: 0x4f6233c
        public IReadOnlyList<ReputationRewardCellsGroup> RewardCellGroups { get; private set; }

        // PORTED_RVA: 0x4f55758
        public ReputationRewardsController(
            GameManager manager,
            ReputationDescription description,
            ReputationDialogContainer container,
            ReputationModel model,
            RewardsScrollAnimationController rewardsScrollAnimationController)
        {
            _manager = manager;
            _description = description;
            _container = container;
            _model = model;
            _rewardsScrollAnimationController = rewardsScrollAnimationController;
        }

        // PORTED_RVA: 0x4f62344
        protected override void OnActivate()
        {
            InitRewards();
            _experienceAnimationController = new ReputationExperienceAnimationController(_manager, _model, _rewardsScrollAnimationController, RewardCellGroups);
            _experienceAnimationController.Activate();
            Attach();
        }

        // PORTED_RVA: 0x4f623f4
        private void InitRewards()
        {
            _rewardCellGroupPrefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>("prefab_ReputationRewardCellsGroup").GetComponent<ReputationRewardCellsGroupContainer>();
            RewardCellGroups = InstantiateRewardCellGroups(GetAllRewardInfos());
            _container.RebuildRewardsLayout();
        }

        // PORTED_RVA: 0x4f624f8
        private void Attach()
        {
            _model.ReputationLevelResource.OnExperienceAmountChanged += OnExperienceAmountChanged;
            _manager.Player.QuestsCollection.QuestCompleted += OnQuestCompleted;
        }

        // PORTED_RVA: 0x4f62a80
        private void Detach()
        {
            _model.ReputationLevelResource.OnExperienceAmountChanged -= OnExperienceAmountChanged;
            _manager.Player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
        }

        // PORTED_RVA: 0x4f62be4
        private void OnExperienceAmountChanged(double _1, double _2, double _3)
        {
            UpdateRewards();
        }

        // PORTED_RVA: 0x4f62ea8
        private void OnQuestCompleted(string _)
        {
            UpdateRewards();
        }

        // PORTED_RVA: 0x4f62be8
        public void UpdateRewards()
        {
            foreach (ReputationRewardCellsGroup rewardCellGroup in RewardCellGroups)
            {
                ReputationRewardLockState lockState = GetRewardLockState(rewardCellGroup.GroupRewardInfo.RewardType, rewardCellGroup.GroupRewardInfo.LevelIndex);
                rewardCellGroup.SetState(lockState);
            }
        }

        // PORTED_RVA: 0x4f6265c
        private (List<ReputationGroupRewardInfo>, List<ReputationGroupRewardInfo>, ReputationGroupRewardInfo) GetAllRewardInfos()
        {
            return (GetRegularRewardInfos(), GetSpecialRewardInfos(), GetInfiniteRewardInfo());
        }

        // PORTED_RVA: 0x4f62eec
        private List<ReputationGroupRewardInfo> GetRegularRewardInfos()
        {
            List<ReputationGroupRewardInfo> result = new List<ReputationGroupRewardInfo>();
            for (int i = 0; i < _description.RegularRewards.Count; i++)
            {
                ReputationRegularRewardDescription regularRewardDescription = _description.RegularRewards[i];
                IReward reward = regularRewardDescription.Reward;
                bool isBigReward = regularRewardDescription.IsBigReward;
                bool isPremium = regularRewardDescription.IsPremium;
                List<SingleRewardInfo> infos = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward).GetInfo().ToList();
                result.Add(new ReputationGroupRewardInfo(infos, isBigReward ? ReputationRewardViewType.BigStandard : ReputationRewardViewType.Standard, i, isPremium));
            }
            return result;
        }

        // PORTED_RVA: 0x4f633dc
        private List<ReputationGroupRewardInfo> GetSpecialRewardInfos()
        {
            List<ReputationGroupRewardInfo> result = new List<ReputationGroupRewardInfo>();
            foreach ((int levelIndex, ReputationSpecialRewardDescription specialRewardDescription) in _description.SpecialRewards)
            {
                IReward reward = specialRewardDescription.Reward;
                List<SingleRewardInfo> infos = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward).GetInfo().ToList();
                result.Add(new ReputationGroupRewardInfo(infos, ReputationRewardViewType.Special, levelIndex, false));
            }
            return result;
        }

        // PORTED_RVA: 0x4f639c8
        private ReputationGroupRewardInfo GetInfiniteRewardInfo()
        {
            int maxLevel = _description.MaxLevel;
            ReputationInfiniteRewardDescription infiniteReward = _description.InfiniteReward;
            IReward reward = infiniteReward.Reward;
            List<SingleRewardInfo> infos = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward).GetInfo().ToList();
            return new ReputationGroupRewardInfo(infos, ReputationRewardViewType.Infinite, maxLevel, infiniteReward.IsPremium);
        }

        // PORTED_RVA: 0x4f62708
        private List<ReputationRewardCellsGroup> InstantiateRewardCellGroups(
            (List<ReputationGroupRewardInfo>, List<ReputationGroupRewardInfo>, ReputationGroupRewardInfo) rewards)
        {
            List<ReputationRewardCellsGroup> groups = new List<ReputationRewardCellsGroup>();
            for (int levelIndex = 0; levelIndex < rewards.Item1.Count; levelIndex++)
            {
                ReputationGroupRewardInfo regularRewardInfo = rewards.Item1[levelIndex];
                if (_description.SpecialRewards.TryGetValue(levelIndex, out ReputationSpecialRewardDescription specialRewardDescription))
                {
                    ReputationGroupRewardInfo specialRewardInfo = rewards.Item2.FirstOrDefault(info => info.LevelIndex == levelIndex);
                    if (specialRewardDescription.BeforeRegularRewards)
                    {
                        TryAddMultipleRewardCellGroups(groups, specialRewardInfo, regularRewardInfo);
                    }
                    else
                    {
                        TryAddMultipleRewardCellGroups(groups, regularRewardInfo, specialRewardInfo);
                    }
                }
                else
                {
                    TryAddRewardCellGroup(regularRewardInfo, groups);
                }
            }
            TryAddRewardCellGroup(rewards.Item3, groups);
            return groups;
        }

        // PORTED_RVA: 0x4f63dc4
        private void TryAddMultipleRewardCellGroups(ICollection<ReputationRewardCellsGroup> groups, params ReputationGroupRewardInfo[] orderedRewardInfos)
        {
            foreach (ReputationGroupRewardInfo groupRewardInfo in orderedRewardInfos)
            {
                TryAddRewardCellGroup(groupRewardInfo, groups);
            }
        }

        // PORTED_RVA: 0x4f63bfc
        private void TryAddRewardCellGroup(ReputationGroupRewardInfo groupRewardInfo, ICollection<ReputationRewardCellsGroup> groups)
        {
            IEither<Unit, ReputationRewardCellsGroup> createdGroup = CreateRewardCellGroup(groupRewardInfo);
            if (!createdGroup.IsLeft)
            {
                groups.Add(createdGroup.AsRight);
            }
        }

        // PORTED_RVA: 0x4f63e54
        private IEither<Unit, ReputationRewardCellsGroup> CreateRewardCellGroup(ReputationGroupRewardInfo groupRewardInfo)
        {
            if (groupRewardInfo.IsEmpty)
            {
                return new Left<Unit, ReputationRewardCellsGroup>(Unit.unit);
            }
            ReputationRewardCellsGroupContainer container = _container.CreateRewardGroupContainer(_rewardCellGroupPrefab);
            ReputationRewardCellsGroup rewardCellsGroup = new ReputationRewardCellsGroup(_manager, container, groupRewardInfo);
            rewardCellsGroup.Activate();
            rewardCellsGroup.Setup(GetRewardLockState(groupRewardInfo.RewardType, groupRewardInfo.LevelIndex));
            return new Right<Unit, ReputationRewardCellsGroup>(rewardCellsGroup);
        }

        // PORTED_RVA: 0x4f62eac
        private ReputationRewardLockState GetRewardLockState(ReputationRewardViewType type, int rewardLevelIndex)
        {
            return type switch
            {
                ReputationRewardViewType.Standard or ReputationRewardViewType.BigStandard => GetRegularRewardLockState(rewardLevelIndex),
                ReputationRewardViewType.Special => GetSpecialRewardLockState(rewardLevelIndex),
                ReputationRewardViewType.Infinite => GetInfiniteRewardLockState(),
                _ => ReputationRewardLockState.Unlocked
            };
        }

        // PORTED_RVA: 0x4f63fbc
        private ReputationRewardLockState GetRegularRewardLockState(int rewardLevelIndex)
        {
            if (!_model.IsRegularRewardUnlockedByPremium(rewardLevelIndex))
            {
                return ReputationRewardLockState.PremiumLocked;
            }
            bool claimed = _model.IsRegularRewardClaimedAtLevel(rewardLevelIndex);
            bool available = _model.IsRegularRewardAvailable(rewardLevelIndex);
            bool isNext = _model.IsNextLevelRegularReward(rewardLevelIndex);
            if (!available && !isNext)
            {
                return ReputationRewardLockState.Locked;
            }
            if (claimed)
            {
                return ReputationRewardLockState.Taken;
            }
            return available ? ReputationRewardLockState.ReadyToBeTaken : ReputationRewardLockState.Unlocked;
        }

        // PORTED_RVA: 0x4f64074
        private ReputationRewardLockState GetSpecialRewardLockState(int rewardLevelIndex)
        {
            (bool available, QuestNodeState questState) = _model.IsSpecialRewardAvailable(rewardLevelIndex);
            bool claimed = _model.IsSpecialRewardClaimedAtLevel(rewardLevelIndex);
            if (!available || (questState != QuestNodeState.InProcess && questState != QuestNodeState.Completed))
            {
                return ReputationRewardLockState.Locked;
            }
            if (claimed)
            {
                return ReputationRewardLockState.Taken;
            }
            return questState == QuestNodeState.Completed ? ReputationRewardLockState.ReadyToBeTaken : ReputationRewardLockState.Unlocked;
        }

        // PORTED_RVA: 0x4f640f4
        private ReputationRewardLockState GetInfiniteRewardLockState()
        {
            if (!_model.IsInfiniteRewardUnlockedByPremium())
            {
                return ReputationRewardLockState.PremiumLocked;
            }
            bool available = _model.IsInfiniteRewardAvailable();
            int unclaimedCount = _model.GetAllUnclaimedRewardsCount(_manager);
            if (!available)
            {
                return ReputationRewardLockState.Locked;
            }
            return unclaimedCount > 0 ? ReputationRewardLockState.ReadyToBeTaken : ReputationRewardLockState.Unlocked;
        }

        // PORTED_RVA: 0x4f64174
        protected override void OnDeactivate()
        {
            Detach();
            _experienceAnimationController.Deactivate();
            foreach (ReputationRewardCellsGroup rewardCellGroup in RewardCellGroups)
            {
                rewardCellGroup.Deactivate();
            }
            _container.ReleaseRewardGroups();
        }
    }
}
