// PORTED_CLASS: ENetCS.NativeStructs.ENetPacket
using System;
using System.Runtime.InteropServices;
using ENet;

namespace ENetCS.NativeStructs
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct ENetPacket
    {
        public IntPtr referenceCount;
        public PacketFlags flags;
        public void* data;
        public IntPtr dataLength;
        public IntPtr freeCallback;
    }
}
