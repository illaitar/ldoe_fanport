// PORTED_CLASS: Framework.Legacy.Core.AsyncBuilder.AsyncBuilder`1
using System;
using System.Runtime.CompilerServices;
using Framework.Legacy.Core.Awaiter;

namespace Framework.Legacy.Core.AsyncBuilder
{
    public class AsyncBuilder<T>
    {
        private readonly IDeferred<T> _awaiter;

        public IAwaiter<T> Task
        {
            // PORTED_RVA: 0x794b308
            get => _awaiter;
        }

        // PORTED_RVA: 0x794b0c8
        public static AsyncBuilder<T> Create()
        {
            return new AsyncBuilder<T>();
        }

        // PORTED_RVA: 0x60fef94
        public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
        {
            stateMachine.MoveNext();
        }

        // PORTED_RVA: 0x794b13c
        public void SetStateMachine(IAsyncStateMachine stateMachine)
        {
        }

        // PORTED_RVA: 0x794b140
        public void SetException(Exception exception)
        {
            _awaiter.CompleteWithException(exception ?? new NullReferenceException("Original exception was null."));
        }

        // PORTED_RVA: 0x794b248
        public void SetResult(T result)
        {
            _awaiter.Complete(result);
        }

        // PORTED_RVA: 0x60fee10
        public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : INotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            IAsyncStateMachine boxed = stateMachine;
            awaiter.OnCompleted(boxed.MoveNext);
        }

        // PORTED_RVA: 0x60ff974
        public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            IAsyncStateMachine boxed = stateMachine;
            awaiter.UnsafeOnCompleted(boxed.MoveNext);
        }

        // PORTED_RVA: 0x794b310
        public AsyncBuilder()
        {
            _awaiter = new Awaiter<T>();
        }
    }
}
