using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Assets.Core.Exceptions;
using Assets.Core.Models.Transaction;
using Models.Model.Transaction;

namespace Assets.Core.Manager
{
    public static class TransactionsHelper
    {
        public const long MonthSeconds = 2592000L;

        public static ValueTuple<long, long> FindEarlyAndLateTs(TransactionModels transactions, long defaultEarlyTs)
        {
            int count = 0;
            long minTs = long.MaxValue;
            long maxTs = long.MinValue;
            foreach (List<TransactionModel> list in transactions.Values)
            {
                foreach (TransactionModel model in list)
                {
                    count++;
                    long ts = model.Ts;
                    if (ts < minTs)
                    {
                        minTs = ts;
                    }
                    else if (ts > maxTs)
                    {
                        maxTs = ts;
                    }
                }
            }

            if (count == 0)
            {
                return new ValueTuple<long, long>(defaultEarlyTs, defaultEarlyTs);
            }

            return new ValueTuple<long, long>(minTs, maxTs);
        }

        public static IEnumerable<string> CollectClientUsedTransactions(TransactionModels data)
        {
            foreach (List<TransactionModel> list in data.Values)
            {
                foreach (TransactionModel model in list)
                {
                    yield return model.OrderId;
                }
            }
        }

        public static void CollectAndSortClientTransactions(TransactionModels data, ref List<TransactionDataRaw> destination)
        {
            destination.Clear();
            foreach (KeyValuePair<string, List<TransactionModel>> pair in data)
            {
                foreach (TransactionModel model in pair.Value)
                {
                    destination.Add(new TransactionDataRaw(pair.Key, model.OrderId, model.Ts, model.Payload));
                }
            }

            destination.Sort(Comparison);
        }

        private static int Comparison(TransactionDataRaw a, TransactionDataRaw b)
        {
            if (a.Ts == b.Ts)
            {
                return 0;
            }

            return a.Ts > b.Ts ? 1 : -1;
        }

        public static Dictionary<string, TransactionDataRaw> CollectServerUsedTransactionsSinceDate(IEnumerable<ITransactions> serverTransactions, double startTs)
        {
            Dictionary<string, TransactionDataRaw> result = new Dictionary<string, TransactionDataRaw>();
            foreach (ITransactions group in serverTransactions)
            {
                string shopActionId = group.Id;
                if (group.Count <= 0)
                {
                    continue;
                }

                foreach (Transaction transaction in group)
                {
                    if ((double)transaction.Timestamp < startTs)
                    {
                        continue;
                    }

                    TransactionDataRaw raw = new TransactionDataRaw(shopActionId, transaction.Id, transaction.Timestamp, transaction.GetBuiltPayload());
                    if (!result.TryAdd(transaction.Id, raw))
                    {
                        result[transaction.Id] = raw;
                        string message = string.Format(
                            "Transaction is already in collection, provider='{0}' transactionId='{1}' shopActionId='{2}' usedIntentId='{3}'",
                            transaction.StoreProvider,
                            transaction.Id,
                            shopActionId,
                            transaction.UsedIntentId);
                        CrashlyticsManager.LogException(new FirstCustomException("[Payments]", message, new StackTrace().ToString()));
                    }
                }
            }

            return result;
        }

        public static IEnumerable<TransactionDataRaw> GetOrderedListByTs(Dictionary<string, TransactionDataRaw> orders, int quantity)
        {
            return orders.Values.OrderByDescending(x => x.Ts).Take(quantity);
        }

        public static Dictionary<string, List<TransactionDataRaw>> AggregateByProductId(IEnumerable<TransactionDataRaw> sortedOrders)
        {
            Dictionary<string, List<TransactionDataRaw>> result = new Dictionary<string, List<TransactionDataRaw>>();
            foreach (TransactionDataRaw order in sortedOrders)
            {
                string shopActionId = order.ShopActionId;
                if (!result.ContainsKey(shopActionId))
                {
                    result[shopActionId] = new List<TransactionDataRaw>();
                }

                result[shopActionId].Add(order);
            }

            return result;
        }
    }
}
