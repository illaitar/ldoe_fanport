// PORTED_CLASS: LdoeClient.Models.OnlineMember.OnlineMemberModel
using System;
using Framework.Legacy.Ecs.Timers;

namespace LdoeClient.Models.OnlineMember
{
    public abstract class OnlineMemberModel : IOnlineMemberModel
    {
        private readonly ITimers _timers;
        private readonly long _offlineDelay;
        private IDisposable _timer;

        // PORTED_RVA: 0x8980430
        // PORTED_RVA: 0x89804e0
        public event Action<bool, bool> OnlineChanged;

        protected abstract long OnlineTs { get; }

        // PORTED_RVA: 0x8980a70
        public virtual bool IsOnline => CheckOnline(OnlineTs);

        // PORTED_RVA: 0x8980590
        protected OnlineMemberModel(ITimers timers, long offlineDelay)
        {
            _timers = timers;
            _offlineDelay = offlineDelay;
        }

        // PORTED_RVA: 0x89805cc
        public virtual void AddListeners()
        {
            TryAttachTimer(OnlineTs);
        }

        // PORTED_RVA: 0x89806c0
        public virtual void RemoveListeners()
        {
            DetachTimer();
        }

        // PORTED_RVA: 0x898077c
        protected void OnTsChanged(long oldValue, long newValue)
        {
            if (oldValue == newValue)
            {
                return;
            }

            bool wasOnline = CheckOnline(oldValue);
            bool isOnline = CheckOnline(newValue);
            if (wasOnline != isOnline)
            {
                CallOnlineChanged(wasOnline, isOnline);
            }

            DetachTimer();
            TryAttachTimer(newValue);
        }

        // PORTED_RVA: 0x89808ec
        protected void OnIsOnlineChanged(bool oldValue, bool newValue)
        {
            if (oldValue != newValue)
            {
                CallOnlineChanged(oldValue, newValue);
            }
        }

        // PORTED_RVA: 0x89805f0
        private void TryAttachTimer(long ts)
        {
            long now = _timers.Now;
            if (ts != 0 && ts + _offlineDelay > now)
            {
                AttachTimer(now + _offlineDelay);
            }
        }

        // PORTED_RVA: 0x8980920
        private void AttachTimer(long ts)
        {
            _timer = _timers.StartTimer(ts, OnTimerElapsed);
        }

        // PORTED_RVA: 0x89806c4
        private void DetachTimer()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }
        }

        // PORTED_RVA: 0x8980a2c
        private void OnTimerElapsed()
        {
            _timer = null;
            CallOnlineChanged(true, false);
        }

        // PORTED_RVA: 0x8980804
        private bool CheckOnline(long ts)
        {
            return ts == 0 || _timers.Now < ts + _offlineDelay;
        }

        // PORTED_RVA: 0x89808c8
        private void CallOnlineChanged(bool oldValue, bool newValue)
        {
            OnlineChanged?.Invoke(oldValue, newValue);
        }
    }
}
