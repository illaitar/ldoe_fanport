// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumRewardsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views.Packs.TrophyRoadPremium;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumRewardsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly PremiumRewardsContainer _container;
        private readonly PremiumDescription _description;
        private readonly List<PartRewardsInfo> _allChaptersRewardsInfo;
        private readonly List<PremiumRewardListItemModel> _currentRewardsList;
        private const float _borderOffset = 0.01f;
        private double _previousPosition;

        // PORTED_RVA: 0x4e103cc
        public PremiumRewardsController(GameManager manager, PremiumRewardsContainer container, PremiumDescription description)
        {
            _allChaptersRewardsInfo = new List<PartRewardsInfo>();
            _currentRewardsList = new List<PremiumRewardListItemModel>();
            _previousPosition = -1.0;
            _manager = manager;
            _container = container;
            _description = description;
            ReloadRewardsInfo();
        }

        // PORTED_RVA: 0x4e10624
        protected override void OnActivate()
        {
            _container.OsaAdapter.ItemsApplied += OnRewardsApplied;
            ApplyRewards();
        }

        // PORTED_RVA: 0x4e1081c
        public void Refresh()
        {
            ReloadRewardsInfo();
            ApplyRewards();
        }

        // PORTED_RVA: 0x4e104fc
        private void ReloadRewardsInfo()
        {
            _allChaptersRewardsInfo.Clear();
            _allChaptersRewardsInfo.AddRange(_manager.Player.TrophyRoad.GetAllChaptersRewardsInfo(_manager, true));
        }

        // PORTED_RVA: 0x4e10754
        private void ApplyRewards()
        {
            _currentRewardsList.Clear();
            BuildRewards();
            _container.SetRewardsLayoutState(_currentRewardsList.Count == 0, _description.EmptyRewardsLabel);
            _container.OsaAdapter.SetItems(_manager, _currentRewardsList, 500f);
        }

        // PORTED_RVA: 0x4e10a1c
        private void OnRewardsApplied()
        {
            _container.OsaAdapter.ScrollPositionChanged -= OnScrollPositionChanged;
            _container.OsaAdapter.SetNormalizedPosition(0.0);
            double position = _container.OsaAdapter.GetNormalizedPosition();
            SetArrows(position);
            _previousPosition = position;
            _container.OsaAdapter.ScrollPositionChanged += OnScrollPositionChanged;
        }

        // PORTED_RVA: 0x4e10bf0
        private void OnScrollPositionChanged(double position)
        {
            if (Math.Abs(position - _previousPosition) < _borderOffset)
            {
                return;
            }

            _previousPosition = position;
            SetArrows(position);
        }

        // PORTED_RVA: 0x4e10b8c
        private void SetArrows(double position)
        {
            _container.SetActiveLeftArrow(position > _borderOffset);
            _container.SetActiveRightArrow(position < 1f - _borderOffset);
        }

        // PORTED_RVA: 0x4e10834
        private void BuildRewards()
        {
            foreach (PartRewardsInfo rewardsInfo in _allChaptersRewardsInfo)
            {
                TrophyRoadRewardCellState cellState = rewardsInfo.ClaimAvailable ? TrophyRoadRewardCellState.ClaimAvailable : TrophyRoadRewardCellState.Unclaimed;
                if (rewardsInfo.PremiumRewardsShowSyncFirst)
                {
                    AddRewards(_currentRewardsList, rewardsInfo.PremiumSyncRewardsInfo, cellState);
                    AddRewards(_currentRewardsList, rewardsInfo.PremiumRewardsInfo, cellState);
                }
                else
                {
                    AddRewards(_currentRewardsList, rewardsInfo.PremiumRewardsInfo, cellState);
                    AddRewards(_currentRewardsList, rewardsInfo.PremiumSyncRewardsInfo, cellState);
                }
            }
        }

        // PORTED_RVA: 0x4e10c80
        private static void AddRewards(ICollection<PremiumRewardListItemModel> rewards, IEnumerable<SingleRewardInfo> rewardInfos, TrophyRoadRewardCellState cellState)
        {
            if (rewardInfos == null)
            {
                return;
            }

            foreach (SingleRewardInfo rewardInfo in rewardInfos)
            {
                rewardInfo.SetRewardType(rewardInfo.RewardType >= RewardType.BluePrint ? rewardInfo.RewardType : RewardType.Premium);
                rewardInfo.SetRewardLockType(RewardLockType.Unlock);
                rewardInfo.SetClaimed(false);
                rewardInfo.SetClaimAvailable(cellState == TrophyRoadRewardCellState.ClaimAvailable);
                rewards.Add(new PremiumRewardListItemModel(rewardInfo, cellState));
            }
        }

        // PORTED_RVA: 0x4e1104c
        protected override void OnDeactivate()
        {
            _container.OsaAdapter.ItemsApplied -= OnRewardsApplied;
            _container.OsaAdapter.ScrollPositionChanged -= OnScrollPositionChanged;
            _container.OsaAdapter.Clear();
        }
    }
}
