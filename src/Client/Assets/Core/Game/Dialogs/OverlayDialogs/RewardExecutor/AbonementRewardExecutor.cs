// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor.AbonementRewardExecutor
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopAbonement;
using Common.ReactCore;
using Core.Game.Shop.Controllers.Abonement;
using Framework.Legacy.Core.AsyncBuilder;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor
{
    public class AbonementRewardExecutor : BaseCoreController, IGetRewardExecutor, IController, IDisposable
    {
        private readonly GameManager _manager;
        private readonly IShopAbonementDescription _abonementDescription;
        private readonly Queue<AbonementLevelReward> _levelRewards;
        private readonly int _maxRewardIndex;
        private readonly List<SingleRewardInfo> _awarded;
        private readonly IServerCommandModel _commandModel;
        private readonly IArguments _rewardArguments;
        private BattlePassRewardContext _rewardContext;
        private readonly bool _continueOnFailedRewards;
        private readonly Circuit _circuit;
        private IClientCommand _command;

        // PORTED_RVA: 0x4f45004
        public bool HasUnclaimedRewards => _levelRewards.Count > 0;

        // PORTED_RVA: 0x4f45054
        public AbonementRewardExecutor(GameManager manager, IShopAbonementDescription abonementDescription, Queue<AbonementLevelReward> levelRewards, int maxRewardIndex, Circuit circuit)
        {
            _manager = manager;
            _abonementDescription = abonementDescription;
            _levelRewards = levelRewards;
            _maxRewardIndex = maxRewardIndex;
            _circuit = circuit;
            _commandModel = _manager.Player.ServerCommandModel;
            _awarded = new List<SingleRewardInfo>();
            _rewardArguments = manager.GetNewArgs();
            _rewardArguments.Set("ignore_network_errors", true);
            int remainingBoxesCount = _abonementDescription.GetRemainingRewardBoxesCount(_manager.Player, _circuit, _rewardArguments);
            bool rewardSeasonActive = abonementDescription.ActiveRequirement.Check(_manager.Player, _rewardArguments);
            int infinityRewardIndex = (int)_abonementDescription.GetClaimedInfinityRewardsAmount(_circuit).Generate(manager.Player, null);
            _rewardContext = new BattlePassRewardContext(0, remainingBoxesCount, false, 0, rewardSeasonActive, _manager, infinityRewardIndex, circuit);
        }

        // PORTED_RVA: 0x4f45560
        protected AbonementRewardExecutor(GameManager manager, IShopAbonementDescription abonementDescription, Queue<AbonementLevelReward> levelRewards, int maxRewardIndex, bool continueOnFailedRewards, Circuit circuit)
            : this(manager, abonementDescription, levelRewards, maxRewardIndex, circuit)
        {
            _continueOnFailedRewards = continueOnFailedRewards;
        }

        // PORTED_RVA: 0x4f45588
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x4f4558c
        public async IAwaiter<(IEither<IValue, IValue>, IEnumerable<SingleRewardInfo>)> Award()
        {
            if (!_inited)
            {
                List<SingleRewardInfo> awardedCopy = new List<SingleRewardInfo>(_awarded);
                _awarded.Clear();
                return (ValueExtensions.Consts.EmptyLeft, awardedCopy);
            }

            while (_levelRewards.Count > 0 && _awarded.Count < _maxRewardIndex)
            {
                AbonementLevelReward reward = _levelRewards.Dequeue();
                IEither<IValue, IValue> result = await AwardSingleReward(reward);
                if (!result.IsRight)
                {
                    List<SingleRewardInfo> awardedCopy = new List<SingleRewardInfo>(_awarded);
                    _awarded.Clear();
                    return (result, awardedCopy);
                }
            }

            List<SingleRewardInfo> resultCopy = new List<SingleRewardInfo>(_awarded);
            _awarded.Clear();
            return (ValueExtensions.Consts.EmptyRight, resultCopy);
        }

        // PORTED_RVA: 0x4f45654
        private async IAwaiter<IEither<IValue, IValue>> AwardSingleReward(AbonementLevelReward reward)
        {
            _rewardContext = new BattlePassRewardContext(
                _rewardContext.CurrentRewardsBoxIndex,
                _rewardContext.RemainingRewardsBoxes,
                reward.IsPremium,
                reward.LevelIndex,
                _rewardContext.RewardSeasonActive,
                _manager,
                (int)_abonementDescription.GetClaimedInfinityRewardsAmount(_circuit).Generate(_manager.Player, _rewardArguments),
                _circuit);
            _rewardArguments.Set("battle_pass_reward_context", _rewardContext);

            bool isServerReward = reward.ShopAbonementServerResourceLevelDescription.IsRight;
            (IEither<IValue, IValue> clientResult, IReadOnlyList<SingleRewardInfo> clientRewards) = await AwardClientReward(reward);
            _awarded.AddRange(clientRewards);
            if (clientResult.IsLeft)
            {
                return clientResult;
            }

            (_, bool isInfinity) = _abonementDescription.CanAwardAtLevel(reward, _manager.Player, _circuit, _rewardArguments);
            _abonementDescription.IncrementClaimedLevels(reward.IsPremium, isInfinity, _manager.Player, _circuit, _rewardArguments);

            if (!isServerReward)
            {
                if (clientRewards.Count > 0)
                {
                    SendClaimAnalytics(reward);
                }

                return clientResult;
            }

            int claimedCount = BattlePassHelper.PlayerStorage.GetClaimedRewardsCountAtLevel(_rewardContext.RewardSeasonActive, reward.IsPremium, reward.LevelIndex, _manager.Player, _circuit);
            BattlePassHelper.PlayerStorage.SetClaimedRewardsCountAtLevel(_rewardContext.RewardSeasonActive, reward.IsPremium, reward.LevelIndex, claimedCount + 1, _manager.Player, _circuit);
            (IEither<IValue, IValue> serverResult, SingleRewardInfo serverRewardInfo) = await AwardServerReward(reward);
            if (serverRewardInfo != null)
            {
                _awarded.Add(serverRewardInfo);
            }

            SendClaimAnalytics(reward);
            return serverResult;
        }

        // PORTED_RVA: 0x4f4573c
        private async IAwaiter<(IEither<IValue, IValue>, IReadOnlyList<SingleRewardInfo>)> AwardClientReward(AbonementLevelReward reward)
        {
            (IReadOnlyList<SingleRewardInfo> rewards, IEither<IValue, IValue> result) = await AwardClientAbonementLevel(reward, _manager.Player, _rewardArguments);
            return (result, rewards);
        }

        // PORTED_RVA: 0x4f45824
        private async IAwaiter<(IReadOnlyList<SingleRewardInfo>, IEither<IValue, IValue>)> AwardClientAbonementLevel(AbonementLevelReward levelReward, IEntity entity, IArguments arguments)
        {
            bool isPremium = levelReward.IsPremium;
            int levelIndex = levelReward.LevelIndex;
            (bool canAward, bool isInfinity) = _abonementDescription.CanAwardAtLevel(levelReward, entity, _circuit, arguments);
            if (!canAward)
            {
                return (CollectionExtension.EmptyList<SingleRewardInfo>.Instance, ValueExtensions.Consts.EmptyLeft);
            }

            if (isInfinity)
            {
                arguments.Set("is_infinity", true);
                IRewardResult rewardResult = await _abonementDescription.GetInfinityLevelReward(_circuit).AwardAsync(entity, arguments);
                if (rewardResult.Success.IsRight && rewardResult is SelectableRewardsBoxRewardResult)
                {
                    _rewardContext = new BattlePassRewardContext(
                        _rewardContext.CurrentRewardsBoxIndex + 1,
                        _rewardContext.RemainingRewardsBoxes,
                        _rewardContext.IsPremium,
                        _rewardContext.CurrentLevelIndex,
                        _rewardContext.RewardSeasonActive,
                        _rewardContext.Manager,
                        _rewardContext.InfinityRewardIndex,
                        _rewardContext.Circuit);
                    arguments.Set("battle_pass_reward_context", _rewardContext);
                }

                if (!rewardResult.Success.IsRight)
                {
                    return (CollectionExtension.EmptyList<SingleRewardInfo>.Instance, _continueOnFailedRewards ? ValueExtensions.Consts.EmptyRight : rewardResult.Success);
                }

                return (_abonementDescription.GetAwardedClientRewardData(_manager, levelReward, 0, rewardResult, _circuit), ValueExtensions.Consts.EmptyRight);
            }

            List<IReward> rewardsList = _abonementDescription.GetLevelDescriptions(_circuit)[isPremium ? "premium" : "free"][levelIndex.ToString()].LevelRewards;
            int claimedCount = BattlePassHelper.PlayerStorage.GetClaimedRewardsCountAtLevel(_rewardContext.RewardSeasonActive, isPremium, levelIndex, _manager.Player, _circuit);
            List<SingleRewardInfo> awardedInfos = new List<SingleRewardInfo>();
            IEither<IValue, IValue> lastResult = ValueExtensions.Consts.EmptyRight;

            for (int i = claimedCount; i < rewardsList.Count; i++)
            {
                IRewardResult rewardResult = await rewardsList[i].AwardAsync(entity, arguments);
                lastResult = rewardResult.Success;
                if (lastResult.IsLeft)
                {
                    if (!_continueOnFailedRewards)
                    {
                        break;
                    }

                    BattlePassHelper.PlayerStorage.SetClaimedRewardsCountAtLevel(_rewardContext.RewardSeasonActive, isPremium, levelIndex, i + 1, _manager.Player, _circuit);
                }
                else
                {
                    BattlePassHelper.PlayerStorage.SetClaimedRewardsCountAtLevel(_rewardContext.RewardSeasonActive, isPremium, levelIndex, i + 1, _manager.Player, _circuit);
                    if (rewardResult is SelectableRewardsBoxRewardResult)
                    {
                        _rewardContext = new BattlePassRewardContext(
                            _rewardContext.CurrentRewardsBoxIndex + 1,
                            _rewardContext.RemainingRewardsBoxes,
                            _rewardContext.IsPremium,
                            _rewardContext.CurrentLevelIndex,
                            _rewardContext.RewardSeasonActive,
                            _rewardContext.Manager,
                            _rewardContext.InfinityRewardIndex,
                            _rewardContext.Circuit);
                        arguments.Set("battle_pass_reward_context", _rewardContext);
                    }

                    awardedInfos.AddRange(_abonementDescription.GetAwardedClientRewardData(_manager, levelReward, i, rewardResult, _circuit));
                }
            }

            return (awardedInfos, lastResult);
        }

        // PORTED_RVA: 0x4f45944
        private async IAwaiter<(IEither<IValue, IValue>, SingleRewardInfo)> AwardServerReward(AbonementLevelReward reward)
        {
            IEither<global::Models.Unit.Unit, SingleRewardInfo> serverRewardData = _abonementDescription.GetAwardedServerRewardData(_manager, reward, _circuit);
            if (serverRewardData.IsLeft)
            {
                return (ValueExtensions.Consts.EmptyRight, null);
            }

            ShopAbonementServerResourceLevelDescription serverDescription = reward.ShopAbonementServerResourceLevelDescription.AsRight;
            int amount = serverDescription.Amount;
            string pairId = serverDescription.ServerResourcePairId;

            if (reward.IsPremium)
            {
                _command = new GetResourceFromPremiumAbonementCommandNew(_manager.Player, _abonementDescription.Id, reward.LevelIndex, amount, pairId);
            }
            else
            {
                _command = new GetResourceFromFreeAbonementCommandNew(_manager.Player, _abonementDescription.Id, reward.LevelIndex, amount, pairId);
            }

            IEither<IValue, IValue> result = await SendServerCommand(_command, _commandModel);
            return (result, serverRewardData.AsRight);
        }

        // PORTED_RVA: 0x4f45a2c
        private void SendClaimAnalytics(AbonementLevelReward reward)
        {
            string category = _abonementDescription.LevelClaimAnalyticsCategoryLabel.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            string group = _circuit == Circuit.BattlePassPlus ? "battle_pass_premium_plus" : "battle_pass";
            _manager.AnalyticsManager.CustomTrack(true, true, category, group, "claim", Convert.ToInt32(reward.IsPremium), (reward.LevelIndex + 1).ToString());
        }

        // PORTED_RVA: 0x4f45c94
        protected override void OnDeactivate()
        {
            _awarded.Clear();
        }

        // PORTED_RVA: 0x4f45d04
        protected virtual async IAwaiter<IEither<IValue, IValue>> SendServerCommand(IClientCommand command, IServerCommandModel commandModel)
        {
            (IEither<IValue, IValue> result, _) = await commandModel.AddAction(command);
            return result;
        }

        // PORTED_RVA: 0x4f45dec
        public void Dispose()
        {
            if (_inited)
            {
                Deactivate();
            }
        }
    }
}
