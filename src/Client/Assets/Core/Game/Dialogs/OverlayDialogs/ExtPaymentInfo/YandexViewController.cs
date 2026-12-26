// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ExtPaymentInfo.YandexViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Dialogs;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ExtPaymentInfo
{
    public class YandexViewController : IViewController
    {
        private readonly ExtPaymentInfoDialogContainer _container;
        private readonly OverlayDialogDescription _dialogViewDescription;
        private readonly string _licenseUrl;

        // PORTED_RVA: 0x4f8cea0
        public YandexViewController(ExtPaymentInfoDialogContainer container, OverlayDialogDescription dialogViewDescription)
        {
            _container = container;
            _dialogViewDescription = dialogViewDescription;
            _licenseUrl = dialogViewDescription.Params.GetString("yandex_license_url", string.Empty);
            UpdateTitles();
        }

        // PORTED_RVA: 0x4f8d408
        public void OnShow()
        {
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x4f8d4e4
        public void OnHide()
        {
            Detach();
        }

        // PORTED_RVA: 0x4f8d44c
        private void Attach()
        {
            _container.LicenseButton.onClick.AddListener(OnLicenseButtonClicked);
        }

        // PORTED_RVA: 0x4f8d4e8
        private void Detach()
        {
            _container.LicenseButton.onClick.RemoveListener(OnLicenseButtonClicked);
        }

        // PORTED_RVA: 0x4f8d27c
        private void UpdateTitles()
        {
            _container.TitleText.Term = _dialogViewDescription.Params.GetString("title_text_term", string.Empty);
            _container.ContentText.Term = _dialogViewDescription.Params.GetString("yandex_content_text_term", string.Empty);
            _container.LicenseButtonText.text = LocalizationManager.GetTermTranslation(_dialogViewDescription.Params.GetString("yandex_button_text_term", string.Empty));
        }

        // PORTED_RVA: 0x4f8d420
        private void UpdateView()
        {
            _container.HideEmail();
        }

        // PORTED_RVA: 0x4f8d580
        private void OnLicenseButtonClicked()
        {
            Application.OpenURL(_licenseUrl);
        }

        // PORTED_RVA: 0x4f8d5dc
        public void Dispose()
        {
            Detach();
        }
    }
}
