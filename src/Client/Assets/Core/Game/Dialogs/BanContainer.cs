// PORTED_CLASS: Assets.Core.Game.Dialogs.BanContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class BanContainer : MonoBehaviour
    {
        [SerializeField]
        private Localize _banReason;
        [SerializeField]
        private GameObject _uidLabel;
        [SerializeField]
        private Button _uidButton;
        [SerializeField]
        private Button _supportButton;
        [SerializeField]
        private Button _closeButton;
        [Space]
        [SerializeField]
        private StateGroup _timerState;
        [SerializeField]
        private CustomText _timer;

        // PORTED_RVA: 0x4d2195c
        public Button UIDButton => _uidButton;

        // PORTED_RVA: 0x4d21964
        public Button SupportButton => _supportButton;

        // PORTED_RVA: 0x4d2196c
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x4d21974
        public void SetBanReasonLabel(string banReasonTerm)
        {
            _banReason.SetTerm(banReasonTerm);
        }

        // PORTED_RVA: 0x4d2198c
        public void SetTimerState(int state)
        {
            _timerState.State = state;
        }

        // PORTED_RVA: 0x4d219a8
        public void SetTimeText(string text)
        {
            _timer.text = text;
        }

        // PORTED_RVA: 0x4d219c0
        public void SetActiveUIDLabel(bool isActive)
        {
            _uidLabel.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x4d219cc
        public BanContainer()
        {
        }
    }
}
