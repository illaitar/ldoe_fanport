using Assets.Core.Models.Users.LocalTimers;

namespace Assets.Core.UI.Common.TimerView.Timers
{
    public sealed class LocalTimer : ITimer
    {
        private readonly ILocalTimer _timer;

        // PORTED_RVA: 0x53e4694
        public LocalTimer(ILocalTimer timer)
        {
            _timer = timer;
        }

        // PORTED_RVA: 0x53e46c4
        public double GetTime()
        {
            return _timer.RemainingTime.TotalSeconds;
        }
    }
}
