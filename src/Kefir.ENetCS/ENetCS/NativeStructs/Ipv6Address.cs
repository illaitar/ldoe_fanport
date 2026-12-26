// PORTED_CLASS: ENetCS.NativeStructs.Ipv6Address
namespace ENetCS.NativeStructs
{
    public unsafe struct Ipv6Address
    {
        public uint flow_info;
        public fixed uint host[4];
        public uint scope_id;
    }
}
