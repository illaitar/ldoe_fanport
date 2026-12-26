// PORTED_CLASS: ENet.Address
using System;
using System.Net;
using System.Net.Sockets;
using ENetCS.NativeStructs;

namespace ENet
{
    public class Address
    {
        private ENetAddress _address;

        public ENetAddress NativeData
        {
            // PORTED_RVA: 0x88af660
            get => _address;
        }

        public ushort Port
        {
            // PORTED_RVA: 0x88af674
            set => _address.port = value;
        }

        // PORTED_RVA: 0x88af8c0
        public Address()
        {
        }

        // PORTED_RVA: 0x88af67c
        public void SetHostIp(IPAddress address)
        {
            if (address.AddressFamily == AddressFamily.InterNetworkV6)
            {
                _address.family = (ushort)Native.enet_get_af_inet6();
                _address.host = new IpAddress(address.GetAddressBytes());
            }
            else if (address.AddressFamily == AddressFamily.InterNetwork)
            {
                _address.family = (ushort)Native.enet_get_af_inet();
                _address.host = new IpAddress(BitConverter.ToUInt32(address.GetAddressBytes()));
            }
            else
            {
                throw new ArgumentException("AddressFamily");
            }
        }
    }
}
