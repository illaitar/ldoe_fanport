// PORTED_CLASS: Framework.Legacy.Udp.Host.EnetHost
using System.Net;
using System.Net.Sockets;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Udp.TransportPeer;
using Framework.Legacy.Udp.Wrapper;

namespace Framework.Legacy.Udp.Host
{
    public class EnetHost : Host<ITransportPeer>
    {
        private readonly HostWrapper _hostWrapper;

        // PORTED_RVA: 0x8911814
        public EnetHost(int maxConnections, int updateTime, int timeoutMinimum, int timeoutMaximum, int throttleInterval, bool isChecksumEnabled, bool isStatisticEnabled, int statisticUpdateTime, INow now)
        {
            _hostWrapper = new HostWrapper(maxConnections, updateTime, timeoutMinimum, timeoutMaximum, throttleInterval, isChecksumEnabled, isStatisticEnabled, statisticUpdateTime, now);
        }

        // PORTED_RVA: 0x8911908
        public override ITransportPeer Create(IPAddress address, int port, int startRtt)
        {
            return new EnetPeer(_hostWrapper, address, port, startRtt);
        }

        // PORTED_RVA: 0x891198c
        public override bool Start(AddressFamily addressFamily)
        {
            _hostWrapper.Stopped += OnHostWrapperStopped;
            _hostWrapper.ErrorReceived += OnHostWrapperErrorReceived;
            return _hostWrapper.Start(addressFamily);
        }

        // PORTED_RVA: 0x8911a84
        private void OnHostWrapperStopped(HostWrapper wrapper)
        {
            _hostWrapper.Stopped -= OnHostWrapperStopped;
            _hostWrapper.ErrorReceived -= OnHostWrapperErrorReceived;
            CallStopped();
        }

        // PORTED_RVA: 0x8911b80
        private void OnHostWrapperErrorReceived(HostWrapper wrapper)
        {
            CallErrorReceived();
        }

        // PORTED_RVA: 0x8911bc8
        public override void Stop()
        {
            _hostWrapper.Stop();
        }

        // PORTED_RVA: 0x8911bdc
        public override void Update()
        {
            _hostWrapper.Update();
        }
    }
}
