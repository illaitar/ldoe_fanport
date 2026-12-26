using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class TransactionTestPaySocketRequest : TransactionSocketRequest
    {
        public TransactionTestPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            string order = param["order"];
            string item = param["item"];
            Message = new TestTransactionMessage(order, item, true);
        }
    }
}
