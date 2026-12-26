using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class AddPurchaseIntentSocketRequest : SocketRequest
    {
        public AddPurchaseIntentSocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            string offerId = param["offer_id"];
            string storeProviderId = param["store_provider_id"];
            Message = new AddPurchaseIntentMessage(offerId, storeProviderId, param);
        }
    }
}
