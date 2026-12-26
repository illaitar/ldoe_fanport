// PORTED_CLASS: LdoeClient.Controllers.Time.Statistics.ITimeStatisticsController
namespace LdoeClient.Controllers.Time.Statistics
{
    public interface ITimeStatisticsController : IController
    {
        void Update();
        void BattleUpdate(long serverTs);
        void Reset();
    }
}
