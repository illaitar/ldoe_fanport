// PORTED_CLASS: Framework.Legacy.Ecs.Timers.Timers
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Timer;

namespace Framework.Legacy.Ecs.Timers
{
    public class Timers : ITimers
    {
        private readonly SortedSet<ITimer> _timers = new SortedSet<ITimer>(new TimerComparer());
        private readonly INow _now;
        private long _index;

        // PORTED_RVA: 0x88f3754
        public INow NowObject => _now;

        // PORTED_RVA: 0x88f392c
        public long Now => (long)_now.Get;

        // PORTED_RVA: 0x88f375c
        public Timers(INow now)
        {
            _now = now;
        }

        // PORTED_RVA: 0x88f3828
        public IDisposable StartTimer(long ts, Action action)
        {
            Timer.Timer timer = new Timer.Timer(this, ts, _index++, action);
            _timers.Add(timer);
            return timer;
        }

        // PORTED_RVA: 0x88f39e8
        public void Update()
        {
            long now = Now;
            ITimer timer;
            while ((timer = _timers.Min) != null && timer.Time <= now)
            {
                timer.Call();
                Stop(timer);
            }
        }

        // PORTED_RVA: 0x88f3bcc
        public void Stop(ITimer timer)
        {
            _timers.Remove(timer);
        }
    }
}
