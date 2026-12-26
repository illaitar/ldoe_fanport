using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class RustoreTransactionPaySocketRequest : TransactionSocketRequest
    {
        public RustoreTransactionPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            _ = param["item"];
            string order = param["order"];
            string token = param["token"];
            Message = new RustoreTransactionMessage(token, order);
        }

        public override string GetErrorFail()
        {
            return "{\"error\": \"verification_error\"}";
        }
    }
}
