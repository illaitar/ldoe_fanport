// PORTED_CLASS: Framework.Legacy.Udp.Callbacks.UdpNetworkCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Udp.Callbacks
{
    public class UdpNetworkCallbacks : Core.Callbacks.Callbacks
    {
        private readonly Action<long, IValue> _callback;
        private readonly long _id;

        // PORTED_RVA: 0x8911628
        public UdpNetworkCallbacks(long id, Action<long, IValue> callback)
        {
            _callback = callback;
            _id = id;
        }

        // PORTED_RVA: 0x8912d90
        public override void Ack(IValue value)
        {
            _callback(_id, value);
        }

        // PORTED_RVA: 0x8912dbc
        public override void Fail(IValue value)
        {
            Ack(value);
        }
    }
}
