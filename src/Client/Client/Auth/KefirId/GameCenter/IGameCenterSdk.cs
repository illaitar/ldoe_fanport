// PORTED_CLASS: Client.Auth.KefirId.GameCenter.IGameCenterSdk
namespace Client.Auth.KefirId.GameCenter
{
    public interface IGameCenterSdk
    {
        bool Authenticated { get; }
        global::Client.Auth.KefirId.GameCenter.GameCenterPlayer Player { get; }
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.GameCenter.GameCenterAuthFailure, global::Framework.Core.Unit.Unit>> Authenticate();
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Client.Auth.KefirId.GameCenter.GameCenterSignature>> GenerateLegacySignature();
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Client.Auth.KefirId.GameCenter.GameCenterSignature>> FetchTeamSignature();
    }
}
