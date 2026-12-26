// PORTED_CLASS: Models.Extensions.NetworkExtensions
namespace Models.Extensions
{
    public static class NetworkExtensions
    {
        // PORTED_RVA: 0x8c14064
        public static bool IsRetriableError(string error)
        {
            return IsNetworkError(error) || error == "load_error" || error == "busy" || error == "<busy>" || error == "terminate";
        }

        // PORTED_RVA: 0x8c14144
        private static bool IsNetworkError(string error)
        {
            return error == "timeout" || error == "disconnect" || error == "not_connected";
        }
    }
}
