// PORTED_CLASS: Client.Auth.KefirId.IKefirIdService
namespace Client.Auth.KefirId
{
    public interface IKefirIdService
    {
        global::System.Collections.Generic.IReadOnlyCollection<global::Client.Auth.KefirId.KefirIdProviderType> AvailableProviders { get; }
        bool SignInInProgress { get; }
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> SignIn(global::Client.Auth.KefirId.KefirIdProviderType providerType);
        global::Framework.Async.Awaiter.IAwaiter<global::Client.Auth.KefirId.KefirIdEndpoint> ResolveEndpoint();
    }
}
