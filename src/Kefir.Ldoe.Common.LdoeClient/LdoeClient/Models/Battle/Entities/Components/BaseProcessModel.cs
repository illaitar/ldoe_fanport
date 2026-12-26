// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.BaseProcessModel
using System;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public abstract class BaseProcessModel : IProcessModel, IListener
    {
        protected readonly ITimers _timers;
        protected long _endTime;
        private IDisposable _timer;

        // PORTED_RVA: 0x8a5068c
        public event Action Changed;

        public abstract bool IsProcessStarted { get; }
        public abstract bool InProgress { get; }
        public abstract long RemainingTime { get; }

        // PORTED_RVA: 0x8a507c4
        protected BaseProcessModel(ITimers timers)
        {
            _timers = timers;
        }

        // PORTED_RVA: 0x8a507f4
        protected void Start(long endTime)
        {
            _endTime = endTime;
            RemoveTimer();
            _timer = _timers.StartTimer(endTime, OnTimerEnd);
            CallChanged();
        }

        // PORTED_RVA: 0x8a50a08
        protected void Stop()
        {
            _endTime = 0;
            RemoveTimer();
            CallChanged();
        }

        // PORTED_RVA: 0x8a50934
        private void RemoveTimer()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }
        }

        // PORTED_RVA: 0x8a50a3c
        private void OnTimerEnd()
        {
            _timer = null;
            CallChanged();
        }

        // PORTED_RVA: 0x8a509ec
        private void CallChanged()
        {
            if (Changed != null)
            {
                Changed();
            }
        }

        public abstract void AddListener();
        public abstract void RemoveListener();
    }
}
