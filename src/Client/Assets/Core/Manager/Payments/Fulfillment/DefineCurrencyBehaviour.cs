// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.DefineCurrencyBehaviour
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class DefineCurrencyBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        private readonly IContext _context;

        // PORTED_RVA: 0x581a68c
        // PORTED_RVA: 0x581a694
        public (bool completed, FulfillmentStatesEnum nextStateId) CompleteData { get; private set; } = (false, FulfillmentStatesEnum.DefineCurrency);

        // PORTED_RVA: 0x581a69c
        public DefineCurrencyBehaviour(IContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x581a724
        public void Start(IContext context, INow now)
        {
            context.Log("DefineCurrency: fetching '" + context.TransactionForCheckRegion + "' to detect store currency");
            List<ProductDefinition> products = new List<ProductDefinition>
            {
                new ProductDefinition(context.TransactionForCheckRegion, ProductType.Consumable)
            };
            Attach(context);
            context.StoreSettings.StoreController.FetchProducts(products, new MaximumNumberOfAttemptsRetryPolicy(10));
        }

        // PORTED_RVA: 0x581aa74
        private void Attach(IContext context)
        {
            context.StoreSettings.StoreController.OnProductsFetched += OnProductsFetched;
            context.StoreSettings.StoreController.OnProductsFetchFailed += OnProductsFetchFailed;
        }

        // PORTED_RVA: 0x581ac3c
        private void Detach(IContext context)
        {
            context.StoreSettings.StoreController.OnProductsFetched -= OnProductsFetched;
            context.StoreSettings.StoreController.OnProductsFetchFailed -= OnProductsFetchFailed;
        }

        // PORTED_RVA: 0x581ae04
        private void OnProductsFetched(List<Product> products)
        {
            foreach (Product product in products)
            {
                _context.Model.SetStoreCurrency(product.metadata.isoCurrencyCode);
            }
            CompleteData = (true, _context.Model.IsRubStoreCurrency() ? FulfillmentStatesEnum.CreateRubStore : FulfillmentStatesEnum.FetchProducts);
        }

        // PORTED_RVA: 0x581b184
        private void OnProductsFetchFailed(ProductFetchFailed response)
        {
            _context.Model.SetStoreCurrency("USD");
            CompleteData = (true, FulfillmentStatesEnum.FetchProducts);
        }

        // PORTED_RVA: 0x581b2fc
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x581b300
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            Detach(context);
            return context;
        }

        // PORTED_RVA: 0x581b330
        private void Reset()
        {
            CompleteData = (false, FulfillmentStatesEnum.DefineCurrency);
        }

        // PORTED_RVA: 0x581b398
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}
