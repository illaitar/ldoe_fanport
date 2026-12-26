// PORTED_CLASS: Assets.Core.Models.Transaction.TransactionModelsSortCache
using System.Collections.Generic;
using Assets.Core.Manager;

namespace Assets.Core.Models.Transaction
{
    public class TransactionModelsSortCache
    {
        private class SortedDataItemComparer : IComparer<TransactionDataRaw>
        {
            // PORTED_RVA: 0x5f6d75c
            public SortedDataItemComparer()
            {
            }

            // PORTED_RVA: 0x5f6d790
            public int Compare(TransactionDataRaw x, TransactionDataRaw y)
            {
                return x.Ts > y.Ts ? 1 : -1;
            }
        }

        private List<TransactionDataRaw> _sortedCache = new List<TransactionDataRaw>(100);
        private readonly SortedDataItemComparer _sortingComparer = new SortedDataItemComparer();
        private readonly Dictionary<string, List<TransactionDataRaw>> _dataToSerialize = new Dictionary<string, List<TransactionDataRaw>>();
        private bool _changed;

        // PORTED_RVA: 0x5f6c414
        public TransactionModelsSortCache(TransactionModels transactionModels)
        {
            UpdateWholeCache(transactionModels);
        }

        // PORTED_RVA: 0x5f6d764
        private void UpdateWholeCache(TransactionModels transactionModels)
        {
            TransactionsHelper.CollectAndSortClientTransactions(transactionModels, ref _sortedCache);
            _changed = true;
        }

        // PORTED_RVA: 0x5f6c7a8
        public void UpdateCacheOnAddItem(TransactionModel transactionModel)
        {
            TransactionDataRaw item = new TransactionDataRaw(transactionModel.Id, transactionModel.OrderId, transactionModel.Ts, transactionModel.Payload);
            int index = _sortedCache.BinarySearch(item, _sortingComparer);
            _sortedCache.Insert(index < 0 ? ~index : index, item);
            _changed = true;
        }

        // PORTED_RVA: 0x5f6c940
        public void UpdateCacheOnRemoveItem(TransactionModel transactionModel)
        {
            string orderId = transactionModel.OrderId;
            for (int i = 0; i < _sortedCache.Count; i++)
            {
                if (_sortedCache[i].OrderId == orderId)
                {
                    _sortedCache.RemoveAt(i);
                    break;
                }
            }
            _changed = true;
        }

        // PORTED_RVA: 0x5f6d4c4
        public Dictionary<string, List<TransactionDataRaw>> GetDataToSerialize(int maxCount, double earlyTs)
        {
            if (_changed)
            {
                _dataToSerialize.Clear();
                if (_sortedCache.Count > 0)
                {
                    int remaining = maxCount;
                    for (int i = _sortedCache.Count - 1; i >= 0; i--)
                    {
                        TransactionDataRaw item = _sortedCache[i];
                        if (item.Ts < earlyTs)
                        {
                            break;
                        }
                        string shopActionId = item.ShopActionId;
                        if (!_dataToSerialize.ContainsKey(shopActionId))
                        {
                            _dataToSerialize[shopActionId] = new List<TransactionDataRaw>(10);
                        }
                        _dataToSerialize[shopActionId].Add(item);
                        remaining--;
                        if (remaining == 0)
                        {
                            break;
                        }
                    }
                }
                _changed = false;
            }
            return _dataToSerialize;
        }
    }
}
