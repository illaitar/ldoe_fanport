// PORTED_CLASS: LdoeClient.Controllers.UdpEventGenerator.EmptyReplicationChecker
using Framework.Legacy.Core.Value;

namespace LdoeClient.Controllers.UdpEventGenerator
{
    public class EmptyReplicationChecker : IReplicationChecker
    {
        // PORTED_RVA: 0x8a77934
        public static readonly EmptyReplicationChecker Instance = new EmptyReplicationChecker();

        // PORTED_RVA: 0x8a7791c
        public bool ValidateWhole(IValue whole)
        {
            return true;
        }

        // PORTED_RVA: 0x8a77924
        public bool ValidateDiff(IValue diff)
        {
            return true;
        }

        // PORTED_RVA: 0x8a7792c
        public EmptyReplicationChecker()
        {
        }
    }
}
