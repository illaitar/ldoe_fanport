// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.ProductsFetchService
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class ProductsFetchService
    {
        private readonly IContext _context;
        private readonly List<ProductDefinition> _productsToFetch;
        private readonly int _chunkSize;
        private readonly string _logPrefix;
        private readonly List<ProductDefinition> _productsToRequest;
        private int _currentIteration;
        private int _iterationsCount;
        private bool _requestInProcess;

        // PORTED_RVA: 0x581e640
        // PORTED_RVA: 0x581e648
        public bool IsCompleted { get; private set; }

        // PORTED_RVA: 0x581bc14
        public ProductsFetchService(IContext context, List<ProductDefinition> productsToFetch, int chunkSize, string logPrefix)
        {
            _context = context;
            _productsToFetch = productsToFetch;
            _chunkSize = chunkSize;
            _logPrefix = logPrefix;
            _productsToRequest = new List<ProductDefinition>(chunkSize);
            _currentIteration = 0;
            _iterationsCount = (int)Math.Ceiling((double)_productsToFetch.Count / _chunkSize);
        }

        // PORTED_RVA: 0x581bd6c
        public void Begin()
        {
            _context.Log(string.Format("ProductsFetchService: {0} products in {1} iterations", _productsToFetch.Count, _iterationsCount));
            FetchChunk(_currentIteration);
        }

        // PORTED_RVA: 0x581c2dc
        public void Update()
        {
            if (_requestInProcess || IsCompleted)
            {
                return;
            }
            if (IsFinished())
            {
                IsCompleted = true;
                return;
            }
            _currentIteration++;
            FetchChunk(_currentIteration);
        }

        // PORTED_RVA: 0x581c658
        public void HandleProductsFetched(List<Product> products)
        {
            _context.Log(string.Format("ProductsFetchService: OnProductsFetched, count: {0}", products.Count));
            if (products.Count < _productsToRequest.Count)
            {
                _context.Model.CrashlyticsLogError(string.Format("{0}ProductsFetchService: partial fetch, expected {1}, got {2}", _logPrefix, _productsToRequest.Count, products.Count), null);
            }
            _requestInProcess = false;
        }

        // PORTED_RVA: 0x581c900
        public void HandleProductsFetchFailed(ProductFetchFailed response)
        {
            _context.Log(string.Format("ProductsFetchService: OnProductsFetchFailed; count: {0} FailureReason: '{1}'", response.FailedFetchProducts.Count, response.FailureReason));
            string firstThree = string.Join(",", response.FailedFetchProducts.Take(3).Select(p => p.id));
            if (LdoeIapMessage.TryDecode(response.FailureReason, out string reason, out string details))
            {
                _context.Model.CrashlyticsLogError(string.Format("{0}OnProductsFetchFailed by custom store, reason: {1}, details: {2}, first 3 of {3}: {4}", _logPrefix, reason, details, response.FailedFetchProducts.Count, firstThree), new StackTrace().ToString());
            }
            else
            {
                _context.Model.CrashlyticsLogError(string.Format("{0}OnProductsFetchFailed by unity, reason: {1}, first 3 of {2}: {3}", _logPrefix, response.FailureReason, response.FailedFetchProducts.Count, firstThree), new StackTrace().ToString());
            }
            _requestInProcess = false;
        }

        // PORTED_RVA: 0x581e8bc
        private bool IsFinished()
        {
            return _currentIteration + 1 >= _iterationsCount;
        }

        // PORTED_RVA: 0x581e650
        private void FetchChunk(int currentIteration)
        {
            _context.Log(string.Format("ProductsFetchService: fetching chunk {0}", currentIteration));
            _productsToRequest.Clear();
            _productsToRequest.AddRange(_productsToFetch.Skip(_chunkSize * currentIteration).Take(_chunkSize));
            _requestInProcess = true;
            _context.StoreSettings.StoreController.FetchProducts(_productsToRequest, new MaximumNumberOfAttemptsRetryPolicy(3));
        }

        // PORTED_RVA: 0x581e8d0
        private void PrintProducts(List<Product> products)
        {
            StringBuilder sb = new StringBuilder();
            foreach (Product product in products)
            {
                sb.Append(product.definition.id + ";");
            }
            _context.LogBigString(string.Format("SuccessProducts: {0}", sb), string.Empty);
        }

        // PORTED_RVA: 0x581eb5c
        private void PrintProducts(List<ProductDefinition> products)
        {
            StringBuilder sb = new StringBuilder();
            foreach (ProductDefinition product in products)
            {
                sb.Append(product.id + ";");
            }
            _context.LogBigString(string.Format("Products: {0}", sb), string.Empty);
        }

        // PORTED_RVA: 0x581edd8
        private void PrintFailedProducts(List<ProductDefinition> products)
        {
            StringBuilder sb = new StringBuilder();
            foreach (ProductDefinition product in products)
            {
                sb.Append(product.id + ";");
            }
            _context.LogBigString(string.Format("FailedProducts: {0}", sb), string.Empty);
        }
    }
}
