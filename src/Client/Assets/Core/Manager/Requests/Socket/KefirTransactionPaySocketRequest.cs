using System;
using System.Collections.Generic;
using System.Text;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class KefirTransactionPaySocketRequest : TransactionSocketRequest
    {
        public KefirTransactionPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            string payload = param["payload"];
            string signature = param["signature"];
            string order = param["order"];
            Message = new KefirTransactionMessage(Encoding.UTF8.GetBytes(payload), Convert.FromBase64String(signature), order);
        }
    }
}
