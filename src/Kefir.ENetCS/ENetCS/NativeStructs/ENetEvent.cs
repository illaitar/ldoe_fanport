// PORTED_CLASS: ENetCS.NativeStructs.ENetEvent
using System.Runtime.InteropServices;
using ENet;

namespace ENetCS.NativeStructs
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct ENetEvent
    {
        public EventType type;
        public ENetPeer* peer;
        public byte channelID;
        public uint data;
        public ENetPacket* packet;
    }
}
