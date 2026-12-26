// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.FetchProductsBehaviour
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class FetchProductsBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        private readonly IContext _context;
        private const int MaxMissingRetries = 2;
        private int _missingRetryAttempt;
        private List<ProductDefinition> _allProducts;
        private ProductsFetchService _fetchService;

        // PORTED_RVA: 0x581b3a4
        // PORTED_RVA: 0x581b3ac
        public (bool completed, FulfillmentStatesEnum nextStateId) CompleteData { get; private set; } = (false, FulfillmentStatesEnum.WaitForConnect);

        // PORTED_RVA: 0x581b3b4
        public FetchProductsBehaviour(IContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x581b43c
        public void Start(IContext context, INow now)
        {
            Attach();
            _allProducts = FilterProductList(context.GameManager.References.StoreProducts.Keys)
                .Select(item => new ProductDefinition(item, ProductType.Consumable))
                .ToList();
            _missingRetryAttempt = 0;
            _context.Log(string.Format("FetchProducts start: {0} products", _allProducts.Count));
            _fetchService = new ProductsFetchService(_context, _allProducts, GetProductsCountInIteration(), string.Empty);
            _fetchService.Begin();
        }

        // PORTED_RVA: 0x581beac
        public void Update(IContext context, INow now)
        {
            if (_fetchService == null)
            {
                return;
            }
            _fetchService.Update();
            if (!_fetchService.IsCompleted)
            {
                return;
            }
            List<ProductDefinition> missing = FindMissingProducts();
            if (missing.Count > 0)
            {
                if (_missingRetryAttempt < MaxMissingRetries)
                {
                    _missingRetryAttempt++;
                    _context.Model.CrashlyticsLogError(string.Format("FetchProducts: {0} product(s) missing from cache after fetch, retry {1}/{2}", missing.Count, _missingRetryAttempt, MaxMissingRetries), null);
                    _fetchService = new ProductsFetchService(_context, missing, GetProductsCountInIteration(), string.Format("[retry_{0}] ", _missingRetryAttempt));
                    _fetchService.Begin();
                    return;
                }
                _context.Model.CrashlyticsLogError(string.Format("FetchProducts: giving up after {0} retries, still missing {1} product(s)", _missingRetryAttempt, missing.Count), null);
            }
            CompleteData = (true, FulfillmentStatesEnum.FetchPurchase);
        }

        // PORTED_RVA: 0x581c3d4
        public IContext Complete(IContext context, INow now)
        {
            Detach();
            Reset();
            return context;
        }

        // PORTED_RVA: 0x581b7d4
        private void Attach()
        {
            _context.StoreSettings.StoreController.OnProductsFetched += OnProductsFetched;
            _context.StoreSettings.StoreController.OnProductsFetchFailed += OnProductsFetchFailed;
        }

        // PORTED_RVA: 0x581c400
        private void Detach()
        {
            _context.StoreSettings.StoreController.OnProductsFetched -= OnProductsFetched;
            _context.StoreSettings.StoreController.OnProductsFetchFailed -= OnProductsFetchFailed;
        }

        // PORTED_RVA: 0x581c648
        private void OnProductsFetched(List<Product> products)
        {
            _fetchService?.HandleProductsFetched(products);
        }

        // PORTED_RVA: 0x581c8f0
        private void OnProductsFetchFailed(ProductFetchFailed response)
        {
            _fetchService?.HandleProductsFetchFailed(response);
        }

        // PORTED_RVA: 0x581c314
        private List<ProductDefinition> FindMissingProducts()
        {
            return _allProducts.Where(p => _context.StoreSettings.StoreController.GetProductById(p.id) == null).ToList();
        }

        // PORTED_RVA: 0x581b9a4
        private IEnumerable<string> FilterProductList(IEnumerable<string> transactions)
        {
            if (Platform.CurrentMobile == Platform.Mobile.Ios)
            {
                return FilterIosProductsList(transactions);
            }
            switch (Platform.CurrentAndroid)
            {
                case Platform.Android.Google:
                    if (_context.GameManager.PaymentsManagerSupervisor.Context.StoreSettings.ExternalStoreType == Platform.Store.RuStore)
                    {
                        return FilterRustoreProductsList(transactions);
                    }
                    return FilterGoogleProductList(transactions);
                case Platform.Android.Samsung:
                    return FilterSamsungProductsList(transactions);
                case Platform.Android.Huawei:
                    return FilterHuaweiProductsList(transactions);
                case Platform.Android.RuStore:
                    return FilterRustoreProductsList(transactions);
                case Platform.Android.Catappult:
                    return FilterCatappultProductsList(transactions);
                case Platform.Android.Xiaomi:
                    return FilterXiaomiProductsList(transactions);
                default:
                    return transactions;
            }
        }

        // PORTED_RVA: 0x581d244
        private IEnumerable<string> FilterGoogleProductList(IEnumerable<string> transactions)
        {
            _context.Log("FilterGoogleProductList");
            HashSet<string> allowed = _context.GameManager.References.GoogleTransactionList;
            return transactions.Where(transactionKey => allowed.Contains(transactionKey));
        }

        // PORTED_RVA: 0x581d058
        private IEnumerable<string> FilterIosProductsList(IEnumerable<string> transactions)
        {
            _context.Log("FilterIosProductsList");
            HashSet<string> allowed = _context.GameManager.References.IosTransactionList;
            return transactions.Where(transactionKey => allowed.Contains(transactionKey));
        }

        // PORTED_RVA: 0x581d61c
        private IEnumerable<string> FilterHuaweiProductsList(IEnumerable<string> transactions)
        {
            _context.Log("FilterHuaweiProductsList");
            HashSet<string> allowed = _context.GameManager.References.HuaweiTransactionList;
            return transactions.Where(transactionKey => allowed.Contains(transactionKey));
        }

        // PORTED_RVA: 0x581d808
        private IEnumerable<string> FilterSamsungProductsList(IEnumerable<string> transactions)
        {
            _context.Log("FilterSamsungProductsList");
            HashSet<string> allowed = _context.GameManager.References.SamsungTransactionList;
            return transactions.Where(transactionKey => allowed.Contains(transactionKey));
        }

        // PORTED_RVA: 0x581d430
        private IEnumerable<string> FilterRustoreProductsList(IEnumerable<string> transactions)
        {
            _context.Log("FilterRustoreProductsList");
            HashSet<string> allowed = _context.GameManager.References.RustoreTransactionList;
            return transactions.Where(transactionKey => allowed.Contains(transactionKey));
        }

        // PORTED_RVA: 0x581d9f4
        private IEnumerable<string> FilterCatappultProductsList(IEnumerable<string> transactions)
        {
            _context.Log("FilterCatappultProductsList");
            HashSet<string> allowed = _context.GameManager.References.CatappultTransactionList;
            return transactions.Where(transactionKey => allowed.Contains(transactionKey));
        }

        // PORTED_RVA: 0x581dbe0
        private IEnumerable<string> FilterXiaomiProductsList(IEnumerable<string> transactions)
        {
            _context.Log("FilterXiaomiProductsList");
            HashSet<string> allowed = _context.GameManager.References.XiaomiTransactionList;
            return transactions.Where(transactionKey => allowed.Contains(transactionKey));
        }

        // PORTED_RVA: 0x581c5d0
        private void Reset()
        {
            _fetchService = null;
            CompleteData = (false, FulfillmentStatesEnum.FetchProducts);
        }

        // PORTED_RVA: 0x581de04
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }

        // PORTED_RVA: 0x581bc0c
        private int GetProductsCountInIteration()
        {
            return 400;
        }
    }
}
