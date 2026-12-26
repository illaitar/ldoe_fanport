using System;
using System.Collections.Generic;
using Extensions;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class TransactionIosPaySocketRequest : TransactionSocketRequest
    {
        public TransactionIosPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            byte[] payload = Convert.FromBase64String(param["payload"]);
            byte[] vendorId = new Guid(param["id_vendor"]).GetBytesUUID();
            string order = param["order"];
            Message = new AppleTransactionMessage(order, payload, vendorId);
        }
    }
}
