// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings.ConnectionController
using Assets.Core.Manager;
using Extensions;
using LdoeClient.Models.Battle;
using LdoeClient.Network;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings
{
    public class ConnectionController : ControllerBase
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private CustomText _text;
        private GameManager _manager;

        // PORTED_RVA: 0x4d12ca4
        public void Init(GameManager manager)
        {
            _manager = manager;
            IUdpHost udpHost = _manager?.RequestManager?.BtlConnection?.UdpHost;
            if (udpHost == null || udpHost.UdpUserWrapper == null || udpHost.UdpBattleWrapper == null)
            {
                _root.SetSafeActive(false);
                return;
            }
            udpHost.UdpUserWrapper.Disconnected += OnChange;
            udpHost.UdpUserWrapper.Authorized += OnChange;
            udpHost.UdpUserWrapper.Closed += OnClosed;
            udpHost.UdpBattleWrapper.Disconnected += OnChange;
            udpHost.UdpBattleWrapper.Authorized += OnChange;
            udpHost.UdpBattleWrapper.Closed += OnClosed;
            _text.Prepare();
        }

        // PORTED_RVA: 0x4d13378
        private void UpdateState()
        {
            IUdpWrapper udpUserWrapper = _manager.RequestManager.BtlConnection.UdpHost.UdpUserWrapper;
            IUdpWrapper udpBattleWrapper = _manager.RequestManager.BtlConnection.UdpHost.UdpBattleWrapper;
            NetworkClientConnectState connectState = udpBattleWrapper.ConnectState;
            bool isAuthenticated = udpUserWrapper.IsAuthenticated;
            IBattleModel battleModel = _manager.SyncGameManager.Models.BattleModel;

            bool show = !isAuthenticated || (connectState == NetworkClientConnectState.Connecting && !battleModel.IsLeaveConfirmed && battleModel.LastBattleCloseReason == BattleCloseReason.None);
            _root.SetSafeActive(show);
        }

        // PORTED_RVA: 0x4d1381c
        private void OnChange()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4d13820
        private void OnClosed(string reason)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4d13824
        public override void Dispose()
        {
            IUdpHost udpHost = _manager?.RequestManager?.BtlConnection?.UdpHost;
            if (udpHost != null && udpHost.UdpUserWrapper != null && udpHost.UdpBattleWrapper != null)
            {
                udpHost.UdpUserWrapper.Disconnected -= OnChange;
                udpHost.UdpUserWrapper.Authorized -= OnChange;
                udpHost.UdpUserWrapper.Closed -= OnClosed;
                udpHost.UdpBattleWrapper.Disconnected -= OnChange;
                udpHost.UdpBattleWrapper.Authorized -= OnChange;
                udpHost.UdpBattleWrapper.Closed -= OnClosed;
            }
            _text?.Release();
        }

        // PORTED_RVA: 0x4d13ee0
        public ConnectionController()
        {
        }
    }
}
