// PORTED_CLASS: Assets.Core.Any.SystemTimer
using System;
using Assets.Core.Models.TsNow;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Any
{
    public sealed class SystemTimer : ISystemTimer, ITimer
    {
        private readonly ITsNow _tsNow;
        private readonly Action<ITimer> _completeCallback;
        private readonly TimersSystem _timers;
        private Awaiter<bool> _awaiter;

        // PORTED_RVA: 0x532b990
        public long TargetTsMilliseconds { get; private set; }

        // PORTED_RVA: 0x532b9a0
        public long Index { get; }

        // PORTED_RVA: 0x532b9a8
        public bool IsCompleted => _awaiter.IsCompleted;

        // PORTED_RVA: 0x532b9f0
        public bool IsRenewable { get; }

        // PORTED_RVA: 0x532b9f8
        public double Period { get; private set; }

        // PORTED_RVA: 0x532ba08
        public TimeSpan RemainingTime => TimeSpan.FromMilliseconds(System.Math.Max(TargetTsMilliseconds - _tsNow.NowMilliseconds, 0L));

        // PORTED_RVA: 0x532bb2c
        public object UserData { get; private set; }

        // PORTED_RVA: 0x532bb3c
        private long PeriodMilliseconds => (long)(Period * 1000d);

        // PORTED_RVA: 0x532bb68
        public SystemTimer(double duration, long index, ITsNow tsNow, Action<ITimer> completeCallback, TimersSystem timers, bool isRenewable = false)
        {
            _awaiter = new Awaiter<bool>();
            Period = duration;
            TargetTsMilliseconds = tsNow.NowMilliseconds + PeriodMilliseconds;
            Index = index;
            _tsNow = tsNow;
            _completeCallback = completeCallback;
            _timers = timers;
            IsRenewable = isRenewable;
        }

        // PORTED_RVA: 0x532bd08
        public void SetUserData(object data)
        {
            UserData = data;
        }

        // PORTED_RVA: 0x532bd10
        public IAwaiter<bool> WaitForCompletion()
        {
            return _awaiter;
        }

        // PORTED_RVA: 0x532bd18
        public void Complete()
        {
            _completeCallback(this);
            _awaiter.Complete(true);
            if (IsRenewable)
            {
                Restart();
            }
        }

        // PORTED_RVA: 0x532bef0
        public void Reset(double duration)
        {
            Period = duration;
            Restart();
        }

        // PORTED_RVA: 0x532bda4
        public void Restart()
        {
            _timers.RemoveTimer(this);
            TargetTsMilliseconds = _tsNow.NowMilliseconds + PeriodMilliseconds;
            if (IsCompleted)
            {
                _awaiter = new Awaiter<bool>();
            }

            _timers.AddTimer(this);
        }

        // PORTED_RVA: 0x532bfe4
        public void Stop()
        {
            _timers.RemoveTimer(this);
        }
    }
}
