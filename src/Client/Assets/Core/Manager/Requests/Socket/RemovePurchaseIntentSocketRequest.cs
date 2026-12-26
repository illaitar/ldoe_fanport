using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class RemovePurchaseIntentSocketRequest : SocketRequest
    {
        public RemovePurchaseIntentSocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            string storeProviderId = param["store_provider_id"];
            string storeProductId = param["store_product_id"];
            string intentId = param["intent_id"];
            Message = new RemovePurchaseIntentMessage(storeProviderId, storeProductId, intentId);
        }
    }
}
