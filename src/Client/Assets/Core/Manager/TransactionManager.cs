using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager.Payments;
using Assets.Core.Manager.Requests;
using Assets.Core.Models;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Transaction;
using Extensions;
using fastJSON;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Ecs.Collection;
using Utils;
using IStoreProductDescription = global::Models.Model.Transaction.IStoreProductDescription;
using ITransactions = global::Models.Model.Transaction.ITransactions;
using ServerTransaction = global::Models.Model.Transaction.Transaction;
using Unit = global::Models.Unit.Unit;

namespace Assets.Core.Manager
{
    public class TransactionManager : ManagerBase, ISaveManager, ISerializableObject
    {
        private bool _inited;
        private readonly Queue<TransactionModel> _unusedRequest = new Queue<TransactionModel>();
        private bool _applyTransactionsRequested;
        private int _applyTransactionsRequestedTimer;
        private int _applyTransactionsRequestedTimerMax = 15;
        private bool _transactionUpdatedProtected;
        private IAwaiter<Unit> _applyTransactionsAwaiter = CompletedAwaiter.Default<Unit>();

        public event Action OnUseComplete;
        public event Action OnInitComplete;
        public event Action TransactionsInitialized;

        public bool IsSerializable => true;
        public Transactions Transactions { get; private set; }
        public GooglePlayRewardNotifications GooglePlayRewards { get; private set; }

        public TransactionManager()
        {
        }

        protected override IAwaiter<Unit> OnInit(GameManager manager, IDictionary<string, object> data)
        {
            _inited = false;
            _applyTransactionsRequested = false;
            _transactionUpdatedProtected = false;
            return CompletedAwaiter.Default<Unit>();
        }

        public void LoadTransaction(IGameManagerContext context)
        {
            GooglePlayRewards?.Dispose();
            Transactions = new Transactions(Manager.References, context, Manager.TsNow);
            GooglePlayRewards = new GooglePlayRewardNotifications(Manager);
            Manager.Player.SetTransactions(Transactions.GetCount(), Transactions.LastTransactionTs);

            foreach (ITransactions transactions in Manager.SyncGameManager.Models.UserEntities.UserEntity.Transactions)
            {
                transactions.Updated += OnTransactionsUpdated;
            }

            TransactionsInitialized?.Invoke();
        }

        private void OnTransactionsUpdated()
        {
            if (_transactionUpdatedProtected)
            {
                return;
            }

            _transactionUpdatedProtected = true;
            _applyTransactionsRequested = true;
            _applyTransactionsRequestedTimer = _applyTransactionsRequestedTimerMax;
        }

        protected override void OnUpdate()
        {
            GooglePlayRewards?.Update();
            _transactionUpdatedProtected = false;

            if (_inited && _applyTransactionsRequested && _applyTransactionsRequestedTimer-- <= 0 && _applyTransactionsAwaiter.IsCompleted)
            {
                _applyTransactionsAwaiter = ApplyTransactions();
                _applyTransactionsRequested = false;
            }
        }

        public void FirstApplyTransactions()
        {
            if (Transactions.UnusedTransaction.ContainsOrders())
            {
                BulkUseAllTransactions(null, null);
            }
            else
            {
                _applyTransactionsAwaiter = ApplyTransactions();
            }
        }

