// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ShowMessageNotifyTwoButtonsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Framework.Legacy.Core.Awaiter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class ShowMessageNotifyTwoButtonsDialog : ModalDialogController
    {
        [SerializeField]
        private CustomText _headerText;

        [SerializeField]
        private CustomText _descriptionText;

        [SerializeField]
        private CustomText _leftButtonText;

        [SerializeField]
        private CustomText _rightButtonText;

        [SerializeField]
        private Button _leftButton;

        [SerializeField]
        private Button _rightButton;

        private Action _leftButtonCallback;
        private Action _rightButtonCallback;

        // PORTED_RVA: 0x4f1979c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4f197a4
        public void Setup(string header, string description, string leftButtonText, string rightButtonText, Action leftButtonCallback, Action rightButtonCallback)
        {
            _headerText.SetText(header);
            _descriptionText.SetText(description);
            _leftButtonText.SetText(leftButtonText);
            _rightButtonText.SetText(rightButtonText);
            _leftButtonCallback = leftButtonCallback;
            _rightButtonCallback = rightButtonCallback;
            Detach();
            Attach();
        }

        // PORTED_RVA: 0x4f1989c
        private void Attach()
        {
            _leftButton.onClick.AddListener(OnLeftButtonClicked);
            _rightButton.onClick.AddListener(OnRightButtonClicked);
        }

        // PORTED_RVA: 0x4f19984
        private void OnLeftButtonClicked()
        {
            _leftButtonCallback?.Invoke();
            Hide();
        }

        // PORTED_RVA: 0x4f199b4
        private void OnRightButtonClicked()
        {
            _rightButtonCallback?.Invoke();
            Hide();
        }

        // PORTED_RVA: 0x4f199e4
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f199ec
        protected override IAwaiter<(bool, object)> GetResult()
        {
            var result = new Awaiter<(bool, object)>();
            result.Complete((true, null));
            return result;
        }

        // PORTED_RVA: 0x4f1985c
        private void Detach()
        {
            _leftButton.onClick.RemoveAllListeners();
            _rightButton.onClick.RemoveAllListeners();
        }

        // PORTED_RVA: 0x4f19a80
        protected override void OnDispose()
        {
            base.OnDispose();
            Detach();
        }

        // PORTED_RVA: 0x4f19a9c
        public ShowMessageNotifyTwoButtonsDialog()
        {
        }
    }
}
