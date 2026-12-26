// PORTED_CLASS: ENetCS.NativeStructs.Ipv4Address
namespace ENetCS.NativeStructs
{
    public unsafe struct Ipv4Address
    {
        public uint host;
        public fixed uint padding[5];
    }
}
