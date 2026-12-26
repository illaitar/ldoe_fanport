// PORTED_CLASS: ENetCS.NativeStructs.ENetChannel
using System.Runtime.InteropServices;

namespace ENetCS.NativeStructs
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct ENetChannel
    {
        public ushort outgoingReliableSequenceNumber;
        public ushort outgoingUnreliableSequenceNumber;
        public ushort usedReliableWindows;
        public ushort reliableWindows;
        public ushort incomingReliableSequenceNumber;
        public ushort incomingUnreliableSequenceNumber;
        public ENetList* incomingReliableCommands;
        public ENetList* incomingUnreliableCommands;
    }
}
