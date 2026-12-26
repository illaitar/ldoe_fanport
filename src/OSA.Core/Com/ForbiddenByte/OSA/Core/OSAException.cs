// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.OSAException
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Core
{
    [global::System.Serializable]
    public class OSAException : global::System.SystemException
    {
        // PORTED_RVA: 0x90304e8
        public OSAException() : base()
        {
        }

        // PORTED_RVA: 0x9028584
        public OSAException(string message) : base(message)
        {
        }

        // PORTED_RVA: 0x90304f0
        public OSAException(string message, global::System.Exception innerException) : base(message, innerException)
        {
        }
    }
}
