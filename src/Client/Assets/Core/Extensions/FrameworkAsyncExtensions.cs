// PORTED_CLASS: Assets.Core.Extensions.FrameworkAsyncExtensions
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Framework.Core.Either;
using Framework.Core.Unit;

namespace Assets.Core.Extensions
{
    public static class FrameworkAsyncExtensions
    {
        private const double MaxResponsiveFrameSeconds = 0.1d;

        // PORTED_RVA: 0x66cbb90
        public static async global::Framework.Async.Awaiter.IAwaiter<IEither<Unit, T>> WithTimeout<T>(this global::Framework.Async.Awaiter.IAwaiter<T> awaiter, TimeSpan timeout)
        {
            return await WithTimeoutCore(awaiter.AsTask(), timeout);
        }

        // PORTED_RVA: 0x66cc13c
        public static async global::Framework.Async.Awaiter.IAwaiter<IEither<Unit, T>> WithTimeoutWhileResponsive<T>(this global::Framework.Async.Awaiter.IAwaiter<T> awaiter, TimeSpan timeout)
        {
            double remaining = timeout.TotalSeconds;
            long prevTimestamp = Stopwatch.GetTimestamp();
            while (remaining > 0.0 && !awaiter.IsCompleted)
            {
                await MainThreadSynchronizer.WaitForMainThread();
                long now = Stopwatch.GetTimestamp();
                double dt = Math.Min((double)(now - prevTimestamp) / Stopwatch.Frequency, MaxResponsiveFrameSeconds);
                remaining -= dt;
                prevTimestamp = now;
            }

            if (awaiter.IsCompleted)
            {
                return new Right<Unit, T>(awaiter.GetResult());
            }

            return new Left<Unit, T>(Unit.unit);
        }

        // PORTED_RVA: 0x5b5aab0
        public static async global::Framework.Async.Awaiter.IAwaiter<Unit> Delay(TimeSpan duration)
        {
            await Task.Delay(duration);
            await MainThreadSynchronizer.WaitForMainThread();
            return Unit.unit;
        }

        // PORTED_RVA: 0x66cbc40
        public static async global::Framework.Legacy.Core.Awaiter.IAwaiter<IEither<Unit, T>> WithTimeout<T>(this global::Framework.Legacy.Core.Awaiter.IAwaiter<T> awaiter, TimeSpan timeout)
        {
            return await WithTimeoutCore(awaiter.AsTask(), timeout);
        }

        // PORTED_RVA: 0x66cae1c
        public static Task<T> AsTask<T>(this global::Framework.Async.Awaiter.IAwaiter<T> awaiter)
        {
            return AsTaskCore(awaiter.GetResult, awaiter.OnCompleted, () => awaiter.IsCompleted);
        }

        // PORTED_RVA: 0x66cb030
        public static Task<T> AsTask<T>(this global::Framework.Legacy.Core.Awaiter.IAwaiter<T> awaiter)
        {
            return AsTaskCore(awaiter.GetResult, awaiter.OnCompleted, () => awaiter.IsCompleted);
        }

        // PORTED_RVA: 0x66cbe78
        private static async Task<IEither<Unit, T>> WithTimeoutCore<T>(Task<T> operationTask, TimeSpan timeout)
        {
            using (CancellationTokenSource cts = new CancellationTokenSource())
            {
                Task completed = await Task.WhenAny(operationTask, Task.Delay(timeout, cts.Token));
                await MainThreadSynchronizer.WaitForMainThread();
                if (completed == operationTask)
                {
                    cts.Cancel();
                    return new Right<Unit, T>(await operationTask);
                }

                return new Left<Unit, T>(Unit.unit);
            }
        }

        // PORTED_RVA: 0x66cb69c
        private static Task<T> AsTaskCore<T>(Func<T> getResult, Action<Action> onCompleted, Func<bool> isCompleted)
        {
            TaskCompletionSource<T> tcs = new TaskCompletionSource<T>();
            StrongBox<int> done = new StrongBox<int>(0);
            void TryComplete()
            {
                if (Interlocked.Exchange(ref done.Value, 1) == 0)
                {
                    tcs.TrySetResult(getResult());
                }
            }

            onCompleted(TryComplete);
            if (isCompleted())
            {
                TryComplete();
            }

            return tcs.Task;
        }
    }
}
