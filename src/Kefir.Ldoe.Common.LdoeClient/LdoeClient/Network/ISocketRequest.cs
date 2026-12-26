// PORTED_CLASS: LdoeClient.Network.ISocketRequest
namespace LdoeClient.Network
{
    public interface ISocketRequest
    {
        global::Framework.Legacy.Core.Message.Message Message { get; }
        global::Framework.Legacy.Core.Callbacks.ICallbacks Callbacks { get; }
        bool CheckFail(string uid);
        void Load();
        bool CheckLoaded(double deltaTime);
        void CallFinish();
    }
}
