using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class AppBazarTransactionPaySocketRequest : TransactionSocketRequest
    {
        public AppBazarTransactionPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            string order = param["order"];
            string token = param["token"];
            Message = new AppBazarTransactionMessage(token, order);
        }
    }
}
