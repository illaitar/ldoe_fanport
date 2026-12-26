using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Assets.Core.Factory;
using Assets.Core.Manager.BtlConnectManager;
using Assets.Core.Manager.ConnectionInitializers;
using Assets.Core.Manager.Requests;
using Assets.Core.Manager.Requests.Socket;
using Assets.Core.Models.TsNow;
using Assets.Core.Net;
using Assets.Core.Sync.Controllers.Ui;
using Client.Manager.Network.UdpProxy.RotatingUdpNetwork;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Format;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Http.Dns;
using Framework.Legacy.Http.Selector;
using Framework.Legacy.Udp.Host;
using Framework.Legacy.Udp.TransportPeer;
using LdoeClient.Network;
using Models.Unit;
using UnityEngine;
using Utils;

namespace Assets.Core.Manager
{
    public class RequestManager : ManagerBase
    {
        private readonly Queue<Request> _queue = new Queue<Request>();
        private readonly List<Request> _request = new List<Request>();
        private readonly List<Request> _requestLoading = new List<Request>();
        private readonly List<Request> _requestLoaded = new List<Request>();
        private NetworkClientHost _networkClientHost;
        private Request _currentRequestLoading;
        private ITsNow _tsNow;
        private double _serverTs;
        private float _timeUpdate = 3f;
        private float _time;
        private bool _networkCheckSending;
        private bool _inited;
        private bool _isRunning;
        private bool _isUpdatingTs;

        public event Action<double> OnUpdateServerTs;

        public NetworkClientHost NetworkClientHost => _networkClientHost;
        public NetworkStatusController NetworkStatusController { get; private set; }
        public IBtlConnection BtlConnection { get; private set; }
        public NetworkContext NetworkContext { get; private set; }
        public ConnectionParams ConnectionParams { get; private set; }
        public long SpecInfo { get; } = GetSpecInfo();
        public string ServerEndpoint { get; private set; }

        public RequestManager()
        {
        }

        protected override IAwaiter<Unit> OnInit(GameManager manager, IDictionary<string, object> data)
        {
            _inited = true;
            _isRunning = false;
            return CompletedAwaiter.Default<Unit>();
        }

        public IAwaiter<Request> SendSocketRequest(
            string idRequest,
            IDictionary<string, string> param = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null)
        {
            SocketRequest request = FactoryManager.Factory.Build<SocketRequest>(
                idRequest,
                new object[] { "", idRequest, param, callback, callbackError, 0 });
            return CheckRequest(request, null);
        }

        public IAwaiter<Request> SendSocketWithBytesRequest(
            string idRequest,
            byte[] data,
            IDictionary<string, string> param = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null)
        {
            SocketRequest request = FactoryManager.Factory.Build<SocketRequest>(
                idRequest,
                new object[] { "", idRequest, data, param, callback, callbackError, 0 });
            return CheckRequest(request, null);
        }

        private IAwaiter<Request> CheckRequest(SocketRequest socketRequest, Action<Request, string> callback = null)
        {
            if (socketRequest.CheckFail(Manager.GameSessionManager.UidSocket))
            {
                if (callback != null)
                {
                    callback(socketRequest, socketRequest.GetErrorFail());
                }
                return socketRequest;
            }

            BtlConnection.UdpHost.AddRequest(socketRequest);
            return socketRequest;
        }

        public IAwaiter<Request> SendGetWWWBytesRequest(
            float time,
            string url,
            Action<byte[]> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            GetByteRequest request = new GetByteRequest(url, callback, callbackError, time);
            AddRequest(request, isQueue);
            return request;
        }

        public IAwaiter<Request> SendGetBytesRequest(
            float time,
            string url,
            Action<byte[]> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            GetByteRequest request = new GetByteRequest(url, callback, callbackError, time);
            AddRequest(request, isQueue);
            return request;
        }

        public IAwaiter<Request> SendGetWWWRequest(
            float time,
            string url,
            string requestId,
            Dictionary<string, string> param = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            GetRequest request = new GetRequest(url, requestId, EmptyRawStrings.Default, param, callback, callbackError, time);
            AddRequest(request, isQueue);
            return request;
        }

        public IAwaiter<Request> SendGetRequest(
            float time,
            string url,
            string requestId,
            Dictionary<string, string> headers = null,
            Dictionary<string, string> param = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            GetRequest request = new GetRequest(url, requestId, headers, param, callback, callbackError, time);
            AddRequest(request, isQueue);
            return request;
        }

        public IAwaiter<Request> SendGetRequestAsync(
            float time,
            string url,
            string requestId,
            Dictionary<string, string> headers = null,
            Dictionary<string, string> param = null,
            bool isQueue = true)
        {
            GetRequest request = new GetRequest(url, requestId, headers, param, null, null, time);
            AddRequest(request, isQueue);
            return request;
        }

