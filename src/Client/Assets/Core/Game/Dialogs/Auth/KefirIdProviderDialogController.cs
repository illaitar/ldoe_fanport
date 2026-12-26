// PORTED_CLASS: Assets.Core.Game.Dialogs.Auth.KefirIdProviderDialogController
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Client.Auth.Analytics;
using Client.Auth.KefirId;
using Client.Auth.Service;
using Client.Auth.Session;
using Assets.Core.Exceptions;
using Framework.Core.Either;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Auth
{
    public class KefirIdProviderDialogController : ModalDialogController
    {
        private const string OnlineReason = "account_online";
        private const string AccountOnlineTextTerm = "udp_error_already_connected";
        private const string DefaultErrorTextTerm = "coop_error_notify_description";
        private const string ErrorTitleTerm = "sync_dialog_error_title";

        [Space]
        public Transform ProvidersContainer;
        public AuthProviderCellView ProviderCellTemplate;
        public Button CloseButton;

        private readonly Dictionary<KefirIdProviderType, AuthProviderCellView> _cells = new Dictionary<KefirIdProviderType, AuthProviderCellView>();

        // PORTED_RVA: 0x52cff80
        private IGameSessionManager SessionManager => _manager.GameSessionManager;

        // PORTED_RVA: 0x52cff98
        public bool TryGetProviderCell(KefirIdProviderType type, out AuthProviderCellView cell)
        {
            return _cells.TryGetValue(type, out cell);
        }

        // PORTED_RVA: 0x52d0000
        protected override void OnInit()
        {
            base.OnInit();
            ProviderCellTemplate.gameObject.SetActive(false);
            CloseButton.onClick.AddListener(Hide);
        }

        // PORTED_RVA: 0x52d00bc
        protected override void OnShow()
        {
            IsFastClose = true;
            BuildCells();
        }

        // PORTED_RVA: 0x52d00c8
        private void BuildCells()
        {
            if (_manager.KefirIdService == null || _manager.KefirIdService.AvailableProviders.Count == 0)
            {
                CrashlyticsManager.LogException(new FirstCustomException("Kefir ID service is not configured", new StackTrace().ToString()));
                return;
            }

            if (_cells.Count > 0)
            {
                return;
            }

            foreach (KefirIdProviderType type in _manager.KefirIdService.AvailableProviders)
            {
                AuthProviderCellView cell = Instantiate(ProviderCellTemplate, ProvidersContainer);
                cell.Setup(type);
                cell.Clicked += OnProviderClick;
                cell.gameObject.SetActive(true);
                _cells.Add(type, cell);
            }
        }

        // PORTED_RVA: 0x52d06f8
        private void ClearCells()
        {
            foreach (AuthProviderCellView cell in _cells.Values)
            {
                cell.Dispose();
                Destroy(cell.gameObject);
            }
            _cells.Clear();
        }

        // PORTED_RVA: 0x52d08b8
        private void OnProviderClick(KefirIdProviderType type)
        {
            if (!IsShow)
            {
                return;
            }

            if (_manager.KefirIdService == null)
            {
                CrashlyticsManager.LogException(new FirstCustomException("Kefir ID service is not configured", new StackTrace().ToString()));
                return;
            }

            _manager.Context.AuthAnalytics.TrackButtonClick(AuthAnalyticsConsts.Button.ForProvider(type));
            PlayClickSound();
            Hide();
            SignIn(type);
        }

        // PORTED_RVA: 0x52d0a94
        private async void SignIn(KefirIdProviderType providerType)
        {
            CrashlyticsManager.LogCustom(string.Format("[kefirid] Sign-in started provider={0}", providerType));
            IEither<SignInFailure, string> result = await _manager.KefirIdService.SignIn(providerType);
            if (result.IsLeft)
            {
                CrashlyticsManager.LogCustom(string.Format("[kefirid] Sign-in failed provider={0} reason={1}", providerType, result.AsLeft.Reason));
                if (!(result.AsLeft is SignInFailure.Cancelled) && !(result.AsLeft is SignInFailure.AlreadyInProgress))
                {
                    ShowError();
                }
                return;
            }

            CrashlyticsManager.LogCustom(string.Format("[kefirid] Sign-in completed provider={0}", providerType));
            Login(result.AsRight);
        }

        // PORTED_RVA: 0x52d0b48
        public async void Login(string jwt)
        {
            if (!SessionManager.CurrentSession.IsActive)
            {
                CrashlyticsManager.LogCustom("[kefirid] Signing in with Kefir ID from the sign-in window");
                SessionManager.Start(new SessionIntent.KefirId(jwt));
                return;
            }

            Framework.Core.Either.IEither<LinkFailure, Framework.Core.Unit.Unit> linkResult = await SessionManager.LinkKefirId(jwt);
            if (linkResult.IsRight)
            {
                return;
            }

            if (!linkResult.AsLeft.Conflict)
            {
                ShowError();
                return;
            }

            if (_manager.AccountPeek == null)
            {
                CrashlyticsManager.LogException(new FirstCustomException("[ProviderDialog] Peek account is not configured", new StackTrace().ToString()));
                ShowError();
                return;
            }

            Framework.Legacy.Core.Either.IEither<string, AccountPreview> peekResult = await _manager.AccountPeek.Peek(jwt);
            if (peekResult.IsLeft)
            {
                ShowError(peekResult.AsLeft == OnlineReason ? AccountOnlineTextTerm : DefaultErrorTextTerm);
                return;
            }

            AccountPreview preview = peekResult.AsRight;
            CrashlyticsManager.LogCustom(string.Format("[switch] Account switch window shown uid={0} new_account={1}", preview.Uid, preview.IsNewAccount));
            _manager.ModalDialogsManager.AccountSwitchDialog.Show(preview, jwt);
        }

        // PORTED_RVA: 0x52d0c08
        private void ShowError(string textTerm = DefaultErrorTextTerm)
        {
            ShowMessageNotifyDialog dialog = _manager.ModalDialogsManager.ShowMessageNotifyDialog;
            dialog.SetTerm(ErrorTitleTerm, textTerm);
            dialog.Show();
        }

        // PORTED_RVA: 0x52d0cc4
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x52d0cd4
        public override void Dispose()
        {
            CloseButton.onClick.RemoveListener(Hide);
            ClearCells();
            base.Dispose();
        }

        // PORTED_RVA: 0x52d0d78
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x52d0e0c
        public KefirIdProviderDialogController()
        {
        }
    }
}
