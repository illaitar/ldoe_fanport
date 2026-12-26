using System;
using System.Collections.Generic;
using System.Text;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public sealed class TransactionGoogleV2PaySocketRequest : TransactionSocketRequest
    {
        public TransactionGoogleV2PaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            string innerPayload = param["inner_payload"];
            string signature = param["signature"];
            string order = param["order"];
            Message = new GoogleV2TransactionMessage(Encoding.UTF8.GetBytes(innerPayload), Convert.FromBase64String(signature), order);
        }

        public override string GetErrorFail()
        {
            return "{\"error\": \"verification_error\"}";
        }
    }
}
