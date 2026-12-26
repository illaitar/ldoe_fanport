// PORTED_CLASS: ENet.Host
#nullable enable
using System;
using System.Net.Sockets;
using ENetCS.NativeStructs;

namespace ENet
{
    public unsafe class Host : IDisposable
    {
        private ENetHost* _host;

        // PORTED_RVA: 0x88b03a0
        public Host()
        {
        }

        // PORTED_RVA: 0x88af970
        public void Dispose()
        {
            Dispose(true);
        }

        // PORTED_RVA: 0x88af980
        ~Host()
        {
            Dispose(false);
        }

        // PORTED_RVA: 0x88afa10
        private void CheckChannelLimit(int channelLimit)
        {
            if (channelLimit < 0 || channelLimit > 255)
            {
                throw new ArgumentOutOfRangeException("channelLimit");
            }
        }

        // PORTED_RVA: 0x88afa68
        private void CheckCreated()
        {
            if (_host == null)
            {
                throw new InvalidOperationException("Not created.");
            }
        }

        // PORTED_RVA: 0x88afac0
        public void Create(Address? address, AddressFamily addressFamily, int peerLimit, int channelLimit)
        {
            Create(address, addressFamily, peerLimit, channelLimit, 0u, 0u);
        }

        // PORTED_RVA: 0x88afacc
        public void Create(Address? address, AddressFamily addressFamily, int peerLimit, int channelLimit, uint incomingBandwidth, uint outgoingBandwidth)
        {
            if (_host != null)
            {
                throw new InvalidOperationException("Already created.");
            }
            if (peerLimit < 0 || peerLimit > 4095)
            {
                throw new ArgumentOutOfRangeException("peerLimit");
            }
            CheckChannelLimit(channelLimit);
            _host = HostCreate(address, addressFamily, peerLimit, channelLimit, incomingBandwidth, outgoingBandwidth);
            if (_host == null)
            {
                throw new ENetException(0, "Host creation call failed.");
            }
        }

        // PORTED_RVA: 0x88afbf8
        private ENetHost* HostCreate(Address? address, AddressFamily addressFamily, int peerLimit, int channelLimit, uint incomingBandwidth, uint outgoingBandwidth)
        {
            ushort family;
            if (addressFamily == AddressFamily.InterNetworkV6)
            {
                family = (ushort)Native.enet_get_af_inet6();
            }
            else if (addressFamily == AddressFamily.InterNetwork)
            {
                family = (ushort)Native.enet_get_af_inet();
            }
            else
            {
                throw new ArgumentException("family");
            }

            if (address == null)
            {
                return Native.enet_host_create((ENetAddress*)null, family, (IntPtr)peerLimit, (IntPtr)channelLimit, incomingBandwidth, outgoingBandwidth);
            }

            ENetAddress nativeAddress = address.NativeData;
            return Native.enet_host_create(ref nativeAddress, family, (IntPtr)peerLimit, (IntPtr)channelLimit, incomingBandwidth, outgoingBandwidth);
        }

        // PORTED_RVA: 0x88afeec
        protected virtual void Dispose(bool disposing)
        {
            if (_host != null)
            {
                Native.enet_host_destroy(_host);
                _host = null;
            }
        }

        // PORTED_RVA: 0x88aff88
        public int CheckEvents(out Event @event)
        {
            CheckCreated();
            int ret = Native.enet_host_check_events(_host, out ENetEvent nativeEvent);
            if (ret <= 0)
            {
                @event = default;
            }
            else
            {
                @event = new Event(nativeEvent);
            }
            return ret;
        }

        // PORTED_RVA: 0x88b0064
        public Peer Connect(Address address, int channelLimit, uint data)
        {
            CheckCreated();
            CheckChannelLimit(channelLimit);
            ENetAddress nativeAddress = address.NativeData;
            ENetPeer* peer = Native.enet_host_connect(_host, ref nativeAddress, (byte)channelLimit, data);
            if (peer == null)
            {
                throw new ENetException(0, "Host connect call failed.");
            }
            return new Peer(peer);
        }

        // PORTED_RVA: 0x88b0204
        public int Service(int timeout)
        {
            if (timeout < 0)
            {
                throw new ArgumentOutOfRangeException("timeout");
            }
            CheckCreated();
            return Native.enet_host_service(_host, null, (uint)timeout);
        }

        // PORTED_RVA: 0x88b0310
        public void Checksum(bool enabled)
        {
            Native.enet_host_checksum(_host, enabled ? 1 : 0);
        }
    }
}
