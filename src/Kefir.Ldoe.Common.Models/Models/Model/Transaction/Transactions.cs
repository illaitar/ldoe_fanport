// PORTED_CLASS: Models.Model.Transaction.Transactions
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.Transaction
{
    public class Transactions : DescribedModel<TransactionsStorage, IShopActionDescription>, ITransactions, IDescribedModel<IShopActionDescription>, IModel, IProperty, IIdentified, IDescribed<IShopActionDescription>, IEnumerable<Transaction>, IEnumerable
    {
        public event UpdatedHandler Updated
        {
            // PORTED_RVA: 0x8b36280
            add => _data.Updated += value;
            // PORTED_RVA: 0x8b36298
            remove => _data.Updated -= value;
        }

        // PORTED_RVA: 0x8b3649c
        public int Count => _data.Count();

        // PORTED_RVA: 0x8b362b0
        public Transactions(string id, IEntity entity, IShopActionDescription description)
            : base(entity, description, new TransactionsStorage(id, entity))
        {
        }

        // PORTED_RVA: 0x8b36434
        public bool TryGetValue(string orderId, out Transaction transaction)
        {
            return _data.TryGetProperty(orderId, out transaction);
        }

        // PORTED_RVA: 0x8b364b4
        public IEnumerator<Transaction> GetEnumerator()
        {
            return _data.GetEnumerator();
        }

        // PORTED_RVA: 0x8b36588
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
