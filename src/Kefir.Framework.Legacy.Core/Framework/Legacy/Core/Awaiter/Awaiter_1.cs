// PORTED_CLASS: Framework.Legacy.Core.Awaiter.Awaiter`1
using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace Framework.Legacy.Core.Awaiter
{
    public class Awaiter<T> : IDeferred<T>, IAwaiter<T>, INotifyCompletion
    {
        private Action _continuation;
        private bool _isCompleted;
        private T _result;
        private Exception _exception;

        public bool IsCompleted
        {
            // PORTED_RVA: 0x7b275cc
            get => _isCompleted;
        }

        // PORTED_RVA: 0x7b2750c
        public void OnCompleted(Action continuation)
        {
            if (_isCompleted)
            {
                continuation?.Invoke();
                return;
            }

            _continuation += continuation;
        }

        // PORTED_RVA: 0x7b275d4
        public T GetResult()
        {
            if (!_isCompleted)
            {
                throw new InvalidOperationException("Awaiter<" + typeof(T).Name + ">.GetResult() before completion");
            }

            if (_exception != null)
            {
                ExceptionDispatchInfo.Capture(_exception).Throw();
            }

            return _result;
        }

        // PORTED_RVA: 0x7b276d0
        public IAwaiter<T> GetAwaiter()
        {
            return this;
        }

        // PORTED_RVA: 0x7b276d4
        public void Complete(T result)
        {
            if (_isCompleted)
            {
                return;
            }

            _isCompleted = true;
            _result = result;
            _continuation?.Invoke();
            _continuation = null;
        }

        // PORTED_RVA: 0x7b27734
        public void CompleteWithException(Exception ex)
        {
            if (_isCompleted)
            {
                return;
            }

            _isCompleted = true;
            _exception = ex;
            _continuation?.Invoke();
            _continuation = null;
        }

        // PORTED_RVA: 0x7b27784
        public Awaiter()
        {
        }
    }
}
