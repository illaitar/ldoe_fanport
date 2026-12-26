// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor.ReputationRewardExecutorController
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Game.Dialogs.OverlayDialogs.WarningMessageDialog;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Common.ReactCore;
using Framework.Legacy.Core.AsyncBuilder;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor
{
    public sealed class ReputationRewardExecutorController : BaseCoreController, IGetRewardExecutor, IController
    {
        private readonly GameManager _manager;
        private readonly ReputationModel _model;
        private readonly int _maxRewardsCount;
        private readonly List<SingleRewardInfo> _awardedRewardsInfo;

        // PORTED_RVA: 0x4f4a1a4
        public bool HasUnclaimedRewards => _model.GetAllUnclaimedRewardsCount(_manager) > 0;

        // PORTED_RVA: 0x4f4a4d8
        public ReputationRewardExecutorController(GameManager manager, ReputationModel model, int maxRewardsCount)
        {
            _awardedRewardsInfo = new List<SingleRewardInfo>();
            _manager = manager;
            _model = model;
            _maxRewardsCount = maxRewardsCount;
        }

        // PORTED_RVA: 0x4f4a59c
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x4f4a5a0
        public async IAwaiter<(IEither<IValue, IValue>, IEnumerable<SingleRewardInfo>)> Award()
        {
            if (!_inited)
            {
                List<SingleRewardInfo> resultCopy = new List<SingleRewardInfo>(_awardedRewardsInfo);
                _awardedRewardsInfo.Clear();
                return (ValueExtensions.Consts.EmptyLeft, resultCopy);
            }

            int rewardsToClaimCount = 0;
            int singleRewardsCount = 0;
            foreach (ReputationRewardInfo rewardInfo in _model.GetUnclaimedRewards())
            {
                singleRewardsCount += rewardInfo.GetSingleRewardInfos(_manager).Count();
                rewardsToClaimCount++;
                if (singleRewardsCount >= _maxRewardsCount)
                {
                    break;
                }
            }

            (IEither<IValue, IValue> result, IReadOnlyList<ReputationRewardInfo> claimedRewards) = await _model.ClaimFirstUnclaimedRewardsAsync(_manager, rewardsToClaimCount);
            _awardedRewardsInfo.AddRange(claimedRewards.SelectMany(reward => reward.GetSingleRewardInfos(_manager)));
            List<SingleRewardInfo> awardedCopy = _awardedRewardsInfo.ToList();
            _awardedRewardsInfo.Clear();
            ServerErrorNotifier.NotifyIfServerError(result, _manager);
            return (result, awardedCopy);
        }

        // PORTED_RVA: 0x4f4a668
        protected override void OnDeactivate()
        {
            _awardedRewardsInfo.Clear();
        }
    }
}
