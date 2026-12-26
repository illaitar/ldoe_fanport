using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class SamsungTransactionPaySocketRequest : TransactionSocketRequest
    {
        public SamsungTransactionPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            _ = param["payload"];
            string order = param["order"];
            string purchaseId = param["samsung_purchase_id"];
            Message = new SamsungTransactionMessage(purchaseId, order);
        }

        public override string GetErrorFail()
        {
            return "{\"error\": \"verification_error\"}";
        }
    }
}
