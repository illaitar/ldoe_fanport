// PORTED_CLASS: Assets.Core.Manager.GooglePlayRewardNotifications
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.RewardResultInfo;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Manager.Payments;
using ShopActionDescription = Assets.Core.Models.Actions.ShopActionDescription;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Transaction;
using Models.Model.Transaction;

namespace Assets.Core.Manager
{
    public sealed class GooglePlayRewardNotifications : IDisposable
    {
        private readonly GameManager _manager;
        private readonly Queue<List<SingleRewardInfo>> _pending = new Queue<List<SingleRewardInfo>>();

        // PORTED_RVA: 0x57ae1ec
        public GooglePlayRewardNotifications(GameManager manager)
        {
            _manager = manager;
            _manager.TransactionManager.Transactions.OnUsedTransaction += OnUsedTransaction;
        }

        // PORTED_RVA: 0x57ae2fc
        [Conditional("LDOE_LOGS")]
        public void LogConfiguration()
        {
            if (_manager.Context == null || _manager.Context.References == null)
            {
                return;
            }

            List<string> rewardShopActionIds = new List<string>();
            foreach (KeyValuePair<string, ShopActionDescription> pair in _manager.References.ShopActionDescriptions)
            {
                if (pair.Value.IsGooglePlayReward)
                {
                    rewardShopActionIds.Add(pair.Key);
                }
            }

            Dictionary<string, string> storeProductShopActions = new Dictionary<string, string>();
            foreach (IStoreProductDescription product in _manager.References.StoreProducts)
            {
                storeProductShopActions[product.Id] = product.DefaultShopActionId;
            }

            PlatformRewardDiagnostics.BuildConfigurationReport(
                rewardShopActionIds,
                storeProductShopActions,
                _manager.References.GoogleTransactionList);
        }

        // PORTED_RVA: 0x57ae96c
        // PORTED_RVA: 0x57af468
        // PORTED_RVA: 0x57af4e4
        private void OnUsedTransaction(TransactionModel transaction, string packId, IArguments arguments)
        {
            if (!_manager.References.ShopActionDescriptions.TryGetValue(transaction.Id, out ShopActionDescription shopAction))
            {
                return;
            }

            if (!shopAction.IsGooglePlayReward)
            {
                return;
            }

            IRewardResult rewardResult = arguments.Get<IRewardResult>("reward_result");
            if (rewardResult == null || rewardResult.Success.IsLeft)
            {
                return;
            }

            PlatformRewardAnalytics.Send(_manager, "claim", transaction.Id, "");

            IRewardResultInfo resultInfo = FactoryManager.Factory.Build<IRewardResultInfo>(
                rewardResult.Type,
                _manager,
                rewardResult);
            IEnumerable<SingleRewardInfo> rewards = resultInfo
                .GetInfo()
                .Where(info => !string.IsNullOrEmpty(info.SpriteId))
                .Select(info => SingleRewardBuilderHelper.ConvertSingleRewardResultInfoToSingleRewardInfo(_manager, info));
            Enqueue(rewards);
        }

        // PORTED_RVA: 0x57aef24
        // PORTED_RVA: 0x57af4fc
        public void Enqueue(IEnumerable<SingleRewardInfo> rewards)
        {
            List<SingleRewardInfo> list = rewards
                .Where(info => !string.IsNullOrEmpty(info.SpriteId))
                .ToList();
            if (list.Count == 0)
            {
                return;
            }

            _pending.Enqueue(list);
        }

        // PORTED_RVA: 0x57af09c
        public void Update()
        {
            if (_pending.Count == 0)
            {
                return;
            }

            if (!_manager.LoadCompleted || _manager.GameSceneManager.IsLoading)
            {
                return;
            }

            DialogModelView dialogsModel = _manager.ModelView.DialogsModel;
            if (dialogsModel.OverlayDialogs == null || dialogsModel.IsAnyDialogOpened)
            {
                return;
            }

            GetRewardsQueueDialogController dialogController = dialogsModel.OverlayDialogs.Get<GetRewardsQueueDialogController>("get_rewards_queue");
            if (!dialogController.CanBeUsed)
            {
                return;
            }

            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "executor", new RewardInfoExecutorController(_pending.Peek()) },
                { "label", "ui_reward_window_google_play_title" }
            };

            if (!dialogsModel.ShowOverlayDialog(new DialogParams("get_rewards_queue", dialogParams)).Item1)
            {
                return;
            }

            _pending.Dequeue();
            PlatformRewardAnalytics.Send(_manager, "window_rewards", "get_rewards_queue", "");
        }

        // PORTED_RVA: 0x57af3ac
        public void Dispose()
        {
            _manager.TransactionManager.Transactions.OnUsedTransaction -= OnUsedTransaction;
            _pending.Clear();
        }
    }
}
