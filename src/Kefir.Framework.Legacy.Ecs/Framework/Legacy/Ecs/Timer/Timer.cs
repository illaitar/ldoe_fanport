// PORTED_CLASS: Framework.Legacy.Ecs.Timer.Timer
using System;

namespace Framework.Legacy.Ecs.Timer
{
    public class Timer : ITimer, IDisposable
    {
        private readonly Timers.Timers _timers;
        private readonly Action _action;

        // PORTED_RVA: 0x88f3c44
        public long Time { get; }

        // PORTED_RVA: 0x88f3c4c
        public long Index { get; }

        // PORTED_RVA: 0x88f38d4
        public Timer(Timers.Timers timers, long time, long index, Action action)
        {
            _timers = timers;
            _action = action;
            Time = time;
            Index = index;
        }

        // PORTED_RVA: 0x88f3c24
        public void Call()
        {
            _action();
        }

        // PORTED_RVA: 0x88f3c54
        public void Dispose()
        {
            _timers.Stop(this);
        }
    }
}
