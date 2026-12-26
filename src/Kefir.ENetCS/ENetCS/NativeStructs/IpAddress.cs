// PORTED_CLASS: ENetCS.NativeStructs.IpAddress
using System;
using System.Runtime.InteropServices;

namespace ENetCS.NativeStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public struct IpAddress
    {
        [FieldOffset(0)]
        public Ipv4Address ipv4Address;

        [FieldOffset(0)]
        public Ipv6Address ipv6Address;

        // PORTED_RVA: 0x88af59c
        public IpAddress(uint host)
        {
            ipv6Address = default;
            ipv4Address = default;
            ipv4Address.host = host;
        }

        // PORTED_RVA: 0x88af5b8
        public unsafe IpAddress(byte[] host)
        {
            ipv4Address = default;
            ipv6Address = default;
            Ipv6Address addr = default;
            fixed (byte* src = host)
            {
                Buffer.MemoryCopy(src, addr.host, host.Length, host.Length);
            }
            ipv6Address = addr;
        }
    }
}
