using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class RustoreV2TransactionPaySocketRequest : TransactionSocketRequest
    {
        public RustoreV2TransactionPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            _ = param["item"];
            string order = param["order"];
            _ = param["token"];
            Message = new RustoreV2TransactionMessage(order);
        }
    }
}
