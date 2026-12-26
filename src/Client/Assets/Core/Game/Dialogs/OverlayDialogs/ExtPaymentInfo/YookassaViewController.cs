// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ExtPaymentInfo.YookassaViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Manager.Payments.Yokassa;
using Assets.Core.Models.Dialogs;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ExtPaymentInfo
{
    public class YookassaViewController : IViewController
    {
        private readonly ExtPaymentInfoDialogContainer _container;
        private readonly OverlayDialogDescription _dialogViewDescription;
        private readonly YookassaEmail _yookassaEmail;
        private readonly string _licenseUrl;
        private readonly string _emailPrivacyPolicyUrl;

        // PORTED_RVA: 0x4f8cd4c
        public YookassaViewController(GameManager manager, ExtPaymentInfoDialogContainer container, OverlayDialogDescription dialogViewDescription)
        {
            _container = container;
            _dialogViewDescription = dialogViewDescription;
            _licenseUrl = dialogViewDescription.Params.GetString("yookassa_license_url", string.Empty);
            _emailPrivacyPolicyUrl = dialogViewDescription.Params.GetString("yookassa_email_privacy_policy_url", string.Empty);
            _yookassaEmail = manager.Player.TempModelsCollection.Get<YookassaEmail>(YookassaEmail.Id);
            UpdateTitles();
        }

        // PORTED_RVA: 0x4f8d864
        public void OnShow()
        {
            _container.EmailInput.text = _yookassaEmail.GetEmail();
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x4f8dbd4
        public void OnHide()
        {
            _yookassaEmail.ResetTempEmail();
            Detach();
        }

        // PORTED_RVA: 0x4f8da04
        private void Attach()
        {
            _container.LicenseButton.onClick.AddListener(OnLicenseButtonClicked);
            _container.EmailInput.onValueChanged.AddListener(OnEmailInputChanged);
            _container.SaveEmailButton.onClick.AddListener(OnSaveEmailButtonClicked);
            _container.EmailPrivacyPolicyButton.onClick.AddListener(OnEmailPrivacyPolicyButtonClicked);
        }

        // PORTED_RVA: 0x4f8dbfc
        private void Detach()
        {
            _container.LicenseButton.onClick.RemoveListener(OnLicenseButtonClicked);
            _container.EmailInput.onValueChanged.RemoveListener(OnEmailInputChanged);
            _container.SaveEmailButton.onClick.RemoveListener(OnSaveEmailButtonClicked);
            _container.EmailPrivacyPolicyButton.onClick.RemoveListener(OnEmailPrivacyPolicyButtonClicked);
        }

        // PORTED_RVA: 0x4f8d5e0
        private void UpdateTitles()
        {
            _container.TitleText.Term = _dialogViewDescription.Params.GetString("title_text_term", string.Empty);
            _container.ContentText.Term = _dialogViewDescription.Params.GetString("yookassa_content_text_term", string.Empty);
            _container.LicenseButtonText.SetText(LocalizationManager.GetTermTranslation(_dialogViewDescription.Params.GetString("yookassa_button_text_term", string.Empty)));
            _container.EmailErrorText.Term = _dialogViewDescription.Params.GetString("yookassa_email_error_term", string.Empty);
            _container.EmailPrivacyPolicyText.Term = _dialogViewDescription.Params.GetString("yookassa_email_privacy_policy_text_term", string.Empty);
            _container.SaveEmailButtonText.SetTerm(_dialogViewDescription.Params.GetString("save_email_text_term", string.Empty));
        }

        // PORTED_RVA: 0x4f8d8bc
        private void UpdateView()
        {
            bool isRequired = _yookassaEmail.IsRequired();
            bool isEditing = _yookassaEmail.IsEditing;
            bool isEmailValid = _yookassaEmail.CheckEmailFormat(_yookassaEmail.GetEmail());
            if (!isEditing && (!isRequired || isEmailValid))
            {
                _container.ShowEmailNeutral();
                _container.SaveEmailButton.interactable = false;
                return;
            }

            bool isTempValid = _yookassaEmail.CheckEmailFormat(_yookassaEmail.GetTempEmail());
            if (isEditing && isTempValid)
            {
                _container.EmailBeingEditedAndCorrect();
                _container.SaveEmailButton.interactable = true;
            }
            else if (isEditing || (isRequired && !isTempValid))
            {
                _container.EmailBeingEditedAndIncorrect();
                _container.SaveEmailButton.interactable = false;
            }
        }

        // PORTED_RVA: 0x4f8ddcc
        private void OnLicenseButtonClicked()
        {
            Application.OpenURL(_licenseUrl);
        }

        // PORTED_RVA: 0x4f8de28
        private void OnSaveEmailButtonClicked()
        {
            _yookassaEmail.SaveEmail(_yookassaEmail.GetTempEmail());
            UpdateView();
        }

        // PORTED_RVA: 0x4f8de54
        private void OnEmailPrivacyPolicyButtonClicked()
        {
            Application.OpenURL(_emailPrivacyPolicyUrl);
        }

        // PORTED_RVA: 0x4f8deb0
        private void OnEmailInputChanged(string value)
        {
            _yookassaEmail.SetTempEmail(value);
            UpdateView();
        }

        // PORTED_RVA: 0x4f8ded8
        public void Dispose()
        {
            _yookassaEmail.ResetTempEmail();
            Detach();
        }
    }
}