        public void SendPostRequest(
            float time,
            string url,
            string requestId,
            Dictionary<string, string> param = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            PostRequest request = new PostRequest(url, requestId, param, callback, callbackError, time);
            AddRequest(request, isQueue);
        }

        public IAwaiter<Request> SendPostRequestAsync(
            float time,
            string url,
            string requestId,
            Dictionary<string, string> param = null,
            bool isQueue = true)
        {
            PostRequest request = new PostRequest(url, requestId, param, null, null, time);
            AddRequest(request, isQueue);
            return request;
        }

        public void SendRawPostRequest(
            float time,
            string url,
            string requestId,
            byte[] body,
            Dictionary<string, string> headers = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            RawPostRequest request = new RawPostRequest(url, requestId, body, headers, callback, callbackError, time);
            AddRequest(request, isQueue);
        }

        public IAwaiter<Request> SendRawPostRequestAsync(
            float time,
            string url,
            string requestId,
            byte[] body,
            Dictionary<string, string> headers = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            RawPostRequest request = new RawPostRequest(url, requestId, body, headers, callback, callbackError, time);
            AddRequest(request, isQueue);
            return request;
        }

        public IAwaiter<Request> SendRawRESTRequestAsync(
            RESTRequestType type,
            float time,
            string url,
            string requestId,
            byte[] body,
            Dictionary<string, string> headers = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            RawRESTRequest request = new RawRESTRequest(type, url, requestId, body, headers, callback, callbackError, time);
            AddRequest(request, isQueue);
            return request;
        }

        public async IAwaiter<Request> SendRawRESTRequestWithRetryAsync(
            RESTRequestType type,
            float time,
            List<string> urls,
            int maxAttemptsCount,
            string requestId,
            byte[] body,
            Dictionary<string, string> headers = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            Request request = null;
            for (int i = 0; i < maxAttemptsCount; i++)
            {
                string url = urls[i % urls.Count];
                request = await SendRawRESTRequestAsync(type, time, url, requestId, body, headers, callback, callbackError, isQueue);
                string error = request.GetError();
                if (string.IsNullOrEmpty(error))
                {
                    break;
                }
                string _ = error + " " + request.GetErrorResponse();
            }
            return request;
        }

        public IAwaiter<Request> SendFileSystemRequest(
            string url,
            string requestId,
            Dictionary<string, string> param = null,
            Action<Request, string> callback = null,
            Action<Request, string> callbackError = null,
            bool isQueue = true)
        {
            SystemFileRequest request = new SystemFileRequest(url, requestId, param, callback, callbackError);
            AddRequest(request, isQueue);
            return request;
        }

        public void StartUpdateTs(ITsNow tsNow)
        {
            _tsNow = tsNow;
            _isUpdatingTs = true;
        }

        private void AddRequest(Request request, bool isQueue)
        {
            if (isQueue)
            {
                _queue.Enqueue(request);
            }
            else
            {
                _request.Add(request);
            }
        }

        protected override void OnUpdate()
        {
            if (!_inited)
            {
                return;
            }

            if (_isRunning)
            {
                BtlConnection.Update();
            }

            if (!_networkCheckSending && _isRunning && BtlConnection.IsOpened)
            {
                if (_time >= _timeUpdate)
                {
                    _time = 0f;
                    _networkCheckSending = true;
                }
                _time += Time.deltaTime;
            }

            foreach (Request request in _request)
            {
                request.Load();
                _requestLoading.Add(request);
            }
            _request.Clear();

            foreach (Request request in _requestLoading)
            {
                if (request.CheckLoaded(Time.deltaTime))
                {
                    _requestLoaded.Add(request);
                }
            }

            foreach (Request request in _requestLoaded)
            {
                _requestLoading.Remove(request);
                request.CallFinish();
            }
            _requestLoaded.Clear();

            if (_currentRequestLoading == null)
            {
                if (_queue.Count <= 0)
                {
                    return;
                }
                _queue.Peek();
                _currentRequestLoading = _queue.Dequeue();
                _currentRequestLoading.Load();
            }

            if (_currentRequestLoading != null && _currentRequestLoading.CheckLoaded(Time.deltaTime))
            {
                _currentRequestLoading.CallFinish();
                _currentRequestLoading = null;
            }
        }

        public override void Dispose()
        {
            _inited = false;
            _isRunning = false;
            NetworkStatusController.Deactivate();
            Manager.StopAllCoroutines();
        }

        private void CallOnUpdateServerTs(double ts)
        {
            if (_isUpdatingTs)
            {
                _tsNow.Sync(ts);
            }
            OnUpdateServerTs?.Invoke(ts);
        }

