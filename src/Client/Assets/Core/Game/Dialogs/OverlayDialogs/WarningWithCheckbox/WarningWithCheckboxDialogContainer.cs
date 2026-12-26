// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox.WarningWithCheckboxDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox
{
    public sealed class WarningWithCheckboxDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private CustomText _title;

        [SerializeField]
        private CustomText _description;

        [SerializeField]
        private Button _checkboxButton;

        [SerializeField]
        private GameObject _checkboxOnIcon;

        [SerializeField]
        private CustomText _checkboxLabel;

        [SerializeField]
        private CustomText _okButtonLabel;

        // PORTED_RVA: 0x4f27ba4
        public Button CheckboxButton => _checkboxButton;

        // PORTED_RVA: 0x4f27b34
        public bool IsCheckboxActive => _checkboxOnIcon.activeSelf;

        // PORTED_RVA: 0x4f27100
        public void SetTitle(string term)
        {
            _title.text = LocalizationManager.GetTermTranslation(term, true);
        }

        // PORTED_RVA: 0x4f271a4
        public void SetDescription(string term)
        {
            _description.text = LocalizationManager.GetTermTranslation(term, true);
        }

        // PORTED_RVA: 0x4f27248
        public void SetCheckboxLabel(string term)
        {
            _checkboxLabel.text = LocalizationManager.GetTermTranslation(term, true);
        }

        // PORTED_RVA: 0x4f272ec
        public void SetOkButtonLabel(string term)
        {
            _okButtonLabel.text = LocalizationManager.GetTermTranslation(term, true);
        }

        // PORTED_RVA: 0x4f27710
        public void ToggleCheckboxActive()
        {
            _checkboxOnIcon.SetActive(!_checkboxOnIcon.activeSelf);
        }

        // PORTED_RVA: 0x4f27bac
        public WarningWithCheckboxDialogContainer()
        {
        }
    }
}
