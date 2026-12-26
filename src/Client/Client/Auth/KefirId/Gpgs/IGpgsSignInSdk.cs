// PORTED_CLASS: Client.Auth.KefirId.Gpgs.IGpgsSignInSdk
namespace Client.Auth.KefirId.Gpgs
{
    public interface IGpgsSignInSdk
    {
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.Gpgs.GpgsSignInFailure, global::Client.Auth.KefirId.Gpgs.GpgsCredential>> SignIn();
    }
}
