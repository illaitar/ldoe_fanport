// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog.CurrencyLimitWarningDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog
{
    public sealed class CurrencyLimitWarningDialogContainer : MonoBehaviour
    {
        private enum CheckboxVisibleState
        {
            Visible = 0,
            Hidden = 1,
        }

        [SerializeField]
        private CustomText _title;

        [SerializeField]
        private Canvas _canvas;

        [SerializeField]
        private CustomText _lostResourceLabel;

        [SerializeField]
        private CustomText _lostResourceDescription;

        [SerializeField]
        private RewardCell _lostResourceRewardCell;

        [SerializeField]
        private StateElementBase _checkboxVisibleState;

        [SerializeField]
        private Button _checkboxButton;

        [SerializeField]
        private GameObject _checkboxOnIcon;

        [SerializeField]
        private CustomText _checkboxLabel;

        // PORTED_RVA: 0x4fa3018
        public RewardCell LostResourceRewardCell => _lostResourceRewardCell;

        // PORTED_RVA: 0x4fa3020
        public Button CheckboxButton => _checkboxButton;

        // PORTED_RVA: 0x4fa2fa8
        public bool IsCheckboxActive => _checkboxOnIcon.activeSelf;

        // PORTED_RVA: 0x4fa26f0
        public void SetTitle(string term)
        {
            _title.text = LocalizationManager.GetTermTranslation(term, true);
        }

        // PORTED_RVA: 0x4fa2794
        public void SetSortingOrder(int order)
        {
            _canvas.overrideSorting = true;
            _canvas.sortingOrder = order;
        }

        // PORTED_RVA: 0x4fa27d8
        public void SetLostResource((string, double) label, (string, string) description)
        {
            _lostResourceLabel.text = string.Format(
                LocalizationManager.GetTermTranslation(label.Item1, true),
                label.Item2);
            _lostResourceDescription.text = string.Format(
                LocalizationManager.GetTermTranslation(description.Item1, true),
                LocalizationManager.GetTermTranslation(description.Item2, true));
        }

        // PORTED_RVA: 0x4fa293c
        public void SetCheckboxVisible(bool isVisible)
        {
            _checkboxVisibleState.State = (int)(isVisible ? CheckboxVisibleState.Visible : CheckboxVisibleState.Hidden);
        }

        // PORTED_RVA: 0x4fa2960
        public void SetCheckboxLabel(string term)
        {
            _checkboxLabel.text = LocalizationManager.GetTermTranslation(term, true);
        }

        // PORTED_RVA: 0x4fa2b64
        public void ToggleCheckboxActive()
        {
            _checkboxOnIcon.SetActive(!_checkboxOnIcon.activeSelf);
        }

        // PORTED_RVA: 0x4fa3028
        public CurrencyLimitWarningDialogContainer()
        {
        }
    }
}
