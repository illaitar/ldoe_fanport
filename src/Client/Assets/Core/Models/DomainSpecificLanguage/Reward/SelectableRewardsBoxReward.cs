// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SelectableRewardsBoxReward
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Game.Shop.Controllers.Abonement;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopAbonement;
using Assets.Core.Models.Users;
using Client.Manager.ModelViews;
using Core.Game.Shop.Controllers.Abonement;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SelectableRewardsBoxReward : Reward
    {
        private readonly string _type;
        private readonly int _randomBoxIndex;
        private readonly IReadOnlyList<IReward> _manualRewards;
        private readonly IAmount _randomSeed;

        // PORTED_RVA: 0x471dbb8
        public string Rarity { get; }

        // PORTED_RVA: 0x471dbc0
        public string RewardsSelectionType => _type;

        // PORTED_RVA: 0x471dbc8
        public SelectableRewardsBoxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Rarity = descrNode.GetString("rarity", "");
            IDictionary<string, object> rewardsNode = descrNode.GetNode("rewards");
            _type = rewardsNode.GetString("type", "");
            _randomBoxIndex = rewardsNode.GetInt("random_box_index", 0);
            _manualRewards = BuildManualRewards(rewardsNode);
            if (_type == "random")
            {
                _randomSeed = FactoryManager.Factory.Build<IAmount>(rewardsNode.GetValue<object>("random_seed"));
            }
        }

        // PORTED_RVA: 0x471e43c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            throw new NotSupportedException("SelectableRewardsBoxReward не может быть вызван как обычный ревард - ему нужен асинхронный контекст");
        }

        // PORTED_RVA: 0x471e488
        protected override IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            return InnerAward(entity, arguments);
        }

        // PORTED_RVA: 0x471e48c
        // PORTED_RVA: 0x471fe78
        // PORTED_RVA: 0x4720e0c
        private async IAwaiter<IRewardResult> InnerAward(IEntity entity, IArguments arguments)
        {
            BattlePassRewardContext context = (BattlePassRewardContext)arguments.GetObject("battle_pass_reward_context");
            context.Deconstruct(
                out int currentRewardsBoxIndex,
                out int remainingRewardsBoxes,
                out bool isPremium,
                out int currentLevelIndex,
                out bool rewardSeasonActive,
                out GameManager manager,
                out int infinityRewardIndex,
                out Circuit circuit);

            (IReadOnlyList<IReward> rewards, string poolId) = GetRewards(entity.Context.Player, arguments, infinityRewardIndex, manager);
            if (rewards.Count == 0)
            {
                CrashlyticsManager.LogException(new FirstCustomException($"Reward box on level {currentLevelIndex} yielded 0 rewards", new StackTrace().ToString()));
                return new EmptyRewardResult(Type, global::Models.Extensions.ValueExtensions.Consts.EmptyLeft);
            }

            List<SingleRewardInfo> rewardInfos = rewards.Select(reward => FactoryManager.Factory.Build<IRewardInfo>(reward.Type, reward).GetInfo().First()).ToList();
            string chestLabel = _type == "random" ? Rarity + "_" + poolId : string.Format("manual_{0}", currentLevelIndex + 1);
            Dictionary<string, object> dialogParam = new Dictionary<string, object>();
            dialogParam.Add("tooltip_mode", false);
            dialogParam.Add("reward_infos", rewardInfos);
            dialogParam.Add("current_box_index", remainingRewardsBoxes);
            dialogParam.Add("remaining_boxes", currentRewardsBoxIndex);
            dialogParam.Add("rarity_pool", Rarity);
            dialogParam.Add("chest_label", chestLabel);
            dialogParam.Add("is_infinity", arguments.GetBool("is_infinity", false));
            dialogParam.Add("circuit", circuit);

            bool hasMoreBoxes = remainingRewardsBoxes + 1 < currentRewardsBoxIndex;
            string analyticsCategory = rewardSeasonActive
                ? BattlePassHelper.GetCurrentSeasonAnalyticsCategory(entity.Context.Player)
                : BattlePassHelper.GetPreviousSeasonAnalyticsCategory(entity.Context.Player);

            (IEither<IValue, IValue> success, SingleRewardInfo chosenInfo) = rewardSeasonActive
                ? await OpenDialogAndAwardChosenReward(dialogParam, (rewards, poolId), entity, arguments, isPremium, analyticsCategory, chestLabel, circuit)
                : await AwardRandomReward((rewards, poolId), entity, arguments, isPremium, currentLevelIndex, analyticsCategory, manager, circuit);

            if (success.IsLeft || !hasMoreBoxes)
            {
                HideChooseOneDialog(entity);
            }

            return new SelectableRewardsBoxRewardResult(Type, success, new List<SingleRewardInfo> { chosenInfo });
        }

        // PORTED_RVA: 0x471e58c
        // PORTED_RVA: 0x4720e64
        // PORTED_RVA: 0x47219dc
        private async IAwaiter<(IEither<IValue, IValue>, SingleRewardInfo)> OpenDialogAndAwardChosenReward(IDictionary<string, object> dialogParam, (IReadOnlyList<IReward>, string) rewards, IEntity entity, IArguments args, bool isPremium, string analyticsCategory, string chestLabel, Circuit circuit)
        {
            (bool opened, IShowDialogIntention intention) = OpenChooseOneDialog(entity, dialogParam);
            if (!opened)
            {
                return (global::Models.Extensions.ValueExtensions.Consts.EmptyLeft, null);
            }

            (bool accepted, BattlePassChooseOneDialogResult dialogResult) = await intention.GetResult<BattlePassChooseOneDialogResult>();
            dialogResult.Deconstruct(out int rewardIndex, out SingleRewardInfo rewardInfo, out bool userChoseRandom);
            if (!accepted)
            {
                return (global::Models.Extensions.ValueExtensions.Consts.EmptyLeft, null);
            }

            if ((int)rewardInfo.RewardType < 2)
            {
                rewardInfo.SetRewardType(isPremium ? RewardType.Premium : RewardType.Common);
            }

            IRewardResult result = await rewards.Item1[rewardIndex].AwardAsync(entity, args);
            if (!result.Success.IsLeft)
            {
                SendClaimAnalytics(entity, analyticsCategory, chestLabel, userChoseRandom, rewardInfo, circuit);
                BattlePassHelper.PlayerStorage.SetRewardBoxClaimed(entity.Context.Player, Rarity);
            }

            return (result.Success, rewardInfo);
        }

        // PORTED_RVA: 0x471e71c
        private (bool, IShowDialogIntention) OpenChooseOneDialog(IEntity entity, IDictionary<string, object> param)
        {
            DialogParams dialogParams = new DialogParams("battle_pass_choose_one_dialog", param);
            (bool opened, IShowDialogIntention intention) = entity.Context.ModelView.DialogsModel.ShowOverlayDialog(dialogParams);
            return (opened, opened ? intention : null);
        }

        // PORTED_RVA: 0x471e8a4
        private void HideChooseOneDialog(IEntity entity)
        {
            var overlayDialogs = entity.Context.ModelView.DialogsModel.OverlayDialogs;
            if (overlayDialogs != null)
            {
                overlayDialogs.Hide("battle_pass_choose_one_dialog");
            }
        }

        // PORTED_RVA: 0x471e974
        // PORTED_RVA: 0x471f3f0
        // PORTED_RVA: 0x471fe20
        private async IAwaiter<(IEither<IValue, IValue>, SingleRewardInfo)> AwardRandomReward((IReadOnlyList<IReward>, string) rewards, IEntity entity, IArguments args, bool isPremium, int levelIndex, string analyticsCategory, GameManager manager, Circuit circuit)
        {
            int seed = BattlePassHelper.LastChanceSeedHandler.GetSeed(entity.Context.Player, BattlePassHelper.GetPreviousLoopingSeasonNumber(entity.Context.Player), levelIndex);
            Random random = new Random(seed);
            IReward reward = rewards.Item1[random.Next(rewards.Item1.Count)];
            SingleRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, reward).GetInfo().First();
            if ((int)rewardInfo.RewardType < 2)
            {
                rewardInfo.SetRewardType(isPremium ? RewardType.Premium : RewardType.Common);
            }

            IRewardResult result = await reward.AwardAsync(entity, args);
            string chestLabel = _type == "random" ? Rarity + "_" + rewards.Item2 : string.Format("manual_{0}", levelIndex + 1);
            SendClaimAnalytics(entity, analyticsCategory, chestLabel, true, rewardInfo, circuit);
            return (result.Success, rewardInfo);
        }

        // PORTED_RVA: 0x471eaf4
        private static void SendClaimAnalytics(IEntity entity, string category, string chestLabel, bool isRandom, SingleRewardInfo rewardInfo, Circuit circuit)
        {
            string action = circuit == Circuit.BattlePassPlus ? "chest_claim_premium_plus" : "chest_claim";
            entity.Context.AnalyticsManager.CustomTrack(true, true, category, action, chestLabel, Convert.ToInt32(!isRandom), rewardInfo.Id);
        }

        // PORTED_RVA: 0x471ec6c
        public (IReadOnlyList<IReward>, string) GetRewards(IPlayer player, IArguments arguments, int infinityRewardIndex, GameManager manager)
        {
            (IReadOnlyList<IReward> rewards, string poolId) tuple;
            if (_type == "manual")
            {
                tuple = (_manualRewards, "");
            }
            else if (_type == "random")
            {
                tuple = GetRandomRewardsPool(player, arguments, infinityRewardIndex);
            }
            else
            {
                tuple = (CollectionExtension.EmptyList<IReward>.Instance, "null");
            }

            List<IReward> filtered = tuple.rewards.Where(reward => FactoryManager.Factory.Build<IRewardInfo>(reward.Type, reward).GetInfo().Any()).ToList();
            return (filtered, tuple.poolId);
        }

        // PORTED_RVA: 0x471f038
        private IReadOnlyList<IReward> GetManualRewards()
        {
            return _manualRewards;
        }

        // PORTED_RVA: 0x471eebc
        private (IReadOnlyList<IReward>, string) GetRandomRewardsPool(IPlayer player, IArguments arguments, int infinityRewardIndex)
        {
            SelectableRewardsBoxRandomSelector selector = new SelectableRewardsBoxRandomSelector(player);
            int seed = _randomSeed != null ? (int)_randomSeed.Generate(player, arguments) : 0;
            (List<IReward> rewards, string poolId) = selector.SelectRewardsAtIndex(seed, _randomBoxIndex + infinityRewardIndex, Rarity);
            return (rewards, poolId);
        }

        // PORTED_RVA: 0x471de4c
        private static IReadOnlyList<IReward> BuildManualRewards(IDictionary<string, object> rewardsNode)
        {
            IList<IDictionary<string, object>> nodeList = rewardsNode.GetNodeList("rewards");
            if (nodeList.Count == 0)
            {
                return Array.Empty<IReward>();
            }

            List<IReward> list = new List<IReward>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                list.Add(FactoryManager.Factory.Build<IReward>(node.GetString("type", ""), node));
            }

            return list;
        }
    }
}
