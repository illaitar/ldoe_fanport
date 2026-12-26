// PORTED_CLASS: Assets.Core.Game.Dialogs.Auth.AccountSwitchConfirmDialogController
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using Models.Unit;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Auth
{
    public class AccountSwitchConfirmDialogController : ProtectedConfirmDialog
    {
        private const string TitleTerm = "ui_new_auth_confirm_window_title";
        private const string DescriptionTerm = "ui_new_auth_confirm_window_description";
        private const string CodePlaceholder = "{Code}";
        private const string NicknamePlaceholder = "{Nickname}";

        [Space]
        public CustomText DescriptionLabel;

        private string _nickname;
        private Awaiter<(bool, object)> _awaiter = new Awaiter<(bool, object)>();

        // PORTED_RVA: 0x52cc0a8
        public void Show(string nickname)
        {
            if (!CanBeUsed)
            {
                return;
            }
            _nickname = nickname;
            _awaiter = new Awaiter<(bool, object)>();
            base.Show();
        }

        // PORTED_RVA: 0x52cc164
        protected override void OnShow()
        {
            IsFastClose = true;
            base.OnShow();
            _manager.InputController.EnableInputPolling = false;
        }

        // PORTED_RVA: 0x52cc1a0
        protected override void OnHide()
        {
            _manager.InputController.EnableInputPolling = true;
        }

        // PORTED_RVA: 0x52cc1d8
        protected override void ShowValidationKey(string key)
        {
            string title = LocalizationManager.GetTermTranslation(TitleTerm).Replace(CodePlaceholder, key);
            ValidationKeyLabel.SetText(title);
        }

        // PORTED_RVA: 0x52cc2b8
        protected override void Localize()
        {
            base.Localize();
            string description = LocalizationManager.GetTermTranslation(DescriptionTerm).Replace(NicknamePlaceholder, _nickname);
            DescriptionLabel.SetText(description);
        }

        // PORTED_RVA: 0x52cc3a4
        protected override void OnSubmit(string userInput)
        {
            OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x52cc3d0
        protected override void OnConfirmButtonClick()
        {
            if (!Validate(InputField.text))
            {
                InputField.text = string.Empty;
                return;
            }

            base.OnConfirmButtonClick();
            _awaiter.Complete((true, Unit.unit));
        }

        // PORTED_RVA: 0x52cc4e8
        protected override void OnBackgroundButtonClick()
        {
            Hide();
            _awaiter.Complete((false, Unit.unit));
        }

        // PORTED_RVA: 0x52cc5bc
        protected override void OnHidden()
        {
            _nickname = null;
        }

        // PORTED_RVA: 0x52cc5e4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return _awaiter;
        }

        // PORTED_RVA: 0x52cc5ec
        protected override void OnDispose()
        {
            base.OnDispose();
            _awaiter.Complete((false, Unit.unit));
        }

        // PORTED_RVA: 0x52cc6c0
        public AccountSwitchConfirmDialogController()
        {
        }
    }
}
