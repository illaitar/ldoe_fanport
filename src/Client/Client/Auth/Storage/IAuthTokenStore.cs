// PORTED_CLASS: Client.Auth.Storage.IAuthTokenStore
namespace Client.Auth.Storage
{
    public interface IAuthTokenStore
    {
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Storage.AuthTokenStoreFailure, string>> Get();
        global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> Save(string token);
        global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> Delete();
    }
}
