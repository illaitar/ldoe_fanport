// PORTED_CLASS: Assets.ThirdParty.NetworkStatistic.LocalNetworkStatistic
using System;
using Framework.Legacy.Udp.NetworkPeer;
using LdoeClient.Utils;

namespace Assets.ThirdParty.NetworkStatistic
{
    public class LocalNetworkStatistic : INetworkStatistic
    {
        // PORTED_RVA: 0x9591178
        public LocalNetworkStatistic()
        {
        }

        // PORTED_RVA: 0x9591180
        public void SetNetwork(INetworkPeer network)
        {
        }

        // PORTED_RVA: 0x9591184
        public void SetActive(bool active)
        {
        }

        // PORTED_RVA: 0x9591188
        public void SetLatency(int latency, float packetLoss, int mtu)
        {
        }

        // PORTED_RVA: 0x959118c
        public void SetLatency(int latency, float packetLoss)
        {
        }

        // PORTED_RVA: 0x9591190
        public void SetRealCluster(string clusterId)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x95911c8
        public int GetForcedCluster()
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x9591200
        public void SetExpectedCluster(string clusterId, bool defaultCluster)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x9591238
        public void Clear()
        {
        }

        // PORTED_RVA: 0x959123c
        public NetworkStatisticParam GetParam()
        {
            return default(NetworkStatisticParam);
        }

        // PORTED_RVA: 0x9591250
        public float GetPacketLoss()
        {
            return 0f;
        }

        // PORTED_RVA: 0x9591258
        public string Cluster()
        {
            return "";
        }

        // PORTED_RVA: 0x9591298
        public void Update()
        {
        }

        // PORTED_RVA: 0x959129c
        public bool Check()
        {
            return false;
        }

        // PORTED_RVA: 0x95912a4
        public int GetLastPing()
        {
            return 0;
        }

        // PORTED_RVA: 0x95912ac
        public int GetPercentile(double level)
        {
            return 0;
        }
    }
}
