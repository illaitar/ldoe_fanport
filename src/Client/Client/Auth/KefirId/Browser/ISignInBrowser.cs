// PORTED_CLASS: Client.Auth.KefirId.Browser.ISignInBrowser
namespace Client.Auth.KefirId.Browser
{
    public interface ISignInBrowser
    {
        event global::System.Action<string> DeepLinkReceived;
        event global::System.Action<bool> FocusChanged;
        void Open(string url);
    }
}
