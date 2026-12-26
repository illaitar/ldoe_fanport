// PORTED_CLASS: Assets.Core.Models.Transactions
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Transaction;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models
{
    public class Transactions : ISerializableObject
    {
        private readonly References _references;
        private readonly IGameManagerContext _context;
        public readonly TransactionModels UsedTransaction;
        public readonly TransactionModels UnusedTransaction;
        public readonly TransactionModels ClientUsedTransaction;

        // PORTED_RVA: 0x5b6b508
        // PORTED_RVA: 0x5b6b5b8
        public event Action<TransactionModel, string, IArguments> OnUsedTransaction;

        // PORTED_RVA: 0x5b6b500
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5b6b668
        public double LastTransactionTs { get; private set; }

        // PORTED_RVA: 0x5b6b678
        public Transactions(References references, IGameManagerContext context, ITsNow now)
        {
            IDictionary<string, object> loadedData = context.PlayerLoadedData;
            IDictionary<string, object> migratedData = context.PlayerMigratedData;
            _references = references;
            _context = context;
            ClientUsedTransaction = new TransactionModels(references.Transactions, migratedData.TryGetNode("transactions"), now, TransactionsType.Client);
            UsedTransaction = new TransactionModels(references.Transactions, loadedData.TryGetNode("transactions"), now, TransactionsType.Server);
            UsedTransaction.OnChange += OnUsedTransactionsChanged;
            UnusedTransaction = new TransactionModels(references.Transactions, loadedData.TryGetNode("unused_transactions"), now, TransactionsType.Server);
            UpdateLastTransactionTs();
        }

        // PORTED_RVA: 0x5b6bc30
        public int GetCount()
        {
            int used = UsedTransaction.Where(item => !IsReward(item.Key)).Sum(item => item.Value.Count);
            int unused = UnusedTransaction.Where(item => !IsReward(item.Key)).Sum(item => item.Value.Count);
            return used + unused;
        }

        // PORTED_RVA: 0x5b6bea4
        public int GetTransactionsSum()
        {
            return _context.SyncGameManager.Models.UserEntities.UserEntity.TransactionSum.Value;
        }

        // PORTED_RVA: 0x5b6c128
        public async IAwaiter<(bool, string)> UseTransactions(IEntity player, TransactionModel transactionModel)
        {
            if (!_references.ShopActionDescriptions.TryGetValue(transactionModel.Id, out ShopActionDescription shopAction))
            {
                return (false, "not_found");
            }
            if (shopAction.IsGooglePlayReward && ClientUsedTransaction.ContainsOrderId(transactionModel.OrderId))
            {
                return (true, string.Empty);
            }
            if (!shopAction.Check(player))
            {
                return (false, "check_fail");
            }
            UnusedTransaction.RemoveItem(transactionModel);
            UsedTransaction.AddItem(transactionModel);
            ClientUsedTransaction.AddItem(new TransactionModel(transactionModel.Id, transactionModel.OrderId, transactionModel.Ts, transactionModel.Description, transactionModel.Payload));
            IArguments arguments = TransactionPayloadConverter.GetPayloadArguments(transactionModel.Payload, shopAction.PackId, player);
            bool success;
            IRewardResult rewardResult;
            try
            {
                (success, rewardResult) = await shopAction.MakeAsync(player, arguments);
                arguments.Set("reward_result", rewardResult);
            }
            catch (Exception ex) when (shopAction.IsGooglePlayReward)
            {
                LogException("transaction reward error, " + transactionModel.Id + " " + ex.Message, ex);
                arguments.Release();
                CryptoManager.SetForcedSave();
                return (false, ex.GetType().Name);
            }
            if (shopAction.IsGooglePlayReward && (!success || rewardResult == null || rewardResult.Success.IsLeft))
            {
                arguments.Release();
                CryptoManager.SetForcedSave();
                return (false, "reward_apply_failed");
            }
            string packId = arguments.GetString("pack_id", "");
            CryptoManager.SetForcedSave();
            try
            {
                OnUsedTransaction?.Invoke(transactionModel, packId, arguments);
            }
            catch (Exception ex)
            {
                LogException("transaction reward error, " + transactionModel.Id + " " + ex.Message, ex);
            }
            arguments.Release();
            return (true, string.Empty);
        }

        // PORTED_RVA: 0x5b6c224
        private void LogException(string message, Exception exception)
        {
            CrashlyticsManager.LogFirstException(new FirstCustomException(message, exception.StackTrace));
        }

        // PORTED_RVA: 0x5b6c2d8
        private void OnUsedTransactionsChanged()
        {
            UpdateLastTransactionTs();
        }

        // PORTED_RVA: 0x5b6c2dc
        private bool IsReward(string id)
        {
            return _references.ShopActionDescriptions.TryGetValue(id, out ShopActionDescription description) && description.IsGooglePlayReward;
        }

        // PORTED_RVA: 0x5b6b9cc
        private void UpdateLastTransactionTs()
        {
            LastTransactionTs = UsedTransaction
                .Where(item => !IsReward(item.Key))
                .SelectMany(item => item.Value)
                .Select(item => (double)item.Ts)
                .DefaultIfEmpty()
                .Max();
        }

        // PORTED_RVA: 0x5b6c370
        public bool ContainsTransaction(string productId, string orderId)
        {
            if (UsedTransaction.TryGetValue(productId, out List<TransactionModel> used) && used.Any(transaction => transaction.OrderId == orderId))
            {
                return true;
            }
            if (UnusedTransaction.TryGetValue(productId, out List<TransactionModel> unused) && unused.Any(transaction => transaction.OrderId == orderId))
            {
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x5b6c52c
        public bool AnyUsedTransaction(string productId, long startTs = 0L, long endTs = 0L)
        {
            if (!UsedTransaction.TryGetValue(productId, out List<TransactionModel> used))
            {
                return false;
            }
            if (endTs == 0L)
            {
                return used.Count > 0;
            }
            return used.Any(transaction => transaction.Ts >= startTs && transaction.Ts <= endTs);
        }

        // PORTED_RVA: 0x5b6c684
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("client_used_transactions", ClientUsedTransaction);
            writer.WriteDictionaryEnd();
        }
    }
}
