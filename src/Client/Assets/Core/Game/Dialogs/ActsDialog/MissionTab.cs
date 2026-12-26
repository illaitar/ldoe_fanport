// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.MissionTab
using System;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Game.UI.State;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class MissionTab : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private GameObject _notifyGO;
        [SerializeField]
        private Button _button;
        [SerializeField]
        private StateGroup _state;
        [SerializeField]
        private CustomText _buttonLabel;
        private MissionDescription _attachedMission;

        // PORTED_RVA: 0x52de4b0
        // PORTED_RVA: 0x52de560
        public event Action<MissionDescription> Clicked;

        // PORTED_RVA: 0x52de610
        public void Show(int number, string missionText, bool isCurrentMission, MissionDescription missionDescription, int state, bool notify = false)
        {
            _root.SetSafeActive(true);
            _notifyGO.SetSafeActive(notify);
            _buttonLabel.text = isCurrentMission ? missionText : number.ToString();
            _attachedMission = missionDescription;
            _state.State = state;
        }

        // PORTED_RVA: 0x52de6c8
        public void Hide()
        {
            _root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x52de6d8
        private void OnEnable()
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        // PORTED_RVA: 0x52de768
        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        // PORTED_RVA: 0x52de7f8
        private void OnButtonClicked()
        {
            Clicked?.Invoke(_attachedMission);
        }

        // PORTED_RVA: 0x52de818
        public MissionTab()
        {
        }
    }
}
