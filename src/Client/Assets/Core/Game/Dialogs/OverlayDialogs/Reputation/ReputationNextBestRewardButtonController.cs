// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationNextBestRewardButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description;
using Assets.Core.Game.Dialogs.Seasons.BattlePass.LineRewardsPanel;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationNextBestRewardButtonController : BaseCoreController
    {
        private readonly ReputationDialogContainer _container;
        private readonly GameManager _manager;
        private readonly ReputationDescription _description;
        private readonly ReputationRewardsController _rewardsController;
        private readonly RewardsScrollAnimationController _rewardsScrollAnimationController;
        private List<BestRewardInfo> _bestRewardInfos;
        private BestRewardInfo _currentBestRewardInfo;

        // PORTED_RVA: 0x4f557e8
        public ReputationNextBestRewardButtonController(
            ReputationDialogContainer container,
            GameManager manager,
            ReputationDescription description,
            ReputationRewardsController rewardsController,
            RewardsScrollAnimationController rewardsScrollAnimationController)
        {
            _container = container;
            _manager = manager;
            _description = description;
            _rewardsController = rewardsController;
            _rewardsScrollAnimationController = rewardsScrollAnimationController;
        }

        // PORTED_RVA: 0x4f5e9c8
        protected override void OnActivate()
        {
            _bestRewardInfos = CreateBestRewards();
            UpdateNextBestRewardButton();
            Attach();
        }

        // PORTED_RVA: 0x4f5f244
        private void Attach()
        {
            _container.RewardsScroll.onValueChanged.AddListener(OnScrollPositionChanged);
            _container.NextBestRewardButton.onClick.AddListener(OnNextBestRewardButtonClicked);
        }

        // PORTED_RVA: 0x4f5f35c
        private void Detach()
        {
            _container.RewardsScroll.onValueChanged.RemoveListener(OnScrollPositionChanged);
            _container.NextBestRewardButton.onClick.RemoveListener(OnNextBestRewardButtonClicked);
        }

        // PORTED_RVA: 0x4f5f474
        private void OnNextBestRewardButtonClicked()
        {
            IEither<Unit, BestRewardInfo> currentBestReward = GetCurrentBestReward();
            if (currentBestReward.IsLeft)
            {
                return;
            }
            _currentBestRewardInfo = currentBestReward.AsRight;
            RectTransform itemRect = _rewardsController.RewardCellGroups[_currentBestRewardInfo.Indexes.Item1]
                .OccupiedRewardCells[_currentBestRewardInfo.Indexes.Item2].Item2;
            int position = (int)UiExtension.GetItemPositionRelativeRoot(_container.RewardsScroll.content, itemRect).x;
            _rewardsScrollAnimationController.StartBestRewardAnimation(position, _description.BestRewardAnimationDuration, OnBestRewardScrollFinished);
        }

        // PORTED_RVA: 0x4f5fa48
        private void OnBestRewardScrollFinished()
        {
            _rewardsController.RewardCellGroups[_currentBestRewardInfo.Indexes.Item1]
                .PlayRewardCellAnimation(_currentBestRewardInfo.Indexes.Item2, RewardCellAnimationType.SelectBestReward);
        }

        // PORTED_RVA: 0x4f5ed8c
        private void UpdateNextBestRewardButton()
        {
            IEither<Unit, BestRewardInfo> currentBestReward = GetCurrentBestReward();
            if (currentBestReward.IsLeft)
            {
                _container.SetNextBestReward(null);
                return;
            }
            BestRewardInfo bestRewardInfo = currentBestReward.AsRight;
            IReward reward = bestRewardInfo.Description.IsSpecialReward
                ? _description.SpecialRewards[bestRewardInfo.Description.Level].Reward
                : _description.RegularRewards[bestRewardInfo.Description.Level].Reward;
            IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward);
            SingleRewardInfo singleRewardInfo = rewardInfo.GetInfo().ToList()[bestRewardInfo.Description.PositionInsideCompositeReward];
            Sprite icon = _manager.LoadManager.GetSprite(singleRewardInfo.SpriteId);
            _container.SetNextBestReward(((bestRewardInfo.Description.Level + 1).ToString(), icon));
        }

        // PORTED_RVA: 0x4f5fb08
        private void OnScrollPositionChanged(Vector2 _)
        {
            UpdateNextBestRewardButton();
        }

        // PORTED_RVA: 0x4f5e9f8
        private List<BestRewardInfo> CreateBestRewards()
        {
            IReadOnlyList<ReputationRewardCellsGroup> rewardCellGroups = _rewardsController.RewardCellGroups;
            IDictionary<int, ReputationBestRewardDescription> bestRewards = _description.BestRewards;
            List<BestRewardInfo> result = new List<BestRewardInfo>();
            HashSet<int> usedLevels = new HashSet<int>();
            for (int i = 0; i < rewardCellGroups.Count; i++)
            {
                ReputationRewardCellsGroup rewardGroup = rewardCellGroups[i];
                if (bestRewards.TryGetValue(rewardGroup.GroupRewardInfo.LevelIndex, out ReputationBestRewardDescription bestRewardDescription)
                    && !usedLevels.Contains(bestRewardDescription.Level))
                {
                    result.Add(new BestRewardInfo((i, bestRewardDescription.PositionInsideCompositeReward), bestRewardDescription));
                    usedLevels.Add(bestRewardDescription.Level);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x4f5f758
        private IEither<Unit, BestRewardInfo> GetCurrentBestReward()
        {
            Camera worldCamera = _manager.ModelView.DialogsModel.Dialogs.DialogsCanvas.worldCamera;
            if (_container.RewardsScroll.content.CornersVisibleFromCamera(worldCamera, 0.95f, 2))
            {
                return new Left<Unit, BestRewardInfo>(Unit.unit);
            }
            IList<BestRewardInfo> nextBestRewards = GetNextBestRewards();
            if (nextBestRewards.Count == 0)
            {
                return new Left<Unit, BestRewardInfo>(Unit.unit);
            }
            if (!_rewardsScrollAnimationController.IsBestRewardAnimationAlreadyPlaying)
            {
                return new Right<Unit, BestRewardInfo>(nextBestRewards.First());
            }
            BestRewardInfo? bestReward = nextBestRewards.Cast<BestRewardInfo?>().FirstOrDefault(x => x.Value.IsGreaterIndexThan(_currentBestRewardInfo.Indexes));
            return bestReward.HasValue
                ? (IEither<Unit, BestRewardInfo>)new Right<Unit, BestRewardInfo>(bestReward.Value)
                : new Left<Unit, BestRewardInfo>(Unit.unit);
        }

        // PORTED_RVA: 0x4f5fb0c
        private IList<BestRewardInfo> GetNextBestRewards()
        {
            float viewportHalfWidth = (int)(_container.RewardsScroll.viewport.GetWidth() * 0.5f);
            float contentPosX = _container.RewardsScroll.content.anchoredPosition.x;
            float offset = viewportHalfWidth - contentPosX;
            IReadOnlyList<ReputationRewardCellsGroup> rewardCellGroups = _rewardsController.RewardCellGroups;
            SortedList<float, BestRewardInfo> nextBestRewards = new SortedList<float, BestRewardInfo>(_bestRewardInfos.Count);
            foreach (BestRewardInfo bestRewardInfo in _bestRewardInfos)
            {
                RectTransform itemRect = rewardCellGroups[bestRewardInfo.Indexes.Item1].OccupiedRewardCells[bestRewardInfo.Indexes.Item2].Item2;
                float distance = UiExtension.GetItemPositionRelativeRoot(_container.RewardsScroll.content, itemRect).x - offset;
                if (distance > 0f)
                {
                    nextBestRewards.Add(distance, bestRewardInfo);
                }
            }
            return nextBestRewards.Values;
        }

        // PORTED_RVA: 0x4f5fec8
        protected override void OnDeactivate()
        {
            Detach();
            _rewardsScrollAnimationController.StopAnimation();
            _bestRewardInfos.Clear();
        }
    }
}
