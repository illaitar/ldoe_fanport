// PORTED_CLASS: Client.Auth.Storage.UidAuth.EmptyUidAuthStore
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Client.Auth.Storage.UidAuth
{
    public class EmptyUidAuthStore : IUidAuthStore
    {
        private static IUidAuthStore _instance;
        private readonly Awaiter<IValue> _getAwaiter;
        private readonly Awaiter<IEither<IValue, IValue>> _saveDeleteAwaiter;

        // PORTED_RVA: 0x53599d4
        public static IUidAuthStore Instance => _instance ??= new EmptyUidAuthStore();

        // PORTED_RVA: 0x535e4ac
        public EmptyUidAuthStore()
        {
            _getAwaiter = new Awaiter<IValue>();
            _saveDeleteAwaiter = new Awaiter<IEither<IValue, IValue>>();
            _getAwaiter.Complete(null);
            _saveDeleteAwaiter.Complete(ValueExtensions.Consts.EmptyRight);
        }

        // PORTED_RVA: 0x535e610
        public IAwaiter<IValue> GetUidAuth()
        {
            return _getAwaiter;
        }

        // PORTED_RVA: 0x535e618
        public IAwaiter<IEither<IValue, IValue>> SaveUidAuth(IValue data)
        {
            return _saveDeleteAwaiter;
        }

        // PORTED_RVA: 0x535e620
        public IAwaiter<IEither<IValue, IValue>> DeleteUidAuth()
        {
            return _saveDeleteAwaiter;
        }
    }
}
