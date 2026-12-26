// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ButtonView
using System;
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class ButtonView : MonoBehaviour
    {
        [SerializeField]
        private GameObject _notifyGO;
        [SerializeField]
        private CustomText _notifyCount;
        [SerializeField]
        private Button _button;
        [SerializeField]
        private StateGroup _state;
        [SerializeField]
        private CustomText _buttonLabel;
        [SerializeField]
        private string _openTerm;
        [SerializeField]
        private string _backTerm;

        // PORTED_RVA: 0x52dbb2c
        // PORTED_RVA: 0x52dc0a0
        public event Action<ButtonView> Clicked;

        // PORTED_RVA: 0x52db8c4
        public void SetState(int state)
        {
            _state.State = state;
            if (state == 0 || state == 1)
            {
                _buttonLabel.text = LocalizationManager.GetTranslation(_openTerm);
            }
            else if (state == 2 || state == 3)
            {
                _buttonLabel.text = LocalizationManager.GetTranslation(_backTerm);
            }
        }

        // PORTED_RVA: 0x52dbac8
        public void ShowNotify(int count)
        {
            _notifyGO.SetSafeActive(true);
            _notifyCount.text = count.ToString();
        }

        // PORTED_RVA: 0x52dbb1c
        public void HideNotify()
        {
            _notifyGO.SetSafeActive(false);
        }

        // PORTED_RVA: 0x52dc1a8
        private void OnButtonClicked()
        {
            Clicked?.Invoke(this);
        }

        // PORTED_RVA: 0x52dc1c8
        private void OnEnable()
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        // PORTED_RVA: 0x52dc258
        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        // PORTED_RVA: 0x52dc2e8
        public ButtonView()
        {
        }
    }
}
