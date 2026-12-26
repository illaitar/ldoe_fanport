// PORTED_CLASS: ENetCS.NativeStructs.ENetList
using System.Runtime.InteropServices;

namespace ENetCS.NativeStructs
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct ENetList
    {
        public ENetListNode* sentinel;
    }
}
