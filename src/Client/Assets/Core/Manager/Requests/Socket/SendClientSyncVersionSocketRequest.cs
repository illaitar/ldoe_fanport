using System;
using System.Collections.Generic;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class SendClientSyncVersionSocketRequest : SocketRequest
    {
        public SendClientSyncVersionSocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            if (!param.TryGetValue("version", out string version))
            {
                version = string.Empty;
            }
            Message = new ClientSyncVersionMessage(version);
        }
    }
}
