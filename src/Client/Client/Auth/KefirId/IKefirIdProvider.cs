// PORTED_CLASS: Client.Auth.KefirId.IKefirIdProvider
namespace Client.Auth.KefirId
{
    public interface IKefirIdProvider
    {
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> LogIn();
    }
}
