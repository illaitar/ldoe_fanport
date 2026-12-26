// PORTED_CLASS: Assets.Core.Models.Transaction.TransactionModel
using System.Collections.Generic;
using Models.Model.Transaction;

namespace Assets.Core.Models.Transaction
{
    public class TransactionModel
    {
        // PORTED_RVA: 0x5f6b9e0
        public IShopActionDescription Description { get; }

        // PORTED_RVA: 0x5f6b9e8
        public string Id { get; }

        // PORTED_RVA: 0x5f6b9f0
        public string OrderId { get; }

        // PORTED_RVA: 0x5f6b9f8
        public long Ts { get; }

        // PORTED_RVA: 0x5f6ba00
        public IDictionary<string, string> Payload { get; }

        // PORTED_RVA: 0x5f6ba08
        public TransactionModel(string id, string orderId, long ts, IShopActionDescription description, IDictionary<string, string> payload)
        {
            Description = description;
            Id = id;
            OrderId = orderId;
            Payload = payload;
            Ts = ts;
        }
    }
}
