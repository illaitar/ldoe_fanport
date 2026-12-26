// PORTED_CLASS: LdoeClient.Network.IHttpHost
namespace LdoeClient.Network
{
    public interface IHttpHost
    {
        event global::System.Action<string, global::Framework.Legacy.Core.Value.IValue> RegisterCompleted;
        event global::System.Action<string, int, string> ChannelCompleted;
        event global::System.Action<string> Closed;
        void Generate();
        void Channel(string uid, global::Framework.Legacy.Core.Value.IValue auth);
    }
}
