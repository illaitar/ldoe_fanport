// PORTED_CLASS: LdoeClient.Models.DelayResponseInfo
using Framework.Legacy.Core.Callbacks;

namespace LdoeClient.Models
{
    public struct DelayResponseInfo
    {
        private readonly long _id;
        private readonly double _requestSendTs;
        private readonly ICallbacks _callbacks;

        // PORTED_RVA: 0x89458c0
        public long Id => _id;

        // PORTED_RVA: 0x89458c8
        public double RequestSendTs => _requestSendTs;

        // PORTED_RVA: 0x89458d0
        public ICallbacks Callbacks => _callbacks;

        // PORTED_RVA: 0x89458ac
        public DelayResponseInfo(long id, double requestSendTs, ICallbacks callbacks)
        {
            _id = id;
            _requestSendTs = requestSendTs;
            _callbacks = callbacks;
        }
    }
}
