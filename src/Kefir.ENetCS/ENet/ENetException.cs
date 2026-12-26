// PORTED_CLASS: ENet.ENetException
using System;

namespace ENet
{
    public class ENetException : Exception
    {
        public int Code
        {
            get;
            // PORTED_RVA: 0x88af93c
            private set;
        }

        // PORTED_RVA: 0x88af8c8
        public ENetException(int code, string message) : base(message)
        {
            Code = code;
        }
    }
}
