// PORTED_CLASS: Assets.Core.Manager.IAPManagers.OPS.OpsProductsManager
using Assets.Core.Extensions;

namespace Assets.Core.Manager.IAPManagers.OPS
{
    public class OpsProductsManager
    {
        private readonly global::Assets.Core.Manager.IAPManagers.OPS.OpsUrls _urls;
        private readonly global::Assets.Core.Manager.GameManager _gameManager;

        // PORTED_RVA: 0x5861814
        public OpsProductsManager(global::Assets.Core.Manager.GameManager gameManager, global::Assets.Core.Manager.IAPManagers.OPS.OpsUrls urls)
        {
            _gameManager = gameManager;
            _urls = urls;
        }

        // PORTED_RVA: 0x5861858
        // PORTED_RVA: 0x5861948
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.Collections.Generic.List<global::UnityEngine.Purchasing.Extension.ProductDescription>> RequestProductsData(global::System.Collections.Generic.IReadOnlyCollection<global::UnityEngine.Purchasing.ProductDefinition> productsDefinitions)
        {
            global::System.Collections.Generic.List<global::UnityEngine.Purchasing.Extension.ProductDescription> result = new global::System.Collections.Generic.List<global::UnityEngine.Purchasing.Extension.ProductDescription>(productsDefinitions.Count);
            global::System.Text.StringBuilder queryBuilder = new global::System.Text.StringBuilder();
            bool hasPrevious = false;
            foreach (global::UnityEngine.Purchasing.ProductDefinition productDefinition in productsDefinitions)
            {
                if (hasPrevious)
                {
                    queryBuilder.Append("&");
                }

                queryBuilder.Append("skus=" + productDefinition.id);
                hasPrevious = true;
            }

            string url = _urls.YookassaItems + "?" + queryBuilder;
            global::Assets.Core.Manager.Requests.Request request = await _gameManager.RequestManager.SendRawRESTRequestAsync(global::Assets.Core.Manager.Requests.RESTRequestType.GET, 5f, url, string.Empty, global::System.Array.Empty<byte>(), null, null, null, true).ContinueInMainThread();
            if (!string.IsNullOrEmpty(request.GetError()))
            {
                return new global::System.Collections.Generic.List<global::UnityEngine.Purchasing.Extension.ProductDescription>();
            }

            global::System.Collections.Generic.List<object> items = (global::System.Collections.Generic.List<object>)global::fastJSON.JSON.Parse(request.GetResponse(), false);
            foreach (object item in items)
            {
                global::System.Collections.Generic.IDictionary<string, object> dict = (global::System.Collections.Generic.IDictionary<string, object>)item;
                string id = (string)dict["id"];
                string currencyCode = (string)dict["currency_code"];
                string name = (string)dict["name"];
                string description = (string)dict["description"];
                long price = (long)dict["price"];
                global::UnityEngine.Purchasing.ProductMetadata metadata = new global::UnityEngine.Purchasing.ProductMetadata(price.ToString(), name, description, currencyCode, global::System.Convert.ToDecimal(price));
                result.Add(new global::UnityEngine.Purchasing.Extension.ProductDescription(id, metadata));
            }

            return result;
        }

        // PORTED_RVA: 0x5861940
        private void Log(string text)
        {
        }

        // PORTED_RVA: 0x5861944
        private void LogError(string text)
        {
        }
    }
}
