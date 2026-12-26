// PORTED_CLASS: LdoeClient.Controllers.Time.ITimeController
using Framework.Legacy.Core.Now;

namespace LdoeClient.Controllers.Time
{
    public interface ITimeController
    {
        long SimulationTime { get; }
        ISetNow BattleNow { get; }
        ISetNow UserNow { get; }
    }
}
