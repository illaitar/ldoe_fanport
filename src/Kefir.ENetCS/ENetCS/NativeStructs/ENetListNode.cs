// PORTED_CLASS: ENetCS.NativeStructs.ENetListNode
using System.Runtime.InteropServices;

namespace ENetCS.NativeStructs
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct ENetListNode
    {
        public ENetListNode* next;
        public ENetListNode* previous;
    }
}
