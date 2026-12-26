using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class TransactionUseAllSocketRequest : SocketRequest
    {
        public TransactionUseAllSocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            Message = new UseAllTransactionsMessage();
        }

        protected override void SendCompleted(IValue value)
        {
            base.SendCompleted(value);
            AnalyticsManager.TrackClientError("TransactionUseSocketRequest complete", "value = " + value.ToString());
        }

        protected override void SendDataError(IValue value)
        {
            base.SendDataError(value);
            AnalyticsManager.TrackClientError("TransactionUseSocketRequest error", "value = " + value.ToString());
        }
    }
}
