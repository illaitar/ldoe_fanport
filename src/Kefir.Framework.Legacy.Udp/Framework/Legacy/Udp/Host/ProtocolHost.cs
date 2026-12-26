// PORTED_CLASS: Framework.Legacy.Udp.Host.ProtocolHost
using System.Net;
using System.Net.Sockets;
using Framework.Legacy.Core.Format;
using Framework.Legacy.Udp.ProtocolPeer;
using Framework.Legacy.Udp.TransportPeer;

namespace Framework.Legacy.Udp.Host
{
    public class ProtocolHost : Host<IProtocolPeer>
    {
        private readonly IHost<ITransportPeer> _host;
        private readonly IFormat _format;

        // PORTED_RVA: 0x891269c
        public ProtocolHost(IHost<ITransportPeer> host, IFormat format)
        {
            _host = host;
            _format = format;
        }

        // PORTED_RVA: 0x8912714
        public override IProtocolPeer Create(IPAddress address, int port, int startRtt)
        {
            return new ProtocolPeer.ProtocolPeer(_host.Create(address, port, startRtt), _format);
        }

        // PORTED_RVA: 0x8912820
        public override bool Start(AddressFamily addressFamily)
        {
            if (!_host.Start(addressFamily))
            {
                return false;
            }

            _host.Stopped += OnHostStopped;
            _host.ErrorReceived += OnHostErrorReceived;
            return true;
        }

        // PORTED_RVA: 0x8912a38
        public override void Stop()
        {
            _host.Stop();
        }

        // PORTED_RVA: 0x8912adc
        public override void Update()
        {
            _host.Update();
        }

        // PORTED_RVA: 0x8912b80
        private void OnHostStopped(IHost<ITransportPeer> host)
        {
            _host.Stopped -= OnHostStopped;
            _host.ErrorReceived -= OnHostErrorReceived;
            CallStopped();
        }

        // PORTED_RVA: 0x8912d48
        private void OnHostErrorReceived(IHost<ITransportPeer> host)
        {
            CallErrorReceived();
        }
    }
}