        private async IAwaiter<Unit> ApplyTransactions()
        {
            long earlyTs = TransactionsHelper.FindEarlyAndLateTs(
                Transactions.ClientUsedTransaction,
                (long)(Manager.TsNow.Now - TransactionsHelper.MonthSeconds)).Item1;
            IEnumerable<string> clientUsed = TransactionsHelper.CollectClientUsedTransactions(Transactions.ClientUsedTransaction);
            Dictionary<string, TransactionDataRaw> serverUsed = TransactionsHelper.CollectServerUsedTransactionsSinceDate(
                Manager.SyncGameManager.Models.UserEntities.UserEntity.Transactions,
                (double)earlyTs);
            string[] orderIds = serverUsed.Keys.Except(clientUsed).ToArray();

            for (int i = 0; i < orderIds.Length; i++)
            {
                string orderId = orderIds[i];
                TransactionDataRaw raw = serverUsed[orderId];
                TransactionModel transactionModel = new TransactionModel(
                    raw.ShopActionId,
                    raw.OrderId,
                    raw.Ts,
                    Manager.References.Transactions[raw.ShopActionId],
                    raw.Payload);
                (bool success, string error) = await Transactions.UseTransactions(Manager.Player, transactionModel);

                string rewardId = PlatformRewardAnalytics.GetRewardId(Manager, raw.ShopActionId);
                if (rewardId != null)
                {
                    if (!success)
                    {
                        PlatformRewardAnalytics.Send(Manager, "send_error", rewardId, error);
                    }
                }
                else if (success)
                {
                    IStoreProductDescription storeProduct = Manager.References.StoreProducts.FirstOrDefault(
                        sp => sp.DefaultShopActionId == raw.ShopActionId);
                    int price = storeProduct != null ? storeProduct.Price : 0;
                    double itemPrice = Manager.PaymentsManagerSupervisor.Context.Model.GetItemPrice(raw.ShopActionId);
                    string currencyCode = Manager.PaymentsManagerSupervisor.Context.Model.GetItemPriceCurrencyCode(raw.ShopActionId);
                    Dictionary<string, object> fields = new Dictionary<string, object>
                    {
                        { "value_2", itemPrice },
                        { "value_3", currencyCode }
                    };
                    Manager.AnalyticsManager.CustomTrack(
                        true,
                        false,
                        "market_2",
                        "on_use_transaction",
                        orderId,
                        price,
                        raw.ShopActionId,
                        fields);
                }
                else
                {
                    Dictionary<string, object> fields = new Dictionary<string, object>
                    {
                        { "shop_action", raw.ShopActionId }
                    };
                    Manager.AnalyticsManager.CustomTrack(
                        true,
                        false,
                        "market_2",
                        "on_use_transaction_fail",
                        orderId,
                        1,
                        error,
                        fields);
                }
            }

            return Unit.unit;
        }

        private void CallUseComplete()
        {
            Manager.Player.SetTransactions(Transactions.GetCount(), Transactions.LastTransactionTs);
            OnUseComplete?.Invoke();
            CallInitComplete();
        }

        private void CallInitComplete()
        {
            if (!_inited)
            {
                _inited = true;
                OnInitComplete?.Invoke();
            }
        }

        public void AddTransaction(string id, string orderId, long ts, IDictionary<string, string> payload)
        {
            Transactions.UnusedTransaction.AddItem(
                new TransactionModel(id, orderId, ts, Manager.References.Transactions[id], payload));
        }

        public void UseTransactionsForTestPayments()
        {
            foreach (KeyValuePair<string, List<TransactionModel>> pair in Transactions.UnusedTransaction)
            {
                for (int i = 0; i < pair.Value.Count; i++)
                {
                    TransactionModel model = pair.Value[i];
                    if (!IsTransactionRequested(model))
                    {
                        _unusedRequest.Enqueue(model);
                    }
                }
            }

            while (_unusedRequest.Count > 0)
            {
                TransactionModel model = _unusedRequest.Dequeue();
                Transactions.UseTransactions(Manager.Player, model);
            }

            CallUseComplete();
        }

        private bool IsTransactionRequested(TransactionModel transactionModel)
        {
            return _unusedRequest.Any(request => request.Id == transactionModel.Id && request.OrderId == transactionModel.OrderId);
        }

        public string GetStoreCurrencyCode()
        {
            if (Options.TestISOCurrencyCode.Item1)
            {
                return Options.TestISOCurrencyCode.Item2;
            }

            if (Manager?.PaymentsManagerSupervisor?.Context?.Model == null
                || !Manager.PaymentsManagerSupervisor.Context.Model.IsInitialized)
            {
                return string.Empty;
            }

            return Manager.PaymentsManagerSupervisor.Context.Model.GetStoreCurrencyCode();
        }

        public float SummaryTransactionsCost()
        {
            return Transactions.GetTransactionsSum();
        }

        public ValueTuple<int, long> MaxTransactionCost(double periodSeconds)
        {
            int maxCost = 0;
            long maxCostTs = 0L;
            if (Transactions != null)
            {
                double sinceTs = Manager.TsNow.Now - periodSeconds;
                FindMaxTransactionCost(Transactions.UsedTransaction, sinceTs, ref maxCost, ref maxCostTs);
                FindMaxTransactionCost(Transactions.UnusedTransaction, sinceTs, ref maxCost, ref maxCostTs);
            }

            return new ValueTuple<int, long>(maxCost, maxCostTs);
        }

        public ValueTuple<int, long> MaxAppliedTransactionCost(double periodSeconds)
        {
            int maxCost = 0;
            long maxCostTs = 0L;
            if (Transactions != null)
            {
                double sinceTs = Manager.TsNow.Now - periodSeconds;
                FindMaxTransactionCost(Transactions.ClientUsedTransaction, sinceTs, ref maxCost, ref maxCostTs);
            }

            return new ValueTuple<int, long>(maxCost, maxCostTs);
        }

