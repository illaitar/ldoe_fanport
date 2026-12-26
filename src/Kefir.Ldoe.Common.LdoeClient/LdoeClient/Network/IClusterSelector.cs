// PORTED_CLASS: LdoeClient.Network.IClusterSelector
namespace LdoeClient.Network
{
    public interface IClusterSelector
    {
        int Ping { get; }
        void GetCluster(global::System.Action<string> callback);
    }
}
