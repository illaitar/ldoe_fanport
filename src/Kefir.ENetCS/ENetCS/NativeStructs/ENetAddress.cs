// PORTED_CLASS: ENetCS.NativeStructs.ENetAddress
using System;
using System.Runtime.InteropServices;

namespace ENetCS.NativeStructs
{
    [StructLayout(LayoutKind.Sequential)]
    public struct ENetAddress
    {
        [NonSerialized]
        public ushort family;

        [NonSerialized]
        public ushort port;

        [NonSerialized]
        public IpAddress host;
    }
}
