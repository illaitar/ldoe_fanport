// PORTED_CLASS: LdoeClient.Models.DelayedResponseModel
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Models
{
    public class DelayedResponseModel : IDelayedResponseModel
    {
        private readonly IDictionary<long, DelayResponseInfo> _awaitedResponses = new Dictionary<long, DelayResponseInfo>();
        private readonly LinkedList<DelayResponseInfo> _timers = new LinkedList<DelayResponseInfo>();
        private readonly INow _now;
        private readonly long _timeout;

        // PORTED_RVA: 0x8944fbc
        public DelayedResponseModel(INow now, long timeout)
        {
            _now = now;
            _timeout = timeout;
        }

        // PORTED_RVA: 0x89450c0
        public void Response(long responseId, IDelayedResponseValue response)
        {
            if (!_awaitedResponses.TryGetValue(responseId, out var info))
            {
                return;
            }
            _awaitedResponses.Remove(responseId);
            _timers.Remove(info);
            if (response.Result)
            {
                info.Callbacks.Ack(response.Response);
            }
            else
            {
                info.Callbacks.Fail(response.Response);
            }
        }

        // PORTED_RVA: 0x894542c
        public void MonoUpdate()
        {
            while (_timers.Count > 0)
            {
                var first = _timers.First.Value;
                if ((long)_now.Get < first.RequestSendTs + _timeout)
                {
                    return;
                }
                _timers.Remove(first);
                _awaitedResponses.Remove(first.Id);
                first.Callbacks.Fail(new StringValue("timeout"));
            }
        }

        // PORTED_RVA: 0x89456f0
        public void AwaitResponse(long requestId, ICallbacks callbacks)
        {
            var info = new DelayResponseInfo(requestId, _now.Get, callbacks);
            _awaitedResponses.Add(requestId, info);
            _timers.AddLast(info);
        }
    }
}
