// PORTED_CLASS: Assets.Core.Extensions.AsyncExtensions
using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using Assets.Core.Any;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Extensions
{
    public static class AsyncExtensions
    {
        // PORTED_RVA: 0x64f7994
        public static IEnumerator WaitByRoutine<T>(this IAwaiter<T> awaiter, IEnumeratorResultContainer<T> resultContainer = null)
        {
            yield return new WaitUntil(() => awaiter.IsCompleted);
            T result = awaiter.GetResult();
            if (resultContainer != null)
            {
                resultContainer.SetResult(result);
            }
        }

        // PORTED_RVA: 0x64f78a0
        public static IEnumerator WaitByRoutine<T>(this Task<T> task)
        {
            yield return new WaitUntil(() => task.IsCompleted);
            if (task.Exception != null)
            {
                throw task.Exception;
            }
        }

        // PORTED_RVA: 0x5b58be8
        public static async IAwaiter<Unit> WaitForConditionAsync(Func<bool> condition)
        {
            while (!condition())
            {
                await MainThreadSynchronizer.WaitForMainThread();
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x64f80b4
        public static async IAwaiter<IEither<Unit, T>> WithTimeoutByFrames<T>(this IAwaiter<T> awaiter, TimeSpan timeout)
        {
            global::Assets.Core.Any.Timer timer = new global::Assets.Core.Any.Timer(timeout.TotalSeconds);
            while (!timer.IsCompleted && !awaiter.IsCompleted)
            {
                await MainThreadSynchronizer.WaitForMainThread();
                timer.Update(Time.deltaTime);
            }

            if (awaiter.IsCompleted)
            {
                return new Right<Unit, T>(awaiter.GetResult());
            }

            return new Left<Unit, T>(Unit.unit);
        }

        // PORTED_RVA: 0x64f7d9c
        public static async IAwaiter<IEither<Unit, T>> WithCancellationToken<T>(this IAwaiter<T> awaiter, CancellationToken cancellationToken)
        {
            while (!awaiter.IsCompleted && !cancellationToken.IsCancellationRequested)
            {
                await MainThreadSynchronizer.WaitForMainThread();
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return new Left<Unit, T>(Unit.unit);
            }

            return new Right<Unit, T>(awaiter.GetResult());
        }

        // PORTED_RVA: 0x64f7ce0
        public static async IAwaiter<IEither<Unit, T>> WithCancellationToken<T>(this IAwaiter<T> awaiter, SimpleCancellationToken cancellationToken)
        {
            while (!awaiter.IsCompleted && !cancellationToken.IsCancelled)
            {
                await MainThreadSynchronizer.WaitForMainThread();
            }

            if (cancellationToken.IsCancelled)
            {
                return new Left<Unit, T>(Unit.unit);
            }

            return new Right<Unit, T>(awaiter.GetResult());
        }

        // PORTED_RVA: 0x5b58cb0
        public static async IAwaiter<Unit> WaitForDelay(TimeSpan delay)
        {
            global::Assets.Core.Any.Timer timer = new global::Assets.Core.Any.Timer(delay.TotalSeconds);
            while (!timer.IsCompleted)
            {
                await MainThreadSynchronizer.WaitForMainThread();
                timer.Update(Time.deltaTime);
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x5b58d70
        public static async IAwaiter<Unit> WaitForFrames(int frames)
        {
            for (int i = 0; i < frames; i++)
            {
                await MainThreadSynchronizer.WaitForMainThread();
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x5b58e2c
        public static async IAwaiter<Unit> ContinueInMainThread(this Task task)
        {
            await task;
            if (!MainThreadSynchronizer.IsMainThread)
            {
                await MainThreadSynchronizer.WaitForMainThread();
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x64f725c
        public static async IAwaiter<T> ContinueInMainThread<T>(this Task<T> task)
        {
            T result = await task;
            if (!MainThreadSynchronizer.IsMainThread)
            {
                await MainThreadSynchronizer.WaitForMainThread();
            }

            return result;
        }

        // PORTED_RVA: 0x64f6f3c
        public static async IAwaiter<T> ContinueInMainThread<T>(this IAwaiter<T> awaiter)
        {
            T result = await awaiter;
            if (!MainThreadSynchronizer.IsMainThread)
            {
                await MainThreadSynchronizer.WaitForMainThread();
            }

            return result;
        }

        // PORTED_RVA: 0x64f711c
        public static async IAwaiter<T> ContinueInMainThread<T>(this global::Framework.Async.Awaiter.IAwaiter<T> awaiter)
        {
            T result = await awaiter;
            if (!MainThreadSynchronizer.IsMainThread)
            {
                await MainThreadSynchronizer.WaitForMainThread();
            }

            return result;
        }

        // PORTED_RVA: 0x5b58ef8
        public static IAwaiter<Unit> WaitForEndOfFrame(MonoBehaviour runner)
        {
            Awaiter<Unit> awaiter = new Awaiter<Unit>();
            runner.StartCoroutine(WaitForEndOfFrameRoutine(awaiter));
            return awaiter;

            static IEnumerator WaitForEndOfFrameRoutine(Awaiter<Unit> awaiter)
            {
                yield return Application.isBatchMode ? null : new WaitForEndOfFrame();
                awaiter.Complete(Unit.unit);
            }
        }
    }
}
