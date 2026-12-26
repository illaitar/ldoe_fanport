using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;

namespace Assets.Core.UI.Common.TimerView.Timers
{
    public sealed class AmountTimer : ITimer
    {
        private readonly Player _player;
        private readonly IAmount _endTs;

        // PORTED_RVA: 0x53e40bc
        public AmountTimer(Player player, IAmount endTs)
        {
            _player = player;
            _endTs = endTs;
        }

        // PORTED_RVA: 0x53e4100
        public double GetTime()
        {
            return _endTs.Generate(_player, _player.Context.Arguments) - _player.Context.TsNow.Now;
        }
    }
}
