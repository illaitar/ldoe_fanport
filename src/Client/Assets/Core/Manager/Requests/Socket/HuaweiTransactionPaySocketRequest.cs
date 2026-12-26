using System;
using System.Collections.Generic;
using System.Text;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class HuaweiTransactionPaySocketRequest : TransactionSocketRequest
    {
        public HuaweiTransactionPaySocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            string order = param["order"];
            string payload = param["payload"];
            string signature = param["huawei_purchase_signature"];
            Message = new HuaweiTransactionMessage(Encoding.UTF8.GetBytes(payload), Convert.FromBase64String(signature), order);
        }

        public override string GetErrorFail()
        {
            return "{\"error\": \"verification_error\"}";
        }
    }
}
