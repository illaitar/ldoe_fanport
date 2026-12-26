// PORTED_CLASS: Client.Auth.Session.IGameSessionManager
namespace Client.Auth.Session
{
    public interface IGameSessionManager : global::Client.Auth.Session.IGameSessionSource, global::System.IDisposable
    {
        event global::System.Action Linked;
        global::Client.Auth.Session.SessionIntent.LegacyPair PendingLegacyPair { get; }
        void Initialize(global::Client.Auth.Service.IAuthenticationController authController, global::Assets.Core.Manager.BtlConnectManager.IBtlConnection btlConnection, global::Client.Auth.Storage.UidAuth.IUidAuthStore uidAuthStore, int httpMaxCount);
        void Update();
        void Update(float now);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Session.SessionClosure, global::Client.Auth.Session.SessionOpening>> Start(global::Client.Auth.Session.SessionIntent intent);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Session.SessionClosure, global::Client.Auth.Session.SessionOpening>> Retry();
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Session.SessionClosure, global::Client.Auth.Session.SessionOpening>> Restart(global::Client.Auth.Session.SessionIntent intent);
        global::Framework.Async.Awaiter.IAwaiter<global::Client.Auth.Session.IGameSession> WaitForOpen();
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Unit.Unit> Logout();
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Service.LinkFailure, global::Framework.Core.Unit.Unit>> LinkKefirId(string jwt);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Service.AuthFailure, string>> GetForwardToken();
        global::Framework.Async.Awaiter.IAwaiter<bool> InvalidateToken();
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Service.AuthFailure, string>> GetLinkedKefirId();
    }
}
