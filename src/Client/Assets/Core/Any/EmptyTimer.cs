// PORTED_CLASS: Assets.Core.Any.EmptyTimer
using System;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Any
{
    public sealed class EmptyTimer : ITimer
    {
        // PORTED_RVA: 0x532b7b4
        public static ITimer Instance { get; }

        // PORTED_RVA: 0x532b928
        static EmptyTimer()
        {
            Instance = new EmptyTimer();
        }

        public bool IsCompleted
        {
            // PORTED_RVA: 0x532b80c
            get => true;
        }

        public bool IsRenewable
        {
            // PORTED_RVA: 0x532b814
            get => false;
        }

        public TimeSpan RemainingTime
        {
            // PORTED_RVA: 0x532b81c
            get => TimeSpan.Zero;
        }

        public object UserData
        {
            // PORTED_RVA: 0x532b874
            get => null;
        }

        // PORTED_RVA: 0x532b87c
        private EmptyTimer()
        {
        }

        // PORTED_RVA: 0x532b884
        public void Reset(double duration)
        {
        }

        // PORTED_RVA: 0x532b888
        public void Restart()
        {
        }

        // PORTED_RVA: 0x532b88c
        public void SetUserData(object data)
        {
        }

        // PORTED_RVA: 0x532b890
        public IAwaiter<bool> WaitForCompletion()
        {
            return CompletedAwaiter.Default<bool>();
        }

        // PORTED_RVA: 0x532b924
        public void Stop()
        {
        }
    }
}
