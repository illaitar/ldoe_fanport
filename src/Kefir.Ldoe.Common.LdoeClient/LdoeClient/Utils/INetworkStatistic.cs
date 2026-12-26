// PORTED_CLASS: LdoeClient.Utils.INetworkStatistic
namespace LdoeClient.Utils
{
    public interface INetworkStatistic
    {
        bool Check();
        void SetActive(bool active);
        void SetLatency(int latency, float packetLoss, int mtu);
        void SetRealCluster(string clusterId);
        void SetExpectedCluster(string clusterId, bool defaultCluster);
        int GetForcedCluster();
        void Clear();
        NetworkStatisticParam GetParam();
        float GetPacketLoss();
        string Cluster();
        int GetPercentile(double level);
    }
}
