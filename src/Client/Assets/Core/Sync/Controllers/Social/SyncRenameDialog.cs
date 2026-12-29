// PORTED_CLASS: Assets.Core.Sync.Controllers.Social.SyncRenameDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs;
using Assets.Core.Sync.Utils;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Value;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Sync.Controllers.Social
{
    public class SyncRenameDialog : ModalDialogController
    {
        [Space]
        [SerializeField]
        private CustomText _captionText;
        [SerializeField]
        private CustomText _descriptionText;
        [SerializeField]
        private Button _cancelButton;
        [SerializeField]
        private TmpInputFieldSync _inputField;
        [Space]
        [SerializeField]
        private CustomText _statusField;
        [SerializeField]
        private Image _searchRound;
        [SerializeField]
        private Color _neytralColor;
        [SerializeField]
        private Color _errorColor;
        private TMP_FontAsset _inputTextFont;

        public event Action<string> Confirmed;
        public event Action Canceled;

        private bool CheckName
        {
            get
            {
                string raw = _inputField != null ? (_inputField.text ?? string.Empty).Trim() : string.Empty;
                if (raw.Length < 2 || raw.Length > 16) return false;
                for (int i = 0; i < raw.Length; i++)
                {
                    char c = raw[i];
                    if (!(char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == ' '))
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        private bool CheckBadName => false;

        private bool IsKeyboardFinished => true;

        protected override void OnInit()
        {
            if (_cancelButton != null)
            {
                _cancelButton.onClick.AddListener(OnCloseClick);
            }
            if (_inputField != null)
            {
                _inputField.onValidateInput = OnValidateInput;
                _inputField.onValueChanged.AddListener(OnNameChanged);
                _inputField.onSubmit.AddListener(OnNameSubmited);
            }
        }

        private void OnCloseClick()
        {
            _manager?.SoundManager?.PlaySound("sounds_interface_main_click");
            Cancel();
        }

        protected override void OnConfirmButtonClick()
        {
            if (_manager == null) _manager = global::Assets.Core.Manager.GameManager.Instance;
            string raw = _inputField != null ? (_inputField.text ?? string.Empty).Trim() : string.Empty;
            if (!CheckName)
            {
                SetStatus("Имя: 2–16 символов (буквы, цифры, _ -)", _errorColor, false);
                return;
            }

            string finalName = _inputTextFont != null ? TextHelper.CorrectName(_inputTextFont, raw) : raw;
            if (string.IsNullOrWhiteSpace(finalName))
            {
                finalName = raw;
            }

            if (_manager?.Player != null)
            {
                _manager.Player.SetPlayerName(finalName);
            }

            SetStatus(string.Empty, _neytralColor, false);
            Confirmed?.Invoke(finalName);
            base.OnConfirmButtonClick();
        }

        private void OnRegisterNameAck(string tagName, IValue value)
        {
            if (_manager?.Player != null && !string.IsNullOrEmpty(tagName))
            {
                _manager.Player.SetPlayerName(tagName);
            }
            Confirmed?.Invoke(tagName);
            base.OnConfirmButtonClick();
        }

        private void OnRegisterNameFailed(IValue value)
        {
            SetStatus("Не удалось сохранить имя", _errorColor, false);
            UpdateAddButton();
        }

        private void OnNameSubmited(string arg)
        {
            UpdateAddButton();
        }

        private void OnNameChanged(string arg)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                SetStatus(string.Empty, _neytralColor, false);
            }
            else if (!CheckName)
            {
                SetStatus("Имя: 2–16 символов (буквы, цифры, _ -)", _errorColor, false);
            }
            else
            {
                SetStatus(string.Empty, _neytralColor, false);
            }
            UpdateAddButton();
        }

        private void UpdateAddButton()
        {
            if (ConfirmButton != null)
            {
                ConfirmButton.interactable = CheckName;
            }
        }

        protected override void OnShow()
        {
            if (_manager == null) _manager = global::Assets.Core.Manager.GameManager.Instance;
            base.OnShow();
            if (_inputField != null)
            {
                _inputTextFont = _inputField.textComponent != null ? _inputField.textComponent.font : null;
                _inputField.characterLimit = 16;
                string curName = _manager?.Player?.Name ?? string.Empty;
                _inputField.text = curName;
            }
            SetStatus(string.Empty, _neytralColor, false);
            UpdateAddButton();
        }

        private void SetStatus(string status, Color color, bool isWaiting)
        {
            if (_statusField != null)
            {
                _statusField.text = status ?? string.Empty;
                _statusField.color = color;
                _statusField.gameObject.SetActive(!string.IsNullOrEmpty(status));
            }
            if (_searchRound != null)
            {
                _searchRound.gameObject.SetActive(isWaiting);
            }
        }

        protected override void OnHide()
        {
            base.OnHide();
            if (_inputField != null)
            {
                _inputField.DeactivateInputField();
            }
            SetStatus(string.Empty, _neytralColor, false);
        }

        protected override void OnNativeReturn()
        {
            Cancel();
        }

        private char OnValidateInput(string text, int charIndex, char addedChar)
        {
            if (char.IsControl(addedChar)) return '\0';
            if (!(char.IsLetterOrDigit(addedChar) || addedChar == '_' || addedChar == '-' || addedChar == ' '))
            {
                return '\0';
            }
            return addedChar;
        }

        private void Cancel()
        {
            Canceled?.Invoke();
            base.OnBackgroundButtonClick();
        }

        public override void Dispose()
        {
            Confirmed = null;
            Canceled = null;
            if (_cancelButton != null)
            {
                _cancelButton.onClick.RemoveListener(OnCloseClick);
            }
            if (_inputField != null)
            {
                _inputField.onValidateInput = null;
                _inputField.onValueChanged.RemoveListener(OnNameChanged);
                _inputField.onSubmit.RemoveListener(OnNameSubmited);
            }
            base.Dispose();
        }

        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        public SyncRenameDialog()
        {
        }
    }
}
