// PORTED_CLASS: Client.Auth.Session.IGameSession
namespace Client.Auth.Session
{
    public interface IGameSession
    {
        event global::System.Action<global::Client.Auth.Session.PlayerIdentity> IdentityChanged;
        global::Client.Auth.Session.PlayerIdentity Identity { get; }
        bool IsActive { get; }
        global::Client.Auth.Session.SessionOpening Opening { get; }
        global::Client.Auth.Session.SessionClosure Closure { get; }
        string AuthToken { get; }
    }
}
