// PORTED_CLASS: Assets.Core.Models.Transaction.TransactionModels
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Extensions;
using Framework.Legacy.Core.Collection;
using Models.Model.Transaction;

namespace Assets.Core.Models.Transaction
{
    public class TransactionModels : DebugDictionary<string, List<TransactionModel>>, ISerializableObject
    {
        public Action OnChange;
        private readonly TransactionModelsSortCache _cache;
        private readonly ITsNow _tsNow;

        // PORTED_RVA: 0x5f6ba8c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f6ba94
        public double LastTransactionTs { get; }

        // PORTED_RVA: 0x5f6ba9c
        public TransactionModels(Framework.Legacy.Core.Collection.IReadOnlyCollection<IShopActionDescription> descriptions, IDictionary<string, object> initNode, ITsNow tsNow, TransactionsType type)
        {
            _tsNow = tsNow;
            foreach (IShopActionDescription description in descriptions)
            {
                Add(description.Id, new List<TransactionModel>());
            }
            foreach (KeyValuePair<string, List<TransactionModel>> pair in this)
            {
                IDictionary<string, object> productNode = initNode.TryGetNode(pair.Key);
                foreach (KeyValuePair<string, object> orderPair in productNode)
                {
                    IDictionary<string, object> orderNode = productNode.TryGetNode(orderPair.Key);
                    long ts = orderNode.GetLong("timestamp");
                    IDictionary<string, string> metadata = orderNode.TryGetNode("metadata").ToStringDictionary();
                    IShopActionDescription description = descriptions.Get<IShopActionDescription>(pair.Key);
                    pair.Value.Add(new TransactionModel(pair.Key, orderPair.Key, ts, description, metadata));
                    if (LastTransactionTs < ts)
                    {
                        LastTransactionTs = ts;
                    }
                }
            }
            _cache = new TransactionModelsSortCache(this);
        }

        // PORTED_RVA: 0x5f6c558
        public bool ContainsOrders()
        {
            foreach (KeyValuePair<string, List<TransactionModel>> pair in this)
            {
                if (pair.Value.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5f6c6a8
        public void AddItem(TransactionModel transactionModel)
        {
            this[transactionModel.Id].Add(transactionModel);
            _cache.UpdateCacheOnAddItem(transactionModel);
            OnChange?.Invoke();
        }

        // PORTED_RVA: 0x5f6c890
        public void RemoveItem(TransactionModel transactionModel)
        {
            this[transactionModel.Id].Remove(transactionModel);
            _cache.UpdateCacheOnRemoveItem(transactionModel);
            OnChange?.Invoke();
        }

        // PORTED_RVA: 0x5f6ca1c
        public int GetCount()
        {
            int count = 0;
            foreach (List<TransactionModel> list in Values)
            {
                count += list.Count;
            }
            return count;
        }

        // PORTED_RVA: 0x5f6cb80
        public bool ContainsOrderId(string orderId)
        {
            foreach (List<TransactionModel> list in Values)
            {
                foreach (TransactionModel item in list)
                {
                    if (item.OrderId == orderId)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5f6ce44
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            Dictionary<string, List<TransactionDataRaw>> data = _cache.GetDataToSerialize(1000, _tsNow.Now - TransactionsHelper.MonthSeconds);
            bool notFirstProduct = false;
            foreach (KeyValuePair<string, List<TransactionDataRaw>> pair in data)
            {
                if (pair.Value.Count > 0)
                {
                    if (notFirstProduct)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKey(pair.Key);
                    writer.WriteDictionaryStart();
                    bool notFirstOrder = false;
                    foreach (TransactionDataRaw raw in pair.Value)
                    {
                        if (notFirstOrder)
                        {
                            writer.NextValue();
                        }
                        writer.WriteKeyValue(raw.OrderId, raw);
                        notFirstOrder = true;
                    }
                    writer.WriteDictionaryEnd();
                    notFirstProduct = true;
                }
            }
            writer.WriteDictionaryEnd();
        }
    }
}
