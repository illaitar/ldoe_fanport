using System;
using System.Collections.Generic;
using System.Net.Sockets;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Custom.Async;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Http.Dns;
using LdoeClient.Network;
using LdoeClient.Utils;

namespace Assets.Core.Manager.BtlConnectManager
{
    public class UdpHost : IUdpHost
    {
        private readonly INetworkClientHost _networkHost;
        private readonly NetworkLogsManager _networkLogsManager;
        private readonly AddressFamily _addressFamily;
        private bool _isTransportStopped;
        private bool _isNetworkUpdate = true;
        private bool _isNetworkHandlersManualFreezed;
        private IClusterSelector _clusterSelector;
        private readonly List<ISocketRequest> _requests = new List<ISocketRequest>();
        private readonly List<ISocketRequest> _sendingRequests = new List<ISocketRequest>();
        private readonly List<ISocketRequest> _completeRequests = new List<ISocketRequest>();
        private readonly StringValue _stringValue = new StringValue("wrong_uid");
        private readonly IUdpWrapper _udpUserWrapper;
        private readonly IUdpWrapper _udpBattleWrapper;
        private string _lastAuthUid;

        public event Action<int> LogUdpConnected;
        public event Action<string> ExceptionReceived;
        public event Action NetworkErrorReceived;
        public event Action<double> TsReceived;

        public IUdpWrapper UdpUserWrapper => _udpUserWrapper;
        public IUdpWrapper UdpBattleWrapper => _udpBattleWrapper;
        public bool IsTransportStopped => _isTransportStopped;

        public UdpHost(
            INetworkClientHost networkHost,
            IAnalyticsManager analyticsManager,
            NetworkLogsManager networkLogsManager,
            bool enableStatistics,
            AddressFamily addressFamily,
            IDns dns,
            INow now)
        {
            _networkHost = networkHost;
            _networkLogsManager = networkLogsManager;
            _addressFamily = addressFamily;

            _networkHost.ErrorReceived += OnNetworkError;
            _networkHost.Stopped += OnNetworkStopped;
            _networkHost.Start(addressFamily);

            LogCounter connectCounter = new LogCounter(CallLogUdpConnected);
            _udpUserWrapper = new ClientUdpWrapper(
                _networkHost.Create("user", true),
                analyticsManager,
                now,
                connectCounter,
                enableStatistics,
                false);
            _udpUserWrapper.RequestReceived += OnUdpRequestReceived;
            _udpUserWrapper.Closed += OnUserWrapperClosed;

            _udpBattleWrapper = new ClientUdpWrapper(
                _networkHost.Create("battle", false),
                analyticsManager,
                now,
                null,
                enableStatistics,
                true);
        }

        public IAwaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>> Connect(
            string host,
            int port,
            string uid,
            string token,
            int defaultPing)
        {
            _lastAuthUid = uid;
            return _udpUserWrapper.Connect(host, port, uid, uid, token, defaultPing);
        }

        public void SetClusterSelector(IClusterSelector clusterSelector)
        {
            _clusterSelector = clusterSelector;
        }

        public void Close(string reason)
        {
            _udpUserWrapper.Close(reason);
            _udpBattleWrapper.Close("battle_close");
        }

        private void OnNetworkStopped()
        {
            _networkHost.Start(_addressFamily);
            _isTransportStopped = false;
        }

        public void Pause()
        {
            Stop();
            _isNetworkUpdate = false;
        }

        public void Unpause()
        {
            _isNetworkUpdate = true;
        }

        private void OnNetworkError()
        {
            Stop();
            _isNetworkHandlersManualFreezed = true;
            NetworkErrorReceived?.Invoke();
        }

        private void Stop()
        {
            if (_isTransportStopped)
            {
                return;
            }
            _isTransportStopped = true;
            _networkHost.Stop();
        }

        public void SendMessage(IMessage message, ICallbacks callbacks)
        {
            _udpUserWrapper.SendMessage(message, callbacks);
        }

        private void OnUdpRequestReceived(IValue value, ICallbacks callbacks)
        {
            if (value[0].AsString() == "ping")
            {
                long ts = value[1].AsLong();
                TsReceived?.Invoke((double)ts / 1000.0);
            }
        }

        public void SendBattleMessage(IMessage message, ICallbacks callbacks)
        {
            _udpBattleWrapper.SendMessage(message, callbacks);
        }

        public void AddRequest(ISocketRequest request)
        {
            _requests.Add(request);
        }

        public void FreezeAllNetworkHandlers()
        {
            _isNetworkHandlersManualFreezed = true;
        }

        public void UnfreezeAllNetworkHandlers()
        {
            _isNetworkHandlersManualFreezed = false;
        }

        public void Update()
        {
            if (_isNetworkUpdate && !_isNetworkHandlersManualFreezed)
            {
                _networkHost.Update();
            }

            if (!_udpUserWrapper.IsAuthenticated || _isTransportStopped)
            {
                return;
            }

            if (_requests.Count != 0)
            {
                foreach (ISocketRequest request in _requests)
                {
                    if (request.CheckFail(_lastAuthUid))
                    {
                        request.Callbacks.Fail(_stringValue);
                        request.CallFinish();
                    }
                    else
                    {
                        SendMessage(request.Message, request.Callbacks);
                        request.Load();
                        _sendingRequests.Add(request);
                    }
                }
                _requests.Clear();
            }

            foreach (ISocketRequest request in _sendingRequests)
            {
                if (request.CheckLoaded(0.0))
                {
                    _completeRequests.Add(request);
                }
            }

            foreach (ISocketRequest request in _completeRequests)
            {
                _sendingRequests.Remove(request);
                request.CallFinish();
            }
            _completeRequests.Clear();
        }

        public IAwaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>> BattleConnect(
            string address,
            int port,
            string destination,
            string token,
            string clusterId)
        {
            if (_udpBattleWrapper.IsAuthenticated)
            {
                Awaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>> awaiter =
                    new Awaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>>();
                awaiter.Complete(new Right<ValueTuple<PeerConnectFail, string>, Unit>(Unit.unit));
                return awaiter;
            }

            _udpBattleWrapper.Statistic.SetRealCluster(clusterId);
            return _udpBattleWrapper.Connect(address, port, destination, _lastAuthUid, token, _clusterSelector.Ping);
        }

        private void CallLogUdpConnected(int count)
        {
            LogUdpConnected?.Invoke(count);
        }

        private void OnUserWrapperClosed(string reason)
        {
            _networkLogsManager.Send("close", reason);
        }

        public void Dispose()
        {
            _udpUserWrapper.Closed -= OnUserWrapperClosed;
            _udpUserWrapper.Close("dispose");
            _udpBattleWrapper.Close("dispose");
            if (!_isTransportStopped)
            {
                _networkHost.Stop();
            }
        }
    }
}
