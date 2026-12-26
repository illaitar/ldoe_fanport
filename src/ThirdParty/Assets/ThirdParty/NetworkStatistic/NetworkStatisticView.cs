// PORTED_CLASS: Assets.ThirdParty.NetworkStatistic.NetworkStatisticView
using System.Collections;
using Extensions;
using LdoeClient.Network;
using LdoeClient.Utils;
using TMPro;
using UnityEngine;

namespace Assets.ThirdParty.NetworkStatistic
{
    public class NetworkStatisticView : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private TextMeshProUGUI line0;
        [SerializeField]
        private TextMeshProUGUI line1;
        [SerializeField]
        private TextMeshProUGUI line2;
        [SerializeField]
        private TextMeshProUGUI line3;
        [SerializeField]
        private TextMeshProUGUI line4;
        [SerializeField]
        private TextMeshProUGUI line5;
        [SerializeField]
        private TextMeshProUGUI line6;
        [SerializeField]
        private TextMeshProUGUI line7;
        [SerializeField]
        private TextMeshProUGUI line8;
        [SerializeField]
        private TextMeshProUGUI line9;
        private IUdpWrapper _wrapper;
        private bool _isActive;

        // PORTED_RVA: 0x9592678
        public void SetWrapper(IUdpWrapper wrapper)
        {
            _wrapper = wrapper;
        }

        // PORTED_RVA: 0x9592680
        // PORTED_RVA: 0x95926fc
        // PORTED_RVA: 0x9592738
        // PORTED_RVA: 0x959273c
        // PORTED_RVA: 0x9592eb8
        // PORTED_RVA: 0x9592ec0
        // PORTED_RVA: 0x9592ef8
        private IEnumerator UpdateNetwork(float showTime)
        {
            while (_isActive)
            {
                if (_wrapper.ConnectState == NetworkClientConnectState.Connected && _wrapper.Statistic != null)
                {
                    SetActive(true);
                    NetworkStatisticParam param = _wrapper.Statistic.GetParam();
                    line0.text = "Cluster: " + param.ClusterId;
                    line1.text = "Ping: " + param.Ping;
                    line2.text = "Bytes send: " + param.IngoingTraffic;
                    line3.text = "Bytes send per minute: " + param.AverageIngoingTraffic;
                    line4.text = "Bytes receive: " + param.OutgoingTraffic;
                    line5.text = "Bytes receive per minute: " + param.AverageOutgoingTraffic;
                    line6.text = "Packet lost: " + (param.PacketLost * 100.0).ToString("0.00") + "% enet: " + param.EnetPacketLost.ToString("0.00") + "%";
                    line7.text = "Packet lost per minute: " + (param.AveragePacketLost * 100.0).ToString("0.00") + "%";
                    line8.text = "Jitter: " + param.Jitter.ToString("0.00");
                    line9.text = "Mtu: " + param.Mtu;
                }
                else
                {
                    SetActive(false);
                }

                yield return new WaitForSeconds(showTime);
            }
        }

        // PORTED_RVA: 0x9592724
        private void SetActive(bool active)
        {
            _root.SetSafeActive(active);
        }

        // PORTED_RVA: 0x95923e8
        public void Activate()
        {
            SetActive(true);
            _isActive = true;
            StartCoroutine(UpdateNetwork(1f));
        }

        // PORTED_RVA: 0x9592488
        public void Deactivate()
        {
            if (_wrapper.Statistic != null)
            {
                _wrapper.Statistic.Clear();
            }

            _isActive = false;
            StopAllCoroutines();
            SetActive(false);
        }

        // PORTED_RVA: 0x9592730
        public NetworkStatisticView()
        {
        }
    }
}
