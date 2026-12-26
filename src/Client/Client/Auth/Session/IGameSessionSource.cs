// PORTED_CLASS: Client.Auth.Session.IGameSessionSource
namespace Client.Auth.Session
{
    public interface IGameSessionSource
    {
        event global::System.Action<global::Client.Auth.Session.IGameSession> SessionOpened;
        event global::System.Action<global::Client.Auth.Session.IGameSession> SessionClosed;
        event global::System.Action IdentityCleared;
        string UidSocket { get; }
        global::Client.Auth.Session.IGameSession CurrentSession { get; }
    }
}
