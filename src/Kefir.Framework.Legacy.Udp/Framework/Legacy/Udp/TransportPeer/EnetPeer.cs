// PORTED_CLASS: Framework.Legacy.Udp.TransportPeer.EnetPeer
using System.Net;
using ENet;
using Framework.Legacy.Udp.Wrapper;

namespace Framework.Legacy.Udp.TransportPeer
{
    public class EnetPeer : TransportPeer
    {
        private readonly HostWrapper _hostWrapper;
        private readonly IPAddress _address;
        private readonly int _port;
        private PeerWrapper _peer;
        private int _roundTripTime;

        // PORTED_RVA: 0x8909b34
        public EnetPeer(HostWrapper hostWrapper, IPAddress address, int port, int startRtt)
        {
            _hostWrapper = hostWrapper;
            _address = address;
            _port = port;
            _roundTripTime = startRtt;
        }

        // PORTED_RVA: 0x8909b9c
        public override void Connect()
        {
            _hostWrapper.Connect(_address, _port, _roundTripTime, Attach, CallDisconnected);
        }

        // PORTED_RVA: 0x8909c94
        public override void DisconnectNow()
        {
            _peer.DisconnectNow();
        }

        // PORTED_RVA: 0x8909ca8
        public override void Disconnect()
        {
            _peer.Disconnect();
        }

        // PORTED_RVA: 0x8909cbc
        public override void Send(byte[] bytes)
        {
            _peer.Send(0, bytes, PacketFlags.Reliable);
        }

        // PORTED_RVA: 0x8909cdc
        public override void UnreliableSend(byte[] bytes)
        {
            _peer.Send(1, bytes, PacketFlags.Unsequenced);
        }

        // PORTED_RVA: 0x8909cfc
        private void Attach(PeerWrapper peer)
        {
            _peer = peer;
            _peer.Connected += OnPeerConnected;
            _peer.Disconnected += OnPeerDisconnected;
            _peer.Received += OnPeerReceived;
            _peer.QualityUpdated += OnPeerQualityUpdated;
            _peer.StatisticUpdated += OnPeerStatisticUpdated;
        }

        // PORTED_RVA: 0x8909eec
        private void OnPeerConnected(PeerWrapper peer)
        {
            CallConnected();
        }

        // PORTED_RVA: 0x8909f2c
        private void OnPeerDisconnected(PeerWrapper peer)
        {
            Detach();
            CallDisconnected();
        }

        // PORTED_RVA: 0x890a174
        private void OnPeerReceived(PeerWrapper peer, byte channel, byte[] bytes)
        {
            if (channel == 0)
            {
                CallReceived(bytes);
            }
            else if (channel == 1)
            {
                CallUnreliableReceived(bytes);
            }
        }

        // PORTED_RVA: 0x890a204
        private void OnPeerQualityUpdated(PeerWrapper peer, int roundTripTime, float packetLoss, int mtu)
        {
            _roundTripTime = roundTripTime;
            CallQualityUpdated(roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x890a258
        private void OnPeerStatisticUpdated(PeerWrapper peer, PeerNetworkStatistic networkStatistic)
        {
            CallStatisticUpdated(networkStatistic);
        }

        // PORTED_RVA: 0x8909f60
        private void Detach()
        {
            _peer.Connected -= OnPeerConnected;
            _peer.Disconnected -= OnPeerDisconnected;
            _peer.Received -= OnPeerReceived;
            _peer.QualityUpdated -= OnPeerQualityUpdated;
            _peer.StatisticUpdated -= OnPeerStatisticUpdated;
            _peer = null;
        }
    }
}
