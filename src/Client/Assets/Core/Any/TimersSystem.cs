// PORTED_CLASS: Assets.Core.Any.TimersSystem
using System;
using System.Collections.Generic;
using Assets.Core.Ecs.System;
using Assets.Core.Manager;
using Assets.Core.Models.Identified;

namespace Assets.Core.Any
{
    public sealed class TimersSystem : ISystem, IIdentified, ITimers
    {
        private readonly SortedSet<SystemTimer> _timers = new SortedSet<SystemTimer>(new TimerComparer());
        private readonly HashSet<SystemTimer> _timersToAdd = new HashSet<SystemTimer>();
        private readonly GameManagerContext _context;
        private bool _pause;
        private int _index;

        // PORTED_RVA: 0x532c9a0
        public string Id => "timers";

        // PORTED_RVA: 0x532c9e0
        public TimersSystem(GameManagerContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x532cb00
        public ITimer BuildTimer(double duration, Action<ITimer> completeCallback, bool isRenewable = false)
        {
            SystemTimer timer = new SystemTimer(duration, _index++, _context.TsNow, completeCallback, this, isRenewable);
            AddTimer(timer);
            return timer;
        }

        // PORTED_RVA: 0x532cbb8
        public ITimer BuildTimer(double duration, bool isRenewable = false)
        {
            return BuildTimer(duration, _ => { }, isRenewable);
        }

        // PORTED_RVA: 0x532bf8c
        public void AddTimer(SystemTimer timer)
        {
            _timersToAdd.Add(timer);
        }

        // PORTED_RVA: 0x532ccb8
        public void Update(double deltaTime)
        {
            if (!_pause)
            {
                UpdateTimers();
            }
        }

        // PORTED_RVA: 0x532ccc8
        private void UpdateTimers()
        {
            long nowMilliseconds = _context.TsNow.NowMilliseconds;
            for (SystemTimer min = _timers.Min; min != null && min.TargetTsMilliseconds <= nowMilliseconds && RemoveTimer(min); min = _timers.Min)
            {
                min.Complete();
            }

            if (_timersToAdd.Count != 0)
            {
                foreach (SystemTimer timer in _timersToAdd)
                {
                    _timers.Add(timer);
                }

                _timersToAdd.Clear();
            }
        }

        // PORTED_RVA: 0x532cf48
        public void Pause(bool pause)
        {
            _pause = pause;
        }

        // PORTED_RVA: 0x532bef8
        public bool RemoveTimer(SystemTimer timer)
        {
            return _timersToAdd.Remove(timer) || _timers.Remove(timer);
        }

        // PORTED_RVA: 0x532cf50
        public void Clear()
        {
            _timers.Clear();
        }
    }
}
