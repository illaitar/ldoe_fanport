// PORTED_CLASS: Assets.Core.Any.Timer
using System;
using System.Threading.Tasks;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Any
{
    public sealed class Timer : ITimer
    {
        private double _duration;
        private double _remainingTime;
        private Action _completeCallback;

        // PORTED_RVA: 0x532bffc
        public bool IsCompleted => !IsRenewable && _remainingTime <= 0d;

        // PORTED_RVA: 0x532c01c
        public bool IsRenewable { get; private set; }

        // PORTED_RVA: 0x532c02c
        public TimeSpan RemainingTime => TimeSpan.FromSeconds(_remainingTime);

        // PORTED_RVA: 0x532c090
        public object UserData { get; private set; }

        // PORTED_RVA: 0x532c0a0
        public Timer(double duration, Action callback)
        {
            _duration = duration;
            _remainingTime = duration;
            _completeCallback = callback;
            IsRenewable = duration < 0d;
        }

        // PORTED_RVA: 0x532c0f0
        public Timer(double time)
            : this(time, () => { })
        {
        }

        // PORTED_RVA: 0x532c200
        public void SetUserData(object data)
        {
            UserData = data;
        }

        // PORTED_RVA: 0x532c208
        public void Update(double deltaTime)
        {
            bool wasCompleted = IsCompleted;
            _remainingTime -= deltaTime;
            if (!wasCompleted && IsCompleted)
            {
                _completeCallback();
                if (IsRenewable)
                {
                    _remainingTime = _duration;
                }
            }
        }

        // PORTED_RVA: 0x532c27c
        public void Reset(double duration)
        {
            _duration = duration;
            _remainingTime = duration;
        }

        // PORTED_RVA: 0x532c270
        public void Restart()
        {
            _remainingTime = _duration;
        }

        // PORTED_RVA: 0x532c284
        public async IAwaiter<bool> WaitForCompletion()
        {
            while (!IsCompleted)
            {
                await Task.Yield();
            }

            return true;
        }

        // PORTED_RVA: 0x532c34c
        public void Stop()
        {
            IsRenewable = false;
            _remainingTime = 0d;
            _completeCallback = () => { };
        }
    }
}
