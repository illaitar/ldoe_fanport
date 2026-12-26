// PORTED_CLASS: Assets.ThirdParty.NetworkStatistic.NetworkStatisticDialog
using LdoeClient.Controllers.Time;
using LdoeClient.Network;
using UnityEngine;

namespace Assets.ThirdParty.NetworkStatistic
{
    public class NetworkStatisticDialog : MonoBehaviour
    {
        [SerializeField]
        private SystemStatisticView _systemStatisticView;
        [SerializeField]
        private NetworkStatisticView _userNetworkStatisticView;
        [SerializeField]
        private NetworkStatisticView _battleNetworkStatisticView;

        // PORTED_RVA: 0x9592360
        public void SetTimeController(TimeController timeController)
        {
            _systemStatisticView.SetTimeController(timeController);
        }

        // PORTED_RVA: 0x9592378
        public void SetWrapper(IUdpWrapper userWrapper, IUdpWrapper battleWrapper)
        {
            _systemStatisticView.SetWrapper(battleWrapper);
            _userNetworkStatisticView.SetWrapper(userWrapper);
            _battleNetworkStatisticView.SetWrapper(battleWrapper);
        }

        // PORTED_RVA: 0x95923d4
        public void ActivateUser()
        {
            _userNetworkStatisticView.Activate();
        }

        // PORTED_RVA: 0x9592430
        public void ActivateBattle()
        {
            _systemStatisticView.Activate();
            _battleNetworkStatisticView.Activate();
        }

        // PORTED_RVA: 0x9592474
        public void DeactivateUser()
        {
            _userNetworkStatisticView.Deactivate();
        }

        // PORTED_RVA: 0x959262c
        public void DeactivateBattle()
        {
            _systemStatisticView.Deactivate();
            _battleNetworkStatisticView.Deactivate();
        }

        // PORTED_RVA: 0x9592670
        public NetworkStatisticDialog()
        {
        }
    }
}
