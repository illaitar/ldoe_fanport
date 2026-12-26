using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class XiaomiTransactionPaySocketRequest : TransactionSocketRequest
    {
        public XiaomiTransactionPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            string order = param["order"];
            string purchaseToken = param["purchase_token"];
            string item = param["item"];
            _ = "{ OrderId: " + order + ". PurchaseToken: " + purchaseToken + ". ProductId: " + item + ". }";
            Message = new XiaomiTransactionMessage(item, purchaseToken, order);
        }
    }
}
