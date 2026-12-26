// PORTED_CLASS: ENet.Native
using System;
using System.Runtime.InteropServices;
using ENetCS.NativeStructs;

namespace ENet
{
    public static unsafe class Native
    {
        // PORTED_RVA: 0x88af7f8
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern int enet_get_af_inet();

        // PORTED_RVA: 0x88af85c
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern int enet_get_af_inet6();

        // PORTED_RVA: 0x88afd84
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern ENetHost* enet_host_create(ref ENetAddress address, ushort family, IntPtr peerLimit, IntPtr channelLimit, uint incomingBandwidth, uint outgoingBandwidth);

        // PORTED_RVA: 0x88afe38
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern ENetHost* enet_host_create(ENetAddress* address, ushort family, IntPtr peerLimit, IntPtr channelLimit, uint incomingBandwidth, uint outgoingBandwidth);

        // PORTED_RVA: 0x88aff0c
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern void enet_host_destroy(ENetHost* host);

        // PORTED_RVA: 0x88affe0
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern int enet_host_check_events(ENetHost* host, out ENetEvent @event);

        // PORTED_RVA: 0x88b0168
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern ENetPeer* enet_host_connect(ENetHost* host, ref ENetAddress address, byte channelCount, uint data);

        // PORTED_RVA: 0x88b027c
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern int enet_host_service(ENetHost* host, ENetEvent* @event, uint timeout);

        // PORTED_RVA: 0x88b031c
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern void enet_host_checksum(ENetHost* host, int enabled);

        // PORTED_RVA: 0x88b0484
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern int enet_initialize_with_callbacks(uint version, ref ENetCallbacks inits);

        // PORTED_RVA: 0x88b0568
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern void enet_deinitialize();

        // PORTED_RVA: 0x88b05cc
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern ENetPacket* enet_packet_create(void* data, IntPtr dataLength, PacketFlags flags);

        // PORTED_RVA: 0x88b0660
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern void enet_packet_destroy(ENetPacket* packet);

        // PORTED_RVA: 0x88b06dc
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern void enet_peer_throttle_configure(ENetPeer* peer, uint interval, uint acceleration, uint deceleration);

        // PORTED_RVA: 0x88b0778
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern int enet_peer_send(ENetPeer* peer, byte channelID, ENetPacket* packet);

        // PORTED_RVA: 0x88b080c
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern void enet_peer_disconnect_now(ENetPeer* peer, uint data);

        // PORTED_RVA: 0x88b0890
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern void enet_peer_disconnect(ENetPeer* peer, uint data);

        // PORTED_RVA: 0x88b0914
        [DllImport("enet", CallingConvention = CallingConvention.Cdecl)]
        public static extern void enet_peer_timeout(ENetPeer* peer, uint timeoutLimit, uint timeoutMinimum, uint timeoutMaximum);
    }
}
