// PORTED_CLASS: Client.Auth.Storage.InMemoryAuthTokenStore
using Framework.Core.Either;
using Framework.Legacy.Core.Awaiter;

namespace Client.Auth.Storage
{
    public sealed class InMemoryAuthTokenStore : IAuthTokenStore
    {
        private string _token;

        // PORTED_RVA: 0x535276c
        public InMemoryAuthTokenStore(string token)
        {
            _token = token;
        }

        // PORTED_RVA: 0x535279c
        public IAwaiter<IEither<AuthTokenStoreFailure, string>> Get()
        {
            return CompletedAwaiter.Of<IEither<AuthTokenStoreFailure, string>>(
                new Right<AuthTokenStoreFailure, string>(_token));
        }

        // PORTED_RVA: 0x5352830
        public IAwaiter<bool> Save(string token)
        {
            _token = token;
            return CompletedAwaiter.Of(true);
        }

        // PORTED_RVA: 0x5352894
        public IAwaiter<bool> Delete()
        {
            _token = null;
            return CompletedAwaiter.Of(true);
        }
    }
}
