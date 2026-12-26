// PORTED_CLASS: Unity.TokenStorage.GoogleAndroid.MaybeStringOrErrorAwaiterProxy
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Maybe;
using UnityEngine;

namespace Unity.TokenStorage.GoogleAndroid
{
    public class MaybeStringOrErrorAwaiterProxy : AndroidJavaProxy
    {
        private readonly Awaiter<IEither<string, IMaybe<string>>> _awaiter;

        // PORTED_RVA: 0x8c5fa30
        public IAwaiter<IEither<string, IMaybe<string>>> Awaiter => _awaiter;

        // PORTED_RVA: 0x8c5f184
        public MaybeStringOrErrorAwaiterProxy(Awaiter<IEither<string, IMaybe<string>>> awaiter)
            : base("com.kfg.storage.blockstore.api.MaybeStringAwaiter")
        {
            _awaiter = awaiter;
        }

        // PORTED_RVA: 0x8c5fa38
        public void Complete()
        {
            _awaiter.Complete(new Right<string, IMaybe<string>>(new Nothing<string>()));
        }

        // PORTED_RVA: 0x8c5fb1c
        public void Complete(string result)
        {
            _awaiter.Complete(new Right<string, IMaybe<string>>(new Just<string>(result)));
        }

        // PORTED_RVA: 0x8c5fc08
        public void Fail(string message)
        {
            _awaiter.Complete(new Left<string, IMaybe<string>>(message));
        }
    }
}
