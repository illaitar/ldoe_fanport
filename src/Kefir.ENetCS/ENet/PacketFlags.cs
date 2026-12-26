// PORTED_CLASS: ENet.PacketFlags
using System;

namespace ENet
{
    [Flags]
    public enum PacketFlags : int
    {
        None = 0,
        Reliable = 1,
        Unsequenced = 2,
        NoAllocate = 4,
        UnreliableFragmented = 8,
    }
}
