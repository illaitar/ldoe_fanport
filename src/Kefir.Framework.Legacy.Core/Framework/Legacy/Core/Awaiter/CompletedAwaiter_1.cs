// PORTED_CLASS: Framework.Legacy.Core.Awaiter.CompletedAwaiter`1
using System;
using System.Runtime.CompilerServices;

namespace Framework.Legacy.Core.Awaiter
{
    internal sealed class CompletedAwaiter<T> : IAwaiter<T>, INotifyCompletion
    {
        private readonly T _value;

        public bool IsCompleted
        {
            // PORTED_RVA: 0x8237854
            get => true;
        }

        // PORTED_RVA: 0x823781c
        public CompletedAwaiter(T value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x823785c
        public void OnCompleted(Action continuation)
        {
            continuation?.Invoke();
        }

        // PORTED_RVA: 0x8237878
        public T GetResult()
        {
            return _value;
        }

        // PORTED_RVA: 0x8237884
        public IAwaiter<T> GetAwaiter()
        {
            return this;
        }
    }
}
