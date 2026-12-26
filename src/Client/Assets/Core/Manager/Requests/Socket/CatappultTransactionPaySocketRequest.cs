using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public sealed class CatappultTransactionPaySocketRequest : TransactionSocketRequest
    {
        public CatappultTransactionPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            string order = param["order"];
            string payload = param["payload"];
            string signature = param["catappult_purchase_signature"];
            Message = new CatappultTransactionMessage(payload, signature, order);
        }
    }
}
