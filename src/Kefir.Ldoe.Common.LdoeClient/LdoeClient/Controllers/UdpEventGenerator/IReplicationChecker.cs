// PORTED_CLASS: LdoeClient.Controllers.UdpEventGenerator.IReplicationChecker
using Framework.Legacy.Core.Value;

namespace LdoeClient.Controllers.UdpEventGenerator
{
    public interface IReplicationChecker
    {
        bool ValidateWhole(IValue whole);
        bool ValidateDiff(IValue diff);
    }
}
