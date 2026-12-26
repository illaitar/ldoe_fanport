// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor.ZombieHuntingRewardExecutor
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha.DataProvider;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.RewardResultInfo;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Shop.ShopGacha;
using Common.ReactCore;
using Framework.Legacy.Core.AsyncBuilder;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor
{
    public class ZombieHuntingRewardExecutor : BaseCoreController, IGetRewardExecutor, IController
    {
        private readonly GameManager _manager;
        private readonly ShopGuaranteedRewardsGachaViewDescription _gachaViewDescription;
        private readonly IShopDotaGacha _gachaModel;
        private readonly List<SingleRewardInfo> _rewardResults;
        private readonly int _openCount;
        private readonly HashSet<string> _currencyIds;
        private readonly string _analyticsLabel;
        private bool _waitRewardResults;

        // PORTED_RVA: 0x4f4e284
        public bool HasUnclaimedRewards => true;

        // PORTED_RVA: 0x4f4e28c
        public ZombieHuntingRewardExecutor(GameManager manager, IShopDotaGachaControllerProvider dataProvider, int openCount, HashSet<string> currencyIds, string analyticsLabel)
        {
            _manager = manager;
            _gachaViewDescription = (ShopGuaranteedRewardsGachaViewDescription)dataProvider.GachaViewDescription;
            _gachaModel = _manager.Player.ShopDotaGachas[_gachaViewDescription.Id];
            _currencyIds = currencyIds;
            _rewardResults = new List<SingleRewardInfo>();
            _analyticsLabel = analyticsLabel;
            _openCount = openCount;
        }

        // PORTED_RVA: 0x4f4e590
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x4f4e594
        public async IAwaiter<(IEither<IValue, IValue>, IEnumerable<SingleRewardInfo>)> Award()
        {
            string actionId = _openCount < 2
                ? _gachaViewDescription.OpenOneMidseasonBoxActionId
                : _gachaViewDescription.OpenMultipleMidseasonBoxActionId;
            IActionDescription actionDescription = _manager.References.Actions[actionId];
            _waitRewardResults = true;
            _gachaModel.OnRewardResultGachaOpened += OnGachaRewardResultsOpened;
            actionDescription.Price.Pay(_manager.Player, _manager.EntityContext.Arguments, 1);
            _gachaModel.AwardGachaRewards(_manager.Player, _openCount);
            await AsyncExtensions.WaitForConditionAsync(() => !_waitRewardResults);

            foreach (SingleRewardInfo rewardInfo in _rewardResults)
            {
                _manager.AnalyticsManager.SendWeatherZombieOpenChestReward(_analyticsLabel, rewardInfo.Id, (int)rewardInfo.Amount);
            }

            return (ValueExtensions.Consts.EmptyRight, _rewardResults);
        }

        // PORTED_RVA: 0x4f4e65c
        private void OnGachaRewardResultsOpened(List<IRewardResult> mainRewardResults, List<IRewardResult> additionalRewardResults)
        {
            _gachaModel.OnRewardResultGachaOpened -= OnGachaRewardResultsOpened;
            _rewardResults.Clear();
            IEnumerable<SingleRewardResultInfo> rewardResultInfos = RewardInfoCalculator.GetRewardResultInfo(_manager, mainRewardResults, additionalRewardResults);
            foreach (SingleRewardResultInfo rewardResultInfo in rewardResultInfos)
            {
                SingleRewardInfo rewardInfo = SingleRewardBuilderHelper.ConvertSingleRewardResultInfoToSingleRewardInfo(_manager, rewardResultInfo);
                int rarity = 0;
                if (!string.IsNullOrEmpty(rewardInfo.ViewId) && _gachaViewDescription.RewardRarityGroups.ContainsKey(rewardInfo.ViewId))
                {
                    rarity = _gachaViewDescription.RewardRarityGroups[rewardInfo.ViewId].RarityState;
                }

                rewardInfo.SetRarity(rarity);
                rewardInfo.SetRewardType(_currencyIds.Contains(rewardInfo.Id) ? RewardType.Currency : RewardType.Common);
                _rewardResults.Add(rewardInfo);
            }

            _waitRewardResults = false;
        }

        // PORTED_RVA: 0x4f4ebe8
        protected override void OnDeactivate()
        {
            _gachaModel.OnRewardResultGachaOpened -= OnGachaRewardResultsOpened;
        }
    }
}
