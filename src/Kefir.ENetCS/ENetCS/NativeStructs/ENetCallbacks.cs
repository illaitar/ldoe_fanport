// PORTED_CLASS: ENetCS.NativeStructs.ENetCallbacks
using System;
using System.Runtime.InteropServices;

namespace ENetCS.NativeStructs
{
    [StructLayout(LayoutKind.Sequential)]
    public struct ENetCallbacks
    {
        public IntPtr malloc;
        public IntPtr free;
        public IntPtr no_memory;
    }
}