        public int GetTransactionCost(string shopActionId, string orderId)
        {
            var userEntity = Manager.SyncGameManager.Models.UserEntities.UserEntity;
            if (!TryGetServerTransaction(userEntity.Transactions, shopActionId, orderId, out ServerTransaction transaction)
                && !TryGetServerTransaction(userEntity.UnusedTransactions, shopActionId, orderId, out transaction))
            {
                return 0;
            }

            return GetStoreProductPrice(transaction.StoreProduct);
        }

        private bool TryGetServerTransaction(IModels<ITransactions> shopActionsTransactions, string shopActionId, string orderId, out ServerTransaction transaction)
        {
            transaction = null;
            if (!shopActionsTransactions.TryGetValue(shopActionId, out ITransactions transactions))
            {
                return false;
            }

            return transactions.TryGetValue(orderId, out transaction);
        }

        private void FindMaxTransactionCost(TransactionModels transactionModels, double sinceTs, ref int maxCost, ref long maxCostTs)
        {
            foreach (List<TransactionModel> list in transactionModels.Values)
            {
                foreach (TransactionModel model in list)
                {
                    if ((double)model.Ts < sinceTs)
                    {
                        continue;
                    }

                    int cost = GetTransactionCost(model.Id, model.OrderId);
                    if (cost > maxCost || (cost == maxCost && model.Ts > maxCostTs))
                    {
                        maxCost = cost;
                        maxCostTs = model.Ts;
                    }
                }
            }
        }

        private int GetStoreProductPrice(string storeProductId)
        {
            var storeProducts = Manager.References.StoreProducts;
            if (string.IsNullOrEmpty(storeProductId))
            {
                return 0;
            }

            if (!storeProducts.TryGetValue(storeProductId, out IStoreProductDescription product))
            {
                return 0;
            }

            return product.Price;
        }

        public void BulkUseAllTransactions(Action successCb, Action<string, bool> failCb)
        {
            Manager.RequestManager.SendSocketRequest(
                "transactions_use_all",
                null,
                (request, response) => OnBulkUseAllSuccess(request, response, successCb),
                (request, error) => OnBulkUseAllFail(request, error, failCb));
        }

        private void OnBulkUseAllSuccess(Request request, string response, Action successCb)
        {
            if (!string.IsNullOrEmpty(response))
            {
                IDictionary<string, object> parsed = (IDictionary<string, object>)JSON.Parse(response);
                string result = parsed.GetString("result", string.Empty);
                if (result == "predicted" || result == "changed" || result == "ok")
                {
                    successCb?.Invoke();
                }
            }

            CallUseComplete();
        }

        private void OnBulkUseAllFail(Request request, string error, Action<string, bool> failCb)
        {
            if (!string.IsNullOrEmpty(error))
            {
                bool onlyPlatformRewards = SendUnusedRewardErrors(error);
                failCb?.Invoke(error, onlyPlatformRewards);
            }
        }

        public bool SendUnusedRewardErrors(string error)
        {
            bool hasPlatformReward = false;
            bool hasNonPlatformReward = false;

            foreach (ITransactions transactions in Manager.SyncGameManager.Models.UserEntities.UserEntity.UnusedTransactions)
            {
                if (transactions.Count <= 0)
                {
                    continue;
                }

                string rewardId = PlatformRewardAnalytics.GetRewardId(Manager, transactions.Id);
                if (rewardId != null)
                {
                    foreach (ServerTransaction _ in transactions)
                    {
                        PlatformRewardAnalytics.Send(Manager, "send_error", rewardId, error);
                    }

                    hasPlatformReward = true;
                }
                else
                {
                    hasNonPlatformReward = true;
                }
            }

            return hasPlatformReward && !hasNonPlatformReward;
        }

        private void Log(string message)
        {
            CrashlyticsPaymentsLogsWriter.Log("[Payments] [TransactionManager] " + message);
        }

        private void LogError(string message)
        {
            CrashlyticsPaymentsLogsWriter.LogException("[Payments] [TransactionManager] " + message);
        }

        public override void Dispose()
        {
            GooglePlayRewards?.Dispose();
            GooglePlayRewards = null;
            _inited = false;

            foreach (ITransactions transactions in Manager.SyncGameManager.Models.UserEntities.UserEntity.Transactions)
            {
                transactions.Updated -= OnTransactionsUpdated;
            }
        }

        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(Transactions.ClientUsedTransaction);
        }
    }
}
