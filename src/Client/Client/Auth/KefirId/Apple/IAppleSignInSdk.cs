// PORTED_CLASS: Client.Auth.KefirId.Apple.IAppleSignInSdk
namespace Client.Auth.KefirId.Apple
{
    public interface IAppleSignInSdk
    {
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.Apple.AppleSignInFailure, global::Client.Auth.KefirId.Apple.AppleSignInCredential>> SignIn();
    }
}
