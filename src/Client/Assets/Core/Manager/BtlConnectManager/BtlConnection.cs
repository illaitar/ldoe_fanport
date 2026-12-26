using System;
using Framework.Core.Either;
using LdoeClient.Network;
using Models.Unit;

namespace Assets.Core.Manager.BtlConnectManager
{
    public class BtlConnection : IBtlConnection
    {
        private readonly ClientSyncVersionProcessor _clientSyncVersionProcessor;

        public event Action<string> Closed;
        public event Action Opened;

        public bool IsOpened => UdpHost.UdpUserWrapper.IsAuthenticated;
        public IUdpHost UdpHost { get; }

        public BtlConnection(IUdpHost udpHost, ClientSyncVersionProcessor clientSyncVersionProcessor)
        {
            _clientSyncVersionProcessor = clientSyncVersionProcessor;
            UdpHost = udpHost;
            UdpHost.UdpUserWrapper.Authorized += OnUdpUserAuthorized;
            UdpHost.UdpUserWrapper.Closed += OnUdpUserClosed;
        }

        public IEither<string, Unit> Connect(string uid, string host, int port, string token)
        {
            _clientSyncVersionProcessor.Reset();
            if (UdpHost.IsTransportStopped)
            {
                return new Left<string, Unit>("transport_stopping");
            }
            UdpHost.Connect(host, port, uid, token, 0);
            return new Right<string, Unit>(Unit.unit);
        }

        public void Close(string reason)
        {
            UdpHost.Close(reason);
        }

        public void CloseNow(string reason)
        {
            UdpHost.UdpUserWrapper.CloseNow(reason);
        }

        public void Update()
        {
            UdpHost.Update();
            UpdateClientSyncVersionRequests();
        }

        public void Dispose()
        {
            UdpHost.UdpUserWrapper.Authorized -= OnUdpUserAuthorized;
            UdpHost.UdpUserWrapper.Closed -= OnUdpUserClosed;
            UdpHost.Dispose();
        }

        private void UpdateClientSyncVersionRequests()
        {
            _clientSyncVersionProcessor.Update();
            if (!_clientSyncVersionProcessor.IsCompleted())
            {
                return;
            }
            Framework.Legacy.Core.Either.IEither<string, string> result = _clientSyncVersionProcessor.GetResult();
            if (result.IsLeft)
            {
                CrashlyticsManager.LogCustom("[btl] Sync version failed: " + result.AsLeft);
                Close("sync_version_fail");
                return;
            }
            _clientSyncVersionProcessor.Reset();
            Opened?.Invoke();
        }

        private void OnUdpUserAuthorized()
        {
            _clientSyncVersionProcessor.Start();
        }

        private void OnUdpUserClosed(string reason)
        {
            Closed?.Invoke(reason);
        }
    }
}
