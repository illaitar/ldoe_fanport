// PORTED_CLASS: Assets.Core.Game.Dialogs.RenameDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Sync.Utils;
using Framework.Legacy.Core.Awaiter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs
{
    public class RenameDialogController : ModalDialogController
    {
        [Space]
        public Button CancelButton;
        [Space]
        public TmpInputFieldSync InputText;
        private TMP_FontAsset _inputTextFont;
        private IDisposable _inputBlock;
        private string _originName = "";

        private event Action<string> OnConfirm;

        // PORTED_RVA: 0x4d2f10c
        public void SetName(string newName)
        {
            InputText.text = newName;
            _originName = newName;
        }

        // PORTED_RVA: 0x4d2f148
        protected override void OnInit()
        {
            InputText.onValidateInput = OnValidateInput;
            InputText.Selected += OnInputSelected;
            InputText.Deselected += OnInputDeselected;
            CancelButton.onClick.AddListener(OnCloseClick);
        }

        // PORTED_RVA: 0x4d2f2e0
        private void OnInputSelected()
        {
            if (_inputBlock == null)
            {
                _inputBlock = _manager.InputController.BlockInput();
            }
        }

        // PORTED_RVA: 0x4d2f328
        private void OnInputDeselected()
        {
            _inputBlock?.Dispose();
            _inputBlock = null;
        }

        // PORTED_RVA: 0x4d2f3d4
        private void OnCloseClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            base.OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4d2f43c
        protected override void OnConfirmButtonClick()
        {
            string text = TextHelper.CorrectName(_inputTextFont, InputText.text);
            if (_originName != text && text != string.Empty)
            {
                OnConfirm?.Invoke(text);
            }
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4d2f518
        public void AddOnConfirm(Action<string> action)
        {
            OnConfirm += action;
        }

        // PORTED_RVA: 0x4d2f51c
        protected override void OnShow()
        {
            base.OnShow();
            _inputTextFont = InputText.textComponent.font;
        }

        // PORTED_RVA: 0x4d2f554
        protected override void OnHide()
        {
            base.OnHide();
            OnConfirm = null;
            InputText.DeactivateInputField();
            OnInputDeselected();
        }

        // PORTED_RVA: 0x4d2f5a4
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4d2f5b4
        private char OnValidateInput(string text, int charIndex, char addedChar)
        {
            return _inputTextFont.HasCharacter(addedChar, searchFallbacks: true) ? addedChar : '\0';
        }

        // PORTED_RVA: 0x4d2f624
        public override void Dispose()
        {
            OnConfirm = null;
            CancelButton.onClick.RemoveListener(OnCloseClick);
            InputText.onValidateInput = null;
            InputText.Selected -= OnInputSelected;
            InputText.Deselected -= OnInputDeselected;
            OnInputDeselected();
            base.Dispose();
        }

        // PORTED_RVA: 0x4d2f79c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d2f830
        public RenameDialogController()
        {
        }
    }
}
