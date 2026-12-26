// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.RewardsGroupProgressAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.Any.Tween;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Seasons.BattlePass.LineRewardsPanel;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class RewardsGroupProgressAnimationController : BaseCoreController, IRewardViewInfo
    {
        private readonly RewardsScrollAnimationController _rewardsScrollAnimationController;
        private readonly RewardProgressAnimationContainer _container;
        private readonly ReputationRewardCellsGroup _rewardCellsGroup;
        private readonly bool _isInfiniteReward;
        private IEither<Unit, Action> _animationFinishedCallback;

        // PORTED_RVA: 0x4f4f768
        public bool IsPlaying => _container.IsPlaying;

        // PORTED_RVA: 0x4f51f9c
        public ReputationGroupRewardInfo GroupRewardInfo => _rewardCellsGroup.GroupRewardInfo;

        // PORTED_RVA: 0x4f525e8
        // PORTED_RVA: 0x4f525f0
        public int RewardPosition { get; private set; }

        // PORTED_RVA: 0x4f525f8
        // PORTED_RVA: 0x4f52600
        public int RewardWidth { get; private set; }

        // PORTED_RVA: 0x4f4fe0c
        public RewardsGroupProgressAnimationController(
            RewardsScrollAnimationController rewardsScrollAnimationController,
            RewardProgressAnimationContainer container,
            ReputationRewardCellsGroup rewardCellsGroup)
        {
            _rewardsScrollAnimationController = rewardsScrollAnimationController;
            _container = container;
            _rewardCellsGroup = rewardCellsGroup;
            _isInfiniteReward = _rewardCellsGroup.GroupRewardInfo.RewardType == ReputationRewardViewType.Infinite;
            _animationFinishedCallback = new Left<Unit, Action>(Unit.unit);
        }

        // PORTED_RVA: 0x4f52608
        protected override void OnActivate()
        {
            RewardPosition = (int)UiExtension.GetItemPositionRelativeRoot(_rewardsScrollAnimationController.ScrollRect.content, _container.Root).x;
            RewardWidth = (int)_container.Root.GetWidth();
        }

        // PORTED_RVA: 0x4f51eb4
        public void PlayAnimation(float from, float to, float duration, Action onFinishCallback = null)
        {
            _container.PlayProgressAnimation(from, to, duration, OnAnimationFinished);
            _animationFinishedCallback = onFinishCallback.AsOptional();
        }

        // PORTED_RVA: 0x4f51c10
        public void StopAnimation()
        {
            _container.StopProgressAnimation();
        }

        // PORTED_RVA: 0x4f514bc
        public void SetProgressInstantly(float progress)
        {
            _container.SetProgressInstantly(progress);
            OnAnimationFinishedWithLevelProgress(Mathf.Clamp01(progress));
        }

        // PORTED_RVA: 0x4f52714
        private void OnAnimationFinished(TweenAnimation _)
        {
            OnAnimationFinishedWithLevelProgress(_container.ProgressBarImage.fillAmount);
            if (_animationFinishedCallback.IsRight)
            {
                _animationFinishedCallback.AsRight();
            }
        }

        // PORTED_RVA: 0x4f52698
        private void OnAnimationFinishedWithLevelProgress(float levelProgress)
        {
            bool isMaxProgress = IsMaxProgress(levelProgress);
            LevelProgressState state = !isMaxProgress
                ? LevelProgressState.NotAchieved
                : (_isInfiniteReward ? LevelProgressState.InfiniteRewardAchieved : LevelProgressState.StandardRewardAchieved);
            _container.SetLevelProgressState(state);
            if (isMaxProgress)
            {
                AchieveLevel();
            }
        }

        // PORTED_RVA: 0x4f52880
        private void AchieveLevel()
        {
            if (_isInfiniteReward)
            {
                _rewardCellsGroup.PlayRewardCellAnimation(0, RewardCellAnimationType.AchieveInfiniteReward);
            }
        }

        // PORTED_RVA: 0x4f52860
        private static bool IsMaxProgress(float progress)
        {
            return Mathf.Abs(progress - 1f) < Mathf.Epsilon;
        }

        // PORTED_RVA: 0x4f52938
        protected override void OnDeactivate()
        {
        }
    }
}
