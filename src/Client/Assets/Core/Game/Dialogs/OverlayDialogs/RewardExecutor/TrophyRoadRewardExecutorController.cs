// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor.TrophyRoadRewardExecutorController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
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
    public class TrophyRoadRewardExecutorController : BaseCoreController, IGetRewardExecutor, IController
    {
        private readonly GameManager _manager;
        private readonly ITrophyRoadModel _model;
        private readonly int _maxRewardsCount;
        private readonly int _maxBlueprintRewardsCount;
        private readonly List<SingleRewardInfo> _awardedRewardsInfo;
        private Queue<(ITrophyRoadChapter, ITrophyRoadChapterPart)> _unclaimedParts;

        // PORTED_RVA: 0x4f4bcec
        public bool HasUnclaimedRewards => _inited && _unclaimedParts.Count > 0;

        // PORTED_RVA: 0x4f4bd4c
        public TrophyRoadRewardExecutorController(GameManager manager, int maxRewardsCount, int maxBlueprintRewardsCount)
        {
            _awardedRewardsInfo = new List<SingleRewardInfo>();
            _manager = manager;
            _maxRewardsCount = maxRewardsCount;
            _maxBlueprintRewardsCount = maxBlueprintRewardsCount;
            _model = _manager.Player.TrophyRoad;
        }

        // PORTED_RVA: 0x4f4be28
        protected override void OnActivate()
        {
            _unclaimedParts = GetUnclaimedCompletedParts();
        }

        // PORTED_RVA: 0x4f4be48
        private Queue<(ITrophyRoadChapter, ITrophyRoadChapterPart)> GetUnclaimedCompletedParts()
        {
            Queue<(ITrophyRoadChapter, ITrophyRoadChapterPart)> result = new Queue<(ITrophyRoadChapter, ITrophyRoadChapterPart)>();
            foreach (ITrophyRoadChapter chapter in _model.AllChapters)
            {
                foreach (ITrophyRoadChapterPart part in chapter.Parts.Values)
                {
                    if (part.Completed)
                    {
                        if (!_model.ThereIsAnyPremium(chapter) || part.PremiumRewardsClaimed)
                        {
                            if (part.FreeRewardsClaimed)
                            {
                                continue;
                            }
                        }

                        result.Enqueue((chapter, part));
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4f4c730
        public async IAwaiter<(IEither<IValue, IValue>, IEnumerable<SingleRewardInfo>)> Award()
        {
            if (!_inited)
            {
                List<SingleRewardInfo> resultCopy = new List<SingleRewardInfo>(_awardedRewardsInfo);
                _awardedRewardsInfo.Clear();
                return (ValueExtensions.Consts.EmptyLeft, resultCopy);
            }

            List<ITrophyRoadChapterPart> awardedChapterParts = new List<ITrophyRoadChapterPart>();
            while (_unclaimedParts.Count > 0)
            {
                (ITrophyRoadChapter chapter, ITrophyRoadChapterPart part) = _unclaimedParts.Peek();
                bool hasPremium = _model.ThereIsAnyPremium(chapter);
                PartRewardsInfo partRewardsInfo = part.GetPartRewardsInfo(_manager, true, true);
                IEnumerable<SingleRewardInfo> freeRewards = partRewardsInfo.GetFreeRewardsInfo();
                IEnumerable<SingleRewardInfo> premiumRewards = partRewardsInfo.GetPremiumRewardsInfo();

                int regularRewardsCount = freeRewards.Count(reward => (int)reward.RewardType < 2);
                int blueprintRewardsCount = freeRewards.Count(reward => (int)reward.RewardType > 1);
                int premiumBlueprintRewardsCount = 0;

                if (hasPremium)
                {
                    regularRewardsCount += premiumRewards.Count(reward => (int)reward.RewardType < 2);
                    premiumBlueprintRewardsCount = premiumRewards.Count(reward => (int)reward.RewardType > 1);
                }

                if (_awardedRewardsInfo.Count(reward => (int)reward.RewardType < 2) + regularRewardsCount > _maxRewardsCount)
                {
                    break;
                }

                if (_awardedRewardsInfo.Count(reward => (int)reward.RewardType > 1) + blueprintRewardsCount + premiumBlueprintRewardsCount > _maxBlueprintRewardsCount)
                {
                    break;
                }

                awardedChapterParts.Add(part);

                if (!part.FreeRewardsClaimed)
                {
                    IEither<IValue, IEnumerable<SingleRewardInfo>> freeResult = await part.ClaimFreeRewards(_manager);
                    if (freeResult.IsLeft)
                    {
                        List<SingleRewardInfo> resultCopy = new List<SingleRewardInfo>(_awardedRewardsInfo);
                        _awardedRewardsInfo.Clear();
                        SetAwarded(awardedChapterParts);
                        return (ValueExtensions.Consts.EmptyLeft, resultCopy);
                    }

                    _awardedRewardsInfo.AddRange(freeResult.AsRight);
                }

                if (!part.PremiumRewardsClaimed)
                {
                    IEither<IValue, IEnumerable<SingleRewardInfo>> premiumResult = await part.ClaimPremiumRewards(_manager);
                    if (premiumResult.IsLeft)
                    {
                        List<SingleRewardInfo> resultCopy = new List<SingleRewardInfo>(_awardedRewardsInfo);
                        _awardedRewardsInfo.Clear();
                        SetAwarded(awardedChapterParts);
                        return (ValueExtensions.Consts.EmptyLeft, resultCopy);
                    }

                    _awardedRewardsInfo.AddRange(MarkBlueprints(premiumResult.AsRight));
                }

                part.SetAwarded();
                _unclaimedParts.Dequeue();
            }

            List<SingleRewardInfo> awardedCopy = new List<SingleRewardInfo>(_awardedRewardsInfo);
            _awardedRewardsInfo.Clear();
            SetAwarded(awardedChapterParts);
            return (ValueExtensions.Consts.EmptyRight, awardedCopy);
        }

        // PORTED_RVA: 0x4f4c7fc
        private IEnumerable<SingleRewardInfo> MarkBlueprints(IEnumerable<SingleRewardInfo> rewards)
        {
            return rewards.Select(reward =>
            {
                reward.SetRewardType((int)reward.RewardType > 1 ? RewardType.BluePrint : RewardType.Premium);
                return reward;
            });
        }

        // PORTED_RVA: 0x4f4c8f4
        private void SetAwarded(List<ITrophyRoadChapterPart> awardedChapterParts)
        {
            _model.SetAwarded();
            foreach (ITrophyRoadChapterPart part in awardedChapterParts)
            {
                part.SetAwarded();
            }
        }

        // PORTED_RVA: 0x4f4cb10
        protected override void OnDeactivate()
        {
            _awardedRewardsInfo.Clear();
        }
    }
}
