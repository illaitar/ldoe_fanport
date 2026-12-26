// PORTED_CLASS: Assets.Core.Models.Users.Migrations.FillClientUsedTransactions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Transaction;

namespace Assets.Core.Models.Users.Migrations
{
    public class FillClientUsedTransactions : Migration
    {
        // PORTED_RVA: 0x5fe5c14
        public FillClientUsedTransactions(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5fe5c1c
        public override void Migrate(IDictionary<string, object> node)
        {
            double sinceDate = Context.TsNow.Now - TransactionsHelper.MonthSeconds;
            var serverUsed = TransactionsHelper.CollectServerUsedTransactionsSinceDate(Context.UserEntity.Transactions, sinceDate);
            var ordered = TransactionsHelper.GetOrderedListByTs(serverUsed, 1000);
            var aggregated = TransactionsHelper.AggregateByProductId(ordered);
            WriteIntoNode(node, aggregated);
        }

        // PORTED_RVA: 0x5fe5d88
        private void WriteIntoNode(IDictionary<string, object> node, Dictionary<string, List<TransactionDataRaw>> data)
        {
            var transactions = global::Extensions.RawNodeExtension.GetOrCreateNode(node, "transactions");
            foreach (var kvp in data)
            {
                var productDict = new Dictionary<string, object>();
                foreach (var tx in kvp.Value)
                {
                    productDict[tx.OrderId] = tx.Ts;
                }
                transactions[kvp.Key] = productDict;
            }
            node["transactions"] = transactions;
        }
    }
}
