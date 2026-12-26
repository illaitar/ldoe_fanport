// PORTED_CLASS: Assets.Core.Game.Dialogs.ConnectionLostDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Manager;
using Assets.Core.Net;
using Client.Auth.Session;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using LdoeClient.Network;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public class ConnectionLostDialogController : ModalDialogController
    {
        [SerializeField]
        private Localize _header;
        [SerializeField]
        private Localize _text;

        // PORTED_RVA: 0x4d23390
        protected override void OnInit()
        {
            ConfirmButton.gameObject.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4d233bc
        public void InitBtlConnect()
        {
            IsFastClose = true;
            AddListener();
        }

        // PORTED_RVA: 0x4d239b0
        private void OnSceneLoaded()
        {
            if (_manager.RequestManager.BtlConnection.UdpHost.UdpUserWrapper.ConnectState == NetworkClientConnectState.Closed && !IsShow)
            {
                HandleClosed(string.Empty);
            }
        }

        // PORTED_RVA: 0x4d23c58
        private void OnSessionOpened(IGameSession session)
        {
            CheckHide();
        }

        // PORTED_RVA: 0x4d23c5c
        private void OnCheckHide()
        {
            CheckHide();
        }

        // PORTED_RVA: 0x4d23c60
        private void CheckHide()
        {
            if (!IsShow)
            {
                return;
            }

            _manager.ConnectionStatistics.NetworkConnecting();
            Hide();
        }

        // PORTED_RVA: 0x4d23e60
        private void OnClosed(IGameSession session)
        {
            HandleClosed(session.Closure.Reason);
        }

        // PORTED_RVA: 0x4d23b90
        private void HandleClosed(string reason)
        {
            _manager.ConnectionStatistics.NetworkClose(reason);
            if (reason == "manual_close")
            {
                return;
            }

            ConnectionStatus status = ConnectionHelper.GetConnectionStatus(reason);
            if (status == ConnectionStatus.SignInRequired ||
                status == ConnectionStatus.SignInRequiredAlreadyBound ||
                status == ConnectionStatus.SignInRequiredBanned)
            {
                return;
            }

            ShowConnectionLost(status);
        }

        // PORTED_RVA: 0x4d23f14
        public void ShowConnectionLost(ConnectionStatus connectionStatus)
        {
            CrashlyticsManager.LogCustom(string.Format("[ui] Connection lost window shown status={0}", connectionStatus));
            string headerTerm = "ui_connection_lost_dialog_caption";
            string textTerm = "ui_connection_lost_dialog_message";

            switch (connectionStatus)
            {
                case ConnectionStatus.AlreadyConnected:
                    headerTerm = "sync_dialog_error_title";
                    textTerm = "udp_error_already_connected";
                    break;
                case ConnectionStatus.Unauthenticated:
                    headerTerm = "sync_dialog_error_title";
                    textTerm = "udp_error_unauthenticated";
                    break;
                case ConnectionStatus.NotAuthorize:
                    headerTerm = "sync_dialog_error_title";
                    textTerm = "sync_already_login";
                    break;
                case ConnectionStatus.TooManyServices:
                    headerTerm = "ui_connection_overload_dialog_caption";
                    textTerm = "ui_connection_overload_dialog_message";
                    break;
                case ConnectionStatus.Restarting:
                    headerTerm = "ui_connection_reload_dialog_caption";
                    textTerm = "ui_connection_reload_dialog_message";
                    break;
            }

            _header.SetTerm(headerTerm);
            _text.SetTerm(textTerm);
            Show();
        }

        // PORTED_RVA: 0x4d243ac
        protected override void OnConfirmButtonClick()
        {
            DoAction();
            PlayClickSound();
            Hide();
        }

        // PORTED_RVA: 0x4d244e0
        protected override void OnBackgroundButtonClick()
        {
            DoAction();
            Hide();
        }

        // PORTED_RVA: 0x4d243cc
        private void DoAction()
        {
            CrashlyticsManager.LogCustom("[ui] Connection lost window: retry");
            if (_manager.GameSessionManager is IGameSessionManager sessionManager)
            {
                sessionManager.Retry();
            }
        }

        // PORTED_RVA: 0x4d244f8
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4d24508
        private void OnExceptionReceived(string reason)
        {
            Stop();
            _manager.AnalyticsManager.SendTechnicalTrack("network", "exception", reason, 1.0, string.Empty);
            _manager.ModalDialogsManager.ShowConnectionLostDialog("exception");
        }

        // PORTED_RVA: 0x4d245e8
        private void OnNetworkErrorReceived()
        {
            Stop();
            _manager.ModalDialogsManager.ShowConnectionLostDialog("network error");
        }

        // PORTED_RVA: 0x4d245c4
        private void Stop()
        {
            if (IsShow)
            {
                Hide();
            }
            RemoveListeners();
        }

        // PORTED_RVA: 0x4d233c8
        private void AddListener()
        {
            _manager.GameSessionManager.SessionClosed += OnClosed;
            _manager.GameSessionManager.SessionOpened += OnSessionOpened;
            _manager.RequestManager.BtlConnection.UdpHost.UdpUserWrapper.Connecting += OnCheckHide;
            _manager.GameSceneManager.OnSceneLoaded += OnSceneLoaded;
            _manager.RequestManager.BtlConnection.UdpHost.ExceptionReceived += OnExceptionReceived;
            _manager.RequestManager.BtlConnection.UdpHost.NetworkErrorReceived += OnNetworkErrorReceived;
        }

        // PORTED_RVA: 0x4d2464c
        private void RemoveListeners()
        {
            _manager.GameSessionManager.SessionClosed -= OnClosed;
            _manager.GameSessionManager.SessionOpened -= OnSessionOpened;
            _manager.RequestManager.BtlConnection.UdpHost.UdpUserWrapper.Connecting -= OnCheckHide;
            _manager.GameSceneManager.OnSceneLoaded -= OnSceneLoaded;
            _manager.RequestManager.BtlConnection.UdpHost.ExceptionReceived -= OnExceptionReceived;
            _manager.RequestManager.BtlConnection.UdpHost.NetworkErrorReceived -= OnNetworkErrorReceived;
        }

        // PORTED_RVA: 0x4d24c38
        public override void Dispose()
        {
            RemoveListeners();
            base.Dispose();
        }

        // PORTED_RVA: 0x4d24c50
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d24ce4
        public ConnectionLostDialogController()
        {
        }
    }
}
