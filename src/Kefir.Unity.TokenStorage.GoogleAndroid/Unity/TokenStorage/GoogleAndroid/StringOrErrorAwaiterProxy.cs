// PORTED_CLASS: Unity.TokenStorage.GoogleAndroid.StringOrErrorAwaiterProxy
using Framework.Async.Awaiter;
using Framework.Core.Either;
using UnityEngine;

namespace Unity.TokenStorage.GoogleAndroid
{
    public class StringOrErrorAwaiterProxy : AndroidJavaProxy
    {
        private readonly Awaiter<IEither<string, string>> _awaiter;

        // PORTED_RVA: 0x8c5fcac
        public IAwaiter<IEither<string, string>> Awaiter => _awaiter;

        // PORTED_RVA: 0x8c5fcb4
        public StringOrErrorAwaiterProxy(Awaiter<IEither<string, string>> awaiter)
            : base("com.kfg.storage.blockstore.api.StringAwaiter")
        {
            _awaiter = awaiter;
        }

        // PORTED_RVA: 0x8c5fd40
        public void Complete(string result)
        {
            _awaiter.Complete(new Right<string, string>(result));
        }

        // PORTED_RVA: 0x8c5fde4
        public void Fail(string message)
        {
            _awaiter.Complete(new Left<string, string>(message));
        }
    }
}
