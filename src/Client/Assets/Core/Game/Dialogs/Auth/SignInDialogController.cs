// PORTED_CLASS: Assets.Core.Game.Dialogs.Auth.SignInDialogController
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Net;
using Client.Auth.Analytics;
using Client.Auth.Session;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using Models.Unit;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Auth
{
    public class SignInDialogController : ModalDialogController
    {
        public const string AlreadyBoundHintTerm = "ui_new_auth_enter_window_link_progress";
        public const string BannedHintTerm = "ui_account_banned";

        [Space]
        public Button SignInButton;
        public GameObject Hint;
        public Localize HintText;
        public SupportButtonContainer SupportButtonContainer;

        private ConnectionStatus _status;
        private SupportButtonController _supportButtonController;
        private (IAwaiter<Unit>, SimpleCancellationToken) _showSupportButton;

        // PORTED_RVA: 0x52d232c
        public void InitBtlConnect()
        {
            IsFastClose = true;
            AddListeners();
        }

        // PORTED_RVA: 0x52d2694
        protected override void OnInit()
        {
            base.OnInit();
            SignInButton.onClick.AddListener(OnSignInButtonClick);
            _supportButtonController = new SupportButtonController(_manager, SupportButtonContainer);
            _supportButtonController.Activate();
        }

        // PORTED_RVA: 0x52d2790
        protected override void OnShow()
        {
            SetButtonsInteractable(true);
            string hintTerm = HintTerm(_status);
            Hint.SetActive(hintTerm != null);
            if (hintTerm != null)
            {
                HintText.SetTerm(hintTerm);
            }
            _manager.LoadingScreensManager.SetOverlayMode(true);
            ShowSupportButtonAsync();
        }

        // PORTED_RVA: 0x52d2a88
        protected override void OnHidden()
        {
            CancelSupportButtonShowing();
            _supportButtonController.Hide();
            _manager.LoadingScreensManager.SetOverlayMode(false);
        }

        // PORTED_RVA: 0x52d2b60
        private void OnSignInButtonClick()
        {
            if (!IsShow)
            {
                return;
            }

            PlayClickSound();
            _manager.Context.AuthAnalytics.TrackButtonClick(AuthAnalyticsConsts.Button.SignInKefirId);
            _manager.ModalDialogsManager.KefirIdProviderDialog.Show();
        }

        // PORTED_RVA: 0x52d2c70
        private void OnSessionClosed(IGameSession session)
        {
            SetButtonsInteractable(true);
            ConnectionStatus status = ConnectionHelper.GetConnectionStatus(session.Closure.Reason);
            if (status == ConnectionStatus.SignInRequired
                || status == ConnectionStatus.SignInRequiredAlreadyBound
                || status == ConnectionStatus.SignInRequiredBanned)
            {
                _status = status;
                CrashlyticsManager.LogCustom(string.Format("[ui] Sign-in window shown status={0}", status));
                Show();
            }
        }

        // PORTED_RVA: 0x52d28e8
        public static string HintTerm(ConnectionStatus status)
        {
            if (status == ConnectionStatus.SignInRequiredAlreadyBound)
            {
                return AlreadyBoundHintTerm;
            }
            if (status == ConnectionStatus.SignInRequiredBanned)
            {
                return BannedHintTerm;
            }
            return null;
        }

        // PORTED_RVA: 0x52d2e0c
        private void OnSessionOpened(IGameSession session)
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x52d2e20
        private void OnConnecting()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x52d2e34
        protected override void OnConfirmButtonClick()
        {
            if (_manager.KefirIdService != null && _manager.KefirIdService.SignInInProgress)
            {
                return;
            }

            _manager.Context.AuthAnalytics.TrackButtonClick(AuthAnalyticsConsts.Button.SignInGuest);
            PlayClickSound();
            GuestSignIn();
        }

        // PORTED_RVA: 0x52d30dc
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x52d30e0
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x52d2fa8
        private void GuestSignIn()
        {
            SetButtonsInteractable(false);
            CrashlyticsManager.LogCustom("[ui] Sign-in window: guest chosen");
            _manager.GameSessionManager?.Start(new SessionIntent.Auto());
        }

        // PORTED_RVA: 0x52d2814
        private void SetButtonsInteractable(bool interactable)
        {
            if (SignInButton != null)
            {
                SignInButton.interactable = interactable;
            }
            if (ConfirmButton != null)
            {
                ConfirmButton.interactable = interactable;
            }
        }

        // PORTED_RVA: 0x52d295c
        private void ShowSupportButtonAsync()
        {
            if (_showSupportButton.Item1 != null && !_showSupportButton.Item1.IsCompleted)
            {
                return;
            }

            SimpleCancellationToken token = new SimpleCancellationToken();
            _showSupportButton = (_supportButtonController.ShowAsync(token), token);
        }

        // PORTED_RVA: 0x52d2ad4
        private void CancelSupportButtonShowing()
        {
            if (_showSupportButton.Item2 != null && !_showSupportButton.Item2.IsCancelled)
            {
                _showSupportButton.Item2.Cancel();
                _showSupportButton = default;
            }
        }

        // PORTED_RVA: 0x52d2338
        private void AddListeners()
        {
            _manager.GameSessionManager.SessionClosed += OnSessionClosed;
            _manager.GameSessionManager.SessionOpened += OnSessionOpened;
            _manager.RequestManager.BtlConnection.UdpHost.UdpUserWrapper.Connecting += OnConnecting;
        }

        // PORTED_RVA: 0x52d30e4
        private void RemoveListeners()
        {
            _manager.GameSessionManager.SessionClosed -= OnSessionClosed;
            _manager.GameSessionManager.SessionOpened -= OnSessionOpened;
            _manager.RequestManager.BtlConnection.UdpHost.UdpUserWrapper.Connecting -= OnConnecting;
        }

        // PORTED_RVA: 0x52d3444
        public override void Dispose()
        {
            RemoveListeners();
            SignInButton.onClick.RemoveListener(OnSignInButtonClick);
            CancelSupportButtonShowing();
            _manager.LoadingScreensManager.SetOverlayMode(false);
            base.Dispose();
            _supportButtonController?.Deactivate();
        }

        // PORTED_RVA: 0x52d3528
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x52d35bc
        public SignInDialogController()
        {
        }
    }
}
