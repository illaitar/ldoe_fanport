// PORTED_CLASS: Assets.Core.Manager.Payments.Products.PurchasedProductsCollection
using System;
using System.Collections.Generic;

namespace Assets.Core.Manager.Payments.Products
{
    public class PurchasedProductsCollection
    {
        private readonly Dictionary<string, IPurchasedProduct> _items = new Dictionary<string, IPurchasedProduct>();

        // PORTED_RVA: 0x58180c8
        public PurchasedProductsCollection()
        {
        }

        // PORTED_RVA: 0x5818150
        public void RegisterPurchasedProduct(IPurchasedProduct purchasedProduct)
        {
            _items.TryAdd(purchasedProduct.OrderId, purchasedProduct);
        }

        // PORTED_RVA: 0x5818224
        public ValueTuple<bool, IPurchasedProduct> Get(string orderId)
        {
            bool found = _items.TryGetValue(orderId, out IPurchasedProduct item);
            return new ValueTuple<bool, IPurchasedProduct>(found, item);
        }

        // PORTED_RVA: 0x580f4d8
        public ValueTuple<bool, IPurchasedProduct> HasUnconsumedOrder(string productId)
        {
            foreach (IPurchasedProduct item in _items.Values)
            {
                if (item.ProductId == productId && !item.IsConsumed())
                {
                    return new ValueTuple<bool, IPurchasedProduct>(true, item);
                }
            }
            return new ValueTuple<bool, IPurchasedProduct>(false, null);
        }
    }
}
