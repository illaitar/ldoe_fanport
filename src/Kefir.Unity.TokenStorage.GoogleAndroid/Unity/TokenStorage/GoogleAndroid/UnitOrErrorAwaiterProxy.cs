// PORTED_CLASS: Unity.TokenStorage.GoogleAndroid.UnitOrErrorAwaiterProxy
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using UnityEngine;

namespace Unity.TokenStorage.GoogleAndroid
{
    public class UnitOrErrorAwaiterProxy : AndroidJavaProxy
    {
        private readonly Awaiter<IEither<string, Unit>> _awaiter;

        // PORTED_RVA: 0x8c5fe88
        public IAwaiter<IEither<string, Unit>> Awaiter => _awaiter;

        // PORTED_RVA: 0x8c5ef7c
        public UnitOrErrorAwaiterProxy(Awaiter<IEither<string, Unit>> awaiter)
            : base("com.kfg.storage.blockstore.api.UnitAwaiter")
        {
            _awaiter = awaiter;
        }

        // PORTED_RVA: 0x8c5fe90
        public void Complete()
        {
            _awaiter.Complete(new Right<string, Unit>(Unit.unit));
        }

        // PORTED_RVA: 0x8c5ff40
        public void Fail(string message)
        {
            _awaiter.Complete(new Left<string, Unit>(message));
        }
    }
}
