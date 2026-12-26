// PORTED_CLASS: Assets.Core.Manager.Payments.StoreSettings
using System;
using Assets.Core.Any;
using Assets.Core.Manager.Payments.Products;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments
{
    public class StoreSettings
    {
        // PORTED_RVA: 0x5808af4
        public string Id { get; }

        // PORTED_RVA: 0x5808afc
        public StoreController StoreController { get; }

        // PORTED_RVA: 0x5808b04
        public Func<Order, IPurchasedProduct> PurchasedProductFactory { get; }

        // PORTED_RVA: 0x5808b0c
        public Platform.Store ExternalStoreType { get; }

        // PORTED_RVA: 0x5808b14
        public StoreSettings(string id, StoreController storeController, Func<Order, IPurchasedProduct> purchasedProductFactory, Platform.Store externalStoreType)
        {
            Id = id;
            StoreController = storeController;
            PurchasedProductFactory = purchasedProductFactory;
            ExternalStoreType = externalStoreType;
        }

        // PORTED_RVA: 0x5808b80
        public bool IsExternalStore()
        {
            return ExternalStoreType != Platform.Store.None;
        }
    }
}
