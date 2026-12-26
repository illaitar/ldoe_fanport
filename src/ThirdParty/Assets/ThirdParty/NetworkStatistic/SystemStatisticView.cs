// PORTED_CLASS: Assets.ThirdParty.NetworkStatistic.SystemStatisticView
using Extensions;
using LdoeClient.Controllers.Time;
using LdoeClient.Network;
using TMPro;
using UnityEngine;

namespace Assets.ThirdParty.NetworkStatistic
{
    public class SystemStatisticView : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private TextMeshProUGUI line0;
        private TimeController _timeController;
        private float _counter;
        private IUdpWrapper _battleWrapper;

        // PORTED_RVA: 0x9592f00
        public void SetWrapper(IUdpWrapper battleWrapper)
        {
            _battleWrapper = battleWrapper;
        }

        // PORTED_RVA: 0x9592f08
        public void SetTimeController(TimeController timeController)
        {
            _timeController = timeController;
        }

        // PORTED_RVA: 0x9592f10
        private void Update()
        {
            _counter += Time.deltaTime;
            if (_counter > 1f)
            {
                if (_timeController != null && _battleWrapper != null)
                {
                    string text = _battleWrapper.IsAuthenticated ? _timeController.InterpolationTime.ToString() : "-";
                    line0.text = "InterpolationTime: " + text;
                }

                _counter = 0f;
            }
        }

        // PORTED_RVA: 0x959307c
        private void SetActive(bool active)
        {
            _root.SetSafeActive(active);
        }

        // PORTED_RVA: 0x9592464
        public void Activate()
        {
            SetActive(true);
        }

        // PORTED_RVA: 0x9592660
        public void Deactivate()
        {
            SetActive(false);
        }

        // PORTED_RVA: 0x9593088
        public SystemStatisticView()
        {
        }
    }
}