        public async IAwaiter<IEither<string, Unit>> CreateHost(
            string serverEndpoint,
            ConnectionInfo connectionInfo,
            ConnectionParams connectionParams,
            NetworkContext networkContext)
        {
            DictionaryValue hostParams = connectionInfo.HostParams;
            ServerEndpoint = serverEndpoint;
            _timeUpdate = hostParams["update_time"].AsFloat();
            NetworkContext = networkContext;
            ConnectionParams = connectionParams;

            Uri uri = new Uri(ServerEndpoint);
            AttemptsDns dns = new AttemptsDns(networkContext.Dns, 3);
            string host = uri.Host;
            IEither<string, IReadOnlyCollection<IPAddress>> addressesResult = await dns.GetHostAddresses(host);
            if (addressesResult.IsLeft)
            {
                OnResolveFailed(host, addressesResult.AsLeft);
                return new Left<string, Unit>(addressesResult.AsLeft);
            }

            IReadOnlyCollection<IPAddress> addresses = addressesResult.AsRight;
            Manager.NetworkLogsManager.SendHostAddresses("family", host, addresses);

            ISelector<IPAddress> addressSelector = new FirstPredicateOrLastSelector<IPAddress>(
                arg => arg.AddressFamily == AddressFamily.InterNetworkV6);
            IPAddress selectedAddress = addressSelector.Select(addresses);

            (bool pingOk, double _) = await ConnectionHelper.CheckPing(selectedAddress, 10.0);
            if (!pingOk)
            {
                return new Left<string, Unit>("ping_not_completed [" + ServerEndpoint + "]");
            }

            if (!Options.IsOfflineServer)
            {
                bool headOk = await ConnectionHelper.CheckConnectionByHeadRequest(ServerEndpoint + "?method=generate", 10);
                if (!headOk)
                {
                    return new Left<string, Unit>("connection_is_failed [" + ServerEndpoint + "]");
                }
            }

            if (selectedAddress == null)
            {
                Manager.NetworkLogsManager.Send("family_unknown", host);
                return new Left<string, Unit>("family_unknown");
            }

            AddressFamily addressFamily = selectedAddress.AddressFamily;
            int timeout = hostParams["time_out"].AsInt();
            IHost<ITransportPeer> transportHost = networkContext.Host;
            INow realNow = networkContext.RealNow;
            Format format = new Format("message_pack", new MessagePackDecoder(), new MessagePackEncoder());
            ProtocolHost protocolHost = new ProtocolHost(transportHost, format);
            NetworkHost networkHost = new NetworkHost(protocolHost, realNow, timeout);
            ConnectionHost connectionHost = new ConnectionHost(
                networkHost,
                realNow,
                connectionParams.UdpReconnectCount,
                connectionInfo.ConnectingTimeout,
                connectionParams.UdpAuthTryCount,
                connectionParams.UdpReauthDelay);

            _networkClientHost = new NetworkClientHost(
                connectionHost,
                new NetworkClientLogger(),
                (peerId, connectOnStart) =>
                {
                    NetworkClientPeer realPeer = new NetworkClientPeer(peerId, connectionHost, new NetworkClientLogger(), connectOnStart);
                    RotatingNetworkAnalyticsObserver observer = new RotatingNetworkAnalyticsObserver(new CrashlyticsRotatingNetworkAnalyticsSink());
                    return new RotatingNetworkClientPeer(
                        realPeer,
                        networkContext.ProxyModel,
                        dns,
                        addressSelector,
                        networkContext.RealNow,
                        observer);
                });

            UdpHost udpHost = new UdpHost(
                _networkClientHost,
                Manager.AnalyticsManager,
                Manager.NetworkLogsManager,
                connectionInfo.EnableStatistcs,
                addressFamily,
                dns,
                networkContext.RealNow);

            if (BtlConnection != null)
            {
                BtlConnection.Dispose();
            }

            ClientSyncVersionProcessor syncVersionProcessor = new ClientSyncVersionProcessor(Manager.VersionSync, this);
            BtlConnection = new BtlConnection(udpHost, syncVersionProcessor);
            BtlConnection.UdpHost.TsReceived += OnGetTs;

            NetworkStatusController = new NetworkStatusController(Manager.RequestManager.BtlConnection);
            NetworkStatusController.Activate();

            _isRunning = true;
            ResetPing();
            return new Right<string, Unit>(Unit.unit);
        }

        private static long GetSpecInfo()
        {
            return 1562167413L;
        }

        private void OnResolveFailed(string hostname, string reason)
        {
            Manager.NetworkLogsManager.Send("family_fail", hostname + "_" + reason);
        }

        private void OnGetTs(double ts)
        {
            if (ts <= 0.0)
            {
                return;
            }
            _serverTs = ts;
            CallOnUpdateServerTs(ts);
        }

        private void ResetPing()
        {
            _time = _timeUpdate;
        }
    }
}
