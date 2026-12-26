// PORTED_CLASS: Assets.Core.Game.Dialogs.Inbox.InboxSearchView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Inbox
{
    public class InboxSearchView : MonoBehaviour
    {
        [SerializeField]
        private TMP_InputField _inputField;
        [SerializeField]
        private Button _clearButton;
        [SerializeField]
        private StateElementBase _searchButtonState;
        private TMP_FontAsset _inputFont;

        // PORTED_RVA: 0x4ff8a94
        // PORTED_RVA: 0x4ff9288
        public event Action Selected;

        // PORTED_RVA: 0x4ff8b44
        // PORTED_RVA: 0x4ff9324
        public event Action Deselected;

        // PORTED_RVA: 0x4ff8be0
        // PORTED_RVA: 0x4ff93c0
        public event Action<string> SearchTextChanged;

        // PORTED_RVA: 0x4ff883c
        public void Attach()
        {
            _inputField.richText = false;
            _inputFont = _inputField.textComponent.font;
            _inputField.onValidateInput = OnValidateInput;
            _inputField.text = string.Empty;
            UpdateButtonState();
            _inputField.onSelect.AddListener(OnSelected);
            _inputField.onValueChanged.AddListener(OnValueChanged);
            _inputField.onDeselect.AddListener(OnDeselected);
            _clearButton.onClick.AddListener(OnClearClicked);
        }

        // PORTED_RVA: 0x4ff9470
        public void Detach()
        {
            _inputField.onValidateInput = null;
            _inputField.onSelect.RemoveListener(OnSelected);
            _inputField.onValueChanged.RemoveListener(OnValueChanged);
            _inputField.onDeselect.RemoveListener(OnDeselected);
            _clearButton.onClick.RemoveListener(OnClearClicked);
        }

        // PORTED_RVA: 0x4ff976c
        private void UpdateButtonState()
        {
            _searchButtonState.State = string.IsNullOrEmpty(_inputField.text) ? 0 : 1;
        }

        // PORTED_RVA: 0x4ff97ac
        private char OnValidateInput(string text, int charIndex, char addedChar)
        {
            return TextHelper.CorrectChar(_inputFont, addedChar, true);
        }

        // PORTED_RVA: 0x4ff9818
        private void OnSelected(string text)
        {
            Selected?.Invoke();
        }

        // PORTED_RVA: 0x4ff9834
        private void OnValueChanged(string text)
        {
            UpdateButtonState();
            SearchTextChanged?.Invoke(text);
        }

        // PORTED_RVA: 0x4ff9878
        private void OnDeselected(string text)
        {
            Deselected?.Invoke();
        }

        // PORTED_RVA: 0x4ff9894
        private void OnClearClicked()
        {
            _inputField.text = string.Empty;
        }

        // PORTED_RVA: 0x4ff98c0
        public InboxSearchView()
        {
        }
    }
}
