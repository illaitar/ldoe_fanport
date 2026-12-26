// PORTED_CLASS: LdoeClient.Network.RequestUtils
namespace LdoeClient.Network
{
    public static class RequestUtils
    {
        // PORTED_RVA: 0x89421e4
        public static bool IsNetworkError(string error)
        {
            return error == "timeout" || error == "disconnect" || error == "not_connected";
        }
    }
}
