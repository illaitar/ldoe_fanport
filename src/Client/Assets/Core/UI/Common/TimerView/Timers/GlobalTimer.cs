using Models.Model.GlobalTimers;

namespace Assets.Core.UI.Common.TimerView.Timers
{
    public sealed class GlobalTimer : ITimer
    {
        private readonly IGlobalTimer _timer;

        // PORTED_RVA: 0x53e4574
        public GlobalTimer(IGlobalTimer timer)
        {
            _timer = timer;
        }

        // PORTED_RVA: 0x53e45a4
        public double GetTime()
        {
            return _timer.GetActivityInfo().Item2.TotalSeconds;
        }
    }
}
