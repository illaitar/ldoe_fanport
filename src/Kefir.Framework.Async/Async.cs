// PORTED_CLASS: Framework.Async.Awaiter.Awaiter`1
// PORTED_CLASS: Framework.Async.StateMachineRunner.StateMachineRunner`1
// PORTED_CLASS: Framework.Async.AsyncBuilder.AsyncBuilder`1
using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace Framework.Async.Awaiter
{
    using Framework.Async.AsyncBuilder;

    [AsyncMethodBuilder(typeof(AsyncBuilder<>))]
    public interface IAwaiter<out T> : INotifyCompletion
    {
        bool IsCompleted { get; }
        IAwaiter<T> GetAwaiter();
        T GetResult();
    }

    public interface IDeferred<in T>
    {
        void Complete(T result);
    }

    public class Awaiter<T> : IAwaiter<T>, INotifyCompletion, IDeferred<T>
    {
        private Action _continuation;
        private bool _isCompleted;
        private T _result;
        private Exception _exception;

        // PORTED_RVA: 0x7b26b2c
        public bool IsCompleted => _isCompleted;

        // PORTED_RVA: 0x7b26bf8
        public Awaiter()
        {
        }

        // PORTED_RVA: 0x7b26a9c
        public void OnCompleted(Action continuation)
        {
            _continuation = (Action)Delegate.Combine(_continuation, continuation);
        }

        // PORTED_RVA: 0x7b26b34
        public T GetResult()
        {
            if (!_isCompleted)
                throw new Exception();
            if (_exception != null)
                ExceptionDispatchInfo.Capture(_exception).Throw();
            return _result;
        }

        // PORTED_RVA: 0x7b26b94
        public IAwaiter<T> GetAwaiter() => this;

        // PORTED_RVA: 0x7b26b98
        public void ThrowException(Exception e)
        {
            _exception = e;
            Continue();
        }

        // PORTED_RVA: 0x7b26bb4
        public void Complete(T result)
        {
            _result = result;
            Continue();
        }

        // PORTED_RVA: 0x7b26bbc
        private void Continue()
        {
            _isCompleted = true;
            _continuation?.Invoke();
            _continuation = null;
        }
    }
}

namespace Framework.Async.StateMachineRunner
{
    public interface IStateMachineRunner : IDisposable
    {
        Action MoveNext { get; }
    }

    public class StateMachineRunner<TStateMachine> : IStateMachineRunner, IDisposable
        where TStateMachine : IAsyncStateMachine
    {
        private static readonly ConcurrentQueue<StateMachineRunner<TStateMachine>> _queue;
        private TStateMachine _stateMachine;

        // PORTED_RVA: 0x7b6f188
        public Action MoveNext { get; }

        // PORTED_RVA: 0x7b6f5c0
        static StateMachineRunner()
        {
            _queue = new ConcurrentQueue<StateMachineRunner<TStateMachine>>();
        }

        // PORTED_RVA: 0x7b6f190
        private StateMachineRunner()
        {
            MoveNext = Run;
        }

        // PORTED_RVA: 0x7b6f218
        public static void Create(ref TStateMachine stateMachine, ref IStateMachineRunner runner)
        {
            if (!_queue.TryDequeue(out StateMachineRunner<TStateMachine> item))
                item = new StateMachineRunner<TStateMachine>();
            runner = item;
            item._stateMachine = stateMachine;
        }

        // PORTED_RVA: 0x7b6f38c
        private void Run()
        {
            _stateMachine.MoveNext();
        }

        // PORTED_RVA: 0x7b6f410
        public void Dispose()
        {
            _stateMachine = default;
            _queue.Enqueue(this);
        }
    }
}

namespace Framework.Async.AsyncBuilder
{
    using Framework.Async.Awaiter;
    using Framework.Async.StateMachineRunner;

    public class AsyncBuilder<T>
    {
        private IStateMachineRunner _runner;
        private readonly Awaiter<T> _awaiter;

        // PORTED_RVA: 0x794a510
        public AsyncBuilder()
        {
            _awaiter = new Awaiter<T>();
        }

        // PORTED_RVA: 0x794a518
        public static AsyncBuilder<T> Create() => new AsyncBuilder<T>();

        // PORTED_RVA: 0x794a5d0
        public IAwaiter<T> Task => _awaiter;

        // PORTED_RVA: 0x60f7d44
        public void Start<TStateMachine>(ref TStateMachine stateMachine)
            where TStateMachine : IAsyncStateMachine
        {
            stateMachine.MoveNext();
        }

        // PORTED_RVA: 0x794a58c
        public void SetStateMachine(IAsyncStateMachine stateMachine)
        {
        }

        // PORTED_RVA: 0x794a590
        public void SetException(Exception exception)
        {
            Clear();
            _awaiter.ThrowException(exception);
        }

        // PORTED_RVA: 0x794a5d8
        public void SetResult(T result)
        {
            Clear();
            _awaiter.Complete(result);
        }

        // PORTED_RVA: 0x60f7a5c
        public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : INotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            if (_runner == null)
                StateMachineRunner<TStateMachine>.Create(ref stateMachine, ref _runner);
            awaiter.OnCompleted(_runner.MoveNext);
        }

        // PORTED_RVA: 0x60fc65c
        public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            if (_runner == null)
                StateMachineRunner<TStateMachine>.Create(ref stateMachine, ref _runner);
            awaiter.UnsafeOnCompleted(_runner.MoveNext);
        }

        // PORTED_RVA: 0x794a620
        private void Clear()
        {
            if (_runner != null)
            {
                _runner.Dispose();
                _runner = null;
            }
        }
    }
}
