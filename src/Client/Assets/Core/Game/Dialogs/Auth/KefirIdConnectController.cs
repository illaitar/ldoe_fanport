// PORTED_CLASS: Assets.Core.Game.Dialogs.Auth.KefirIdConnectController
using System;
using Client.Auth.Analytics;
using Client.Auth.KefirId;
using Client.Auth.Service;
using Client.Auth.Session;
using Framework.Core.Either;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Auth
{
    public class KefirIdConnectController
    {
        private const string SignInTerm = "ui_new_auth_enter_window_kefir_id_button";
        private const string GoToAccountTerm = "ui_new_auth_settings_go_to_kefir_id_button";
        private const string ConfirmCaptionTerm = "permission_dialog_title";
        private const string ConfirmButtonTerm = "ui_battler_win_lose_dialog_button_home";
        private const string GuestLogoutTerm = "ui_new_auth_yes_no_dialog_attention_progress_reset";
        private const string LinkedLogoutTerm = "ui_new_auth_yes_no_dialog_attention_relog";

        private readonly SettingsDialogContainer _container;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x52ce278
        public KefirIdConnectController(SettingsDialogContainer container, GameManager manager)
        {
            _container = container;
            _manager = manager;
        }

        // PORTED_RVA: 0x52ce2bc
        public void Init()
        {
            _container.KefirIdButton.onClick.AddListener(OnKefirIdButtonClick);
            _container.KefirIdRewardStickerButton.onClick.AddListener(OnKefirIdButtonClick);
            _container.KefirIdLogoutButton.onClick.AddListener(OnLogoutClick);
            _manager.GameSessionManager.CurrentSession.IdentityChanged += OnKefirIdLinkChanged;
            UpdateSection();
        }

        // PORTED_RVA: 0x52ce820
        public void OnShow()
        {
            UpdateSection();
        }

        // PORTED_RVA: 0x52ce544
        private void UpdateSection()
        {
            if (_container.KefirIdButton == null)
            {
                return;
            }

            if (_manager.KefirIdService == null)
            {
                _container.KefirIdButton.gameObject.SetActive(false);
                _container.KefirIdLogoutButton.gameObject.SetActive(false);
                _container.KefirIdRewardSticker.SetActive(false);
                return;
            }

            bool linked = _manager.GameSessionManager.CurrentSession.Identity.KefirIdLinked;
            _container.KefirIdButton.gameObject.SetActive(true);
            _container.KefirIdButton.interactable = true;
            _container.KefirIdButtonLocalize.Term = linked ? GoToAccountTerm : SignInTerm;
            _container.KefirIdLogoutButton.gameObject.SetActive(true);
            _container.KefirIdLogoutButton.interactable = true;
            if (_container.KefirIdRewardSticker.activeSelf != !linked)
            {
                _container.KefirIdRewardSticker.SetActive(!linked);
            }
        }

        // PORTED_RVA: 0x52ce824
        private void OnKefirIdButtonClick()
        {
            if (_manager.GameSessionManager.CurrentSession.Identity.KefirIdLinked)
            {
                GoToKefirId();
            }
            else
            {
                LinkKefirId();
            }
        }

        // PORTED_RVA: 0x52cea10
        private void LinkKefirId()
        {
            _manager.Context.AuthAnalytics.TrackButtonClick(AuthAnalyticsConsts.Button.SettingsLink);
            _manager.PauseResolver.PauseRestartScene();
            _manager.ModalDialogsManager.KefirIdProviderDialog.Show();
        }

        // PORTED_RVA: 0x52ce96c
        private async void GoToKefirId()
        {
            _manager.Context.AuthAnalytics.TrackButtonClick(AuthAnalyticsConsts.Button.SettingsGoToAccount);
            _container.KefirIdButton.interactable = false;
            IEither<AuthFailure, string> tokenResult = await _manager.GameSessionManager.GetForwardToken();
            KefirIdEndpoint endpoint = tokenResult.IsRight
                ? await _manager.KefirIdService.ResolveEndpoint()
                : null;
            UpdateSection();
            if (!tokenResult.IsLeft && endpoint != null)
            {
                Application.OpenURL(endpoint.PersonalAccountUrl(tokenResult.AsRight));
            }
        }

        // PORTED_RVA: 0x52ceb18
        private void OnLogoutClick()
        {
            _manager.Context.AuthAnalytics.TrackButtonClick(AuthAnalyticsConsts.Button.SettingsLogout);
            _container.KefirIdLogoutButton.interactable = false;
            bool linked = _manager.GameSessionManager.CurrentSession.Identity.KefirIdLinked;
            var dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<OverlayDialogs.YesNoDialog>("yes_no");
            dialog.Setup(ConfirmCaptionTerm, linked ? LinkedLogoutTerm : GuestLogoutTerm, ConfirmButtonTerm, true);
            dialog.AddOnConfirm(OnLogoutConfirmed);
            dialog.Show();
        }

        // PORTED_RVA: 0x52cee3c
        private async void OnLogoutConfirmed(bool confirmed)
        {
            if (!confirmed)
            {
                _container.KefirIdLogoutButton.interactable = true;
                return;
            }

            _manager.ModalDialogsManager.ActionInProgressDialog.Show();
            await _manager.Logout();
            if (_manager.ModalDialogsManager.ActionInProgressDialog.IsShow)
            {
                _manager.ModalDialogsManager.ActionInProgressDialog.Hide();
            }
            UpdateSection();
        }

        // PORTED_RVA: 0x52ceef4
        private void OnKefirIdLinkChanged(PlayerIdentity identity)
        {
            UpdateSection();
        }

        // PORTED_RVA: 0x52ceef8
        public void Dispose()
        {
            _container.KefirIdButton.onClick.RemoveListener(OnKefirIdButtonClick);
            _container.KefirIdRewardStickerButton.onClick.RemoveListener(OnKefirIdButtonClick);
            _container.KefirIdLogoutButton.onClick.RemoveListener(OnLogoutClick);
            _manager.GameSessionManager.CurrentSession.IdentityChanged -= OnKefirIdLinkChanged;
        }
    }
}
