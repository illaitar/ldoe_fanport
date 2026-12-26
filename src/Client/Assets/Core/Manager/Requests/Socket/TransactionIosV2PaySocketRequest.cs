using System;
using System.Collections.Generic;
using System.Text;
using Extensions;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class TransactionIosV2PaySocketRequest : TransactionSocketRequest
    {
        public TransactionIosV2PaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            byte[] jws = Encoding.UTF8.GetBytes(param["jws"]);
            byte[] vendorId = new Guid(param["id_vendor"]).GetBytesUUID();
            string order = param["order"];
            Message = new AppleV2TransactionMessage(order, jws, vendorId);
        }
    }
}
