// PORTED_CLASS: Client.Manager.Network.UdpProxy.RotatingUdpNetwork.RotatingNetworkClientPeer
using System;
using System.Net;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Client.Manager.Logging;
using Client.Manager.Network.UdpProxy.RotatingUdpNetwork.States;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Custom.Async;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Http.Dns;
using Framework.Legacy.Http.Selector;
using Framework.Legacy.Udp.Wrapper;
using LdoeClient.Network;
using Models.BehaviourStateMachine;
using Models.BehaviourStateMachine.States;

namespace Client.Manager.Network.UdpProxy.RotatingUdpNetwork
{
    public class RotatingNetworkClientPeer : INetworkClientPeer
    {
        private readonly INetworkClientPeer _realPeer;
        private readonly IUdpNetworkProxyModel _proxyModel;
        private readonly INow _now;
        private readonly IRotatingNetworkObserver _observer;
        private readonly StateMachine<RotatingNetworkState, RotatingNetworkContext> _sm;
        private readonly RotatingNetworkContext _context;
        private readonly RotatingNetworkAwaiter _awaiter = new RotatingNetworkAwaiter();

        // PORTED_RVA: 0x4d94458
        // PORTED_RVA: 0x4d944f4
        public event ConnectingHandler Connecting;

        // PORTED_RVA: 0x4d94590
        // PORTED_RVA: 0x4d9462c
        public event ConnectedHandler Connected;

        // PORTED_RVA: 0x4d946c8
        // PORTED_RVA: 0x4d94764
        public event AuthorizedHandler Authorized;

        // PORTED_RVA: 0x4d94800
        // PORTED_RVA: 0x4d9489c
        public event DisconnectedHandler TransientDisconnected;

        // PORTED_RVA: 0x4d94938
        // PORTED_RVA: 0x4d949d4
        public event ClosedHandler TerminalClosed;

        // PORTED_RVA: 0x4d94a70
        // PORTED_RVA: 0x4d94b0c
        public event RequestReceivedHandler RequestReceived;

        // PORTED_RVA: 0x4d94ba8
        // PORTED_RVA: 0x4d94c44
        public event QualityUpdatedHandler QualityUpdated;

        // PORTED_RVA: 0x4d94ce0
        // PORTED_RVA: 0x4d94d7c
        public event MessageSentHandler MessageSent;

        // PORTED_RVA: 0x4d94e18
        // PORTED_RVA: 0x4d94eb4
        public event StatisticUpdatedHandler StatisticUpdated;

        // PORTED_RVA: 0x4d94f50
        public string Id => _realPeer.Id;

        // PORTED_RVA: 0x4d94ff4
        public string Address => _realPeer.Address;

        // PORTED_RVA: 0x4d95098
        public int Port => _realPeer.Port;

        // PORTED_RVA: 0x4d9513c
        public string Token => _realPeer.Token;

        // PORTED_RVA: 0x4d951e0
        public string LastCloseReason => _realPeer.LastCloseReason;

        // PORTED_RVA: 0x4d95284
        public NetworkClientConnectState ConnectState => _realPeer.ConnectState;

        // PORTED_RVA: 0x4d95328
        public RotatingNetworkClientPeer(
            INetworkClientPeer realPeer,
            IUdpNetworkProxyModel proxyModel,
            IDns dns,
            ISelector<IPAddress> addressSelector,
            INow now,
            IRotatingNetworkObserver observer)
        {
            _realPeer = realPeer;
            _proxyModel = proxyModel;
            _now = now;
            _observer = observer;
            _context = new RotatingNetworkContext { PeerId = realPeer.Id };
            var logger = new Framework.Legacy.Utility.Logger.Logger(new UnityLoggerContext(), "RotatingNetworkClientPeer", "network");
            _sm = new StateMachine<RotatingNetworkState, RotatingNetworkContext>("RotatingNetworkClientPeer", logger);

            SetupIdle();
            SetupResolveDns(dns, addressSelector);
            SetupConnecting(realPeer);
            SetupAuthorized();
            SetupLoadProxies();
            SetupSetNextProxy();
            SetupTerminalClosed();

            _sm.SetInitialState(RotatingNetworkState.Idle, _context, now);

            _realPeer.Connected += OnRealPeerConnected;
            _realPeer.Authorized += OnRealPeerAuthorized;
            _realPeer.TransientDisconnected += OnRealDisconnected;
            _realPeer.RequestReceived += OnRealRequestReceived;
            _realPeer.QualityUpdated += OnRealQualityUpdated;
            _realPeer.MessageSent += OnRealMessageSent;
            _realPeer.StatisticUpdated += OnRealStatisticUpdated;
        }

        // PORTED_RVA: 0x4d95af0
        private void SetupIdle()
        {
            AddState(RotatingNetworkState.Idle);
        }

        // PORTED_RVA: 0x4d95af8
        // PORTED_RVA: 0x4d9822c
        // PORTED_RVA: 0x4d982f4
        private void SetupResolveDns(IDns dns, ISelector<IPAddress> addressSelector)
        {
            IState<RotatingNetworkState, RotatingNetworkContext> state = AddState(RotatingNetworkState.ResolveDns);
            state.AddBehaviour(new ResolveDnsBehaviour(dns, addressSelector));
            state.AddCondition(RotatingNetworkState.Connecting, (s, _) => s.GetBehaviour<ResolveDnsBehaviour>().Status == StateStatus.Succeeded);
            state.AddCondition(RotatingNetworkState.LoadProxies, (s, _) => s.GetBehaviour<ResolveDnsBehaviour>().Status == StateStatus.FailedRecoverable);
        }

        // PORTED_RVA: 0x4d95ddc
        // PORTED_RVA: 0x4d97d44
        // PORTED_RVA: 0x4d983bc
        // PORTED_RVA: 0x4d98484
        // PORTED_RVA: 0x4d9854c
        private void SetupConnecting(INetworkClientPeer realPeer)
        {
            IState<RotatingNetworkState, RotatingNetworkContext> state = AddState(RotatingNetworkState.Connecting);
            state.AddBehaviour(new ConnectingBehaviour(realPeer));
            state.AddStartAction(() => Connecting?.Invoke());
            state.AddCondition(RotatingNetworkState.Authorized, (s, _) => s.GetBehaviour<ConnectingBehaviour>().Status == StateStatus.Succeeded);
            state.AddCondition(RotatingNetworkState.LoadProxies, (s, _) => s.GetBehaviour<ConnectingBehaviour>().Status == StateStatus.FailedRecoverable);
            state.AddCondition(RotatingNetworkState.TerminalClosed, (s, _) => s.GetBehaviour<ConnectingBehaviour>().Status == StateStatus.FailedTerminal);
        }

        // PORTED_RVA: 0x4d964b0
        // PORTED_RVA: 0x4d98614
        // PORTED_RVA: 0x4d986dc
        private void SetupLoadProxies()
        {
            IState<RotatingNetworkState, RotatingNetworkContext> state = AddState(RotatingNetworkState.LoadProxies);
            state.AddBehaviour(new LoadProxiesBehaviour(_proxyModel));
            state.AddCondition(RotatingNetworkState.SetNextProxy, (s, _) => s.GetBehaviour<LoadProxiesBehaviour>().Status == StateStatus.Succeeded);
            state.AddCondition(RotatingNetworkState.TerminalClosed, (s, _) => s.GetBehaviour<LoadProxiesBehaviour>().Status == StateStatus.FailedTerminal);
        }

        // PORTED_RVA: 0x4d967a4
        // PORTED_RVA: 0x4d987a4
        // PORTED_RVA: 0x4d9886c
        private void SetupSetNextProxy()
        {
            IState<RotatingNetworkState, RotatingNetworkContext> state = AddState(RotatingNetworkState.SetNextProxy);
            state.AddBehaviour(new SetNextProxyBehaviour());
            state.AddCondition(RotatingNetworkState.Connecting, (s, _) => s.GetBehaviour<SetNextProxyBehaviour>().Status == StateStatus.Succeeded);
            state.AddCondition(RotatingNetworkState.TerminalClosed, (s, _) => s.GetBehaviour<SetNextProxyBehaviour>().Status == StateStatus.FailedTerminal);
        }

        // PORTED_RVA: 0x4d96264
        // PORTED_RVA: 0x4d97d60
        // PORTED_RVA: 0x4d97e20
        // PORTED_RVA: 0x4d97ed0
        private void SetupAuthorized()
        {
            IState<RotatingNetworkState, RotatingNetworkContext> state = AddState(RotatingNetworkState.Authorized);
            state.AddStartAction(() => _awaiter.Awaiter.Complete(new Right<(PeerConnectFail, string), Unit>(Unit.unit)));
            state.AddCondition(RotatingNetworkState.TerminalClosed, (_, _) => _realPeer.ConnectState == NetworkClientConnectState.Closed);
            state.AddCompleteAction(() =>
            {
                if (_realPeer.ConnectState == NetworkClientConnectState.Closed)
                {
                    _context.ConnectFailReason = (PeerConnectFail.Closed, _realPeer.LastCloseReason);
                }
            });
        }

        // PORTED_RVA: 0x4d96a84
        // PORTED_RVA: 0x4d98068
        private void SetupTerminalClosed()
        {
            IState<RotatingNetworkState, RotatingNetworkContext> state = AddState(RotatingNetworkState.TerminalClosed);
            state.AddStartAction(() =>
            {
                var connectFailReason = _context.ConnectFailReason;
                PeerConnectFail failCode = connectFailReason.HasValue ? connectFailReason.Value.Item1 : PeerConnectFail.None;
                string reason = (connectFailReason.HasValue ? connectFailReason.Value.Item2 : null) ?? "none";
                _awaiter.Awaiter.Complete(new Left<(PeerConnectFail, string), Unit>((failCode, reason)));
                TerminalClosed?.Invoke(reason);
            });
        }

        // PORTED_RVA: 0x4d96b88
        // PORTED_RVA: 0x4d98934
        private IState<RotatingNetworkState, RotatingNetworkContext> AddState(RotatingNetworkState stateId)
        {
            IState<RotatingNetworkState, RotatingNetworkContext> state = _sm.AddState(stateId);
            state.AddStartAction(() => NotifyObserver(stateId));
            return state;
        }

        // PORTED_RVA: 0x4d96dcc
        private void NotifyObserver(RotatingNetworkState stateId)
        {
            try
            {
                _observer.OnStateEntered(stateId, _context);
            }
            catch (Exception)
            {
            }
        }

        // PORTED_RVA: 0x4d96ef4
        public void Start()
        {
            _realPeer.Start();
        }

        // PORTED_RVA: 0x4d96f98
        public IAwaiter<IEither<(PeerConnectFail, string), Unit>> Connect(
            string hostname,
            IPAddress ipAddress,
            int port,
            string destination,
            string peer,
            string token,
            int defaultPing)
        {
            if (SameTargetAndActive(hostname, port, destination, peer, token))
            {
                if (_sm.CurrentStateId == RotatingNetworkState.Authorized &&
                    _realPeer.ConnectState == NetworkClientConnectState.Connected)
                {
                    Authorized?.Invoke();
                }

                return _awaiter.Awaiter;
            }

            _context.HostProxies?.Reset();
            _context.HostProxies = null;
            _context.ConnectFailReason = null;

            _awaiter.Awaiter.Complete(new Left<(PeerConnectFail, string), Unit>((PeerConnectFail.Canceled, "canceled")));
            _awaiter.Awaiter = new Awaiter<IEither<(PeerConnectFail, string), Unit>>();

            _context.Hostname = hostname;
            _context.IPAddress = ipAddress;
            _context.Port = port;
            _context.Destination = destination;
            _context.Peer = peer;
            _context.Token = token;
            _context.DefaultPing = defaultPing;

            _sm.SetState(RotatingNetworkState.ResolveDns, _context, _now);
            return _awaiter.Awaiter;
        }

        // PORTED_RVA: 0x4d972ec
        private bool SameTargetAndActive(string hostname, int port, string destination, string peer, string token)
        {
            if (!IsActive())
            {
                return false;
            }

            return _context.Hostname == hostname &&
                   _context.Port == port &&
                   _context.Destination == destination &&
                   _context.Peer == peer &&
                   _context.Token == token;
        }

        // PORTED_RVA: 0x4d973c0
        private bool IsActive()
        {
            RotatingNetworkState currentState = _sm.CurrentStateId;
            return currentState != RotatingNetworkState.None &&
                   currentState != RotatingNetworkState.Idle &&
                   currentState != RotatingNetworkState.TerminalClosed;
        }

        // PORTED_RVA: 0x4d97430
        public void Update()
        {
            try
            {
                _realPeer.Update();
                _sm.Update(_context, _now);
            }
            catch (Exception ex)
            {
                try
                {
                    CrashlyticsManager.LogException(new FirstCustomException("[rotating_network_client_peer]", "RotatingNetworkClientPeer update exception", ex.StackTrace));
                    _context.ConnectFailReason = (PeerConnectFail.FailedWithException, ex.GetType().Name);
                    _realPeer.Close("exception");
                    _sm.SetState(RotatingNetworkState.TerminalClosed, _context, _now);
                }
                catch (Exception innerEx)
                {
                    CrashlyticsManager.LogException(new FirstCustomException("[rotating_network_client_peer]", "RotatingNetworkClientPeer - inner update exception", innerEx.StackTrace));
                }
            }
        }

        // PORTED_RVA: 0x4d9787c
        public void Reconnect()
        {
            if (_context.HasConnectionDestination())
            {
                Connect(_context.Hostname, _context.IPAddress, _context.Port, _context.Destination, _context.Peer, _context.Token, _context.DefaultPing);
            }
        }

        // PORTED_RVA: 0x4d978f8
        public void SendMessage(IMessage message, ICallbacks callbacks)
        {
            _realPeer.SendMessage(message, callbacks);
        }

        // PORTED_RVA: 0x4d979b4
        public void SendUnreliableMessage(IMessage message)
        {
            _realPeer.SendUnreliableMessage(message);
        }

        // PORTED_RVA: 0x4d97a60
        public void Stop()
        {
            _realPeer.Stop();
        }

        // PORTED_RVA: 0x4d97b04
        public void Close(string reason)
        {
            _realPeer.Close(reason);
        }

        // PORTED_RVA: 0x4d97bb0
        public void CloseNow(string reason)
        {
            _realPeer.CloseNow(reason);
        }

        // PORTED_RVA: 0x4d97c5c
        private void OnRealPeerAuthorized()
        {
            Authorized?.Invoke();
        }

        // PORTED_RVA: 0x4d97c78
        private void OnRealPeerConnected()
        {
            Connected?.Invoke();
        }

        // PORTED_RVA: 0x4d97c94
        private void OnRealDisconnected()
        {
            TransientDisconnected?.Invoke();
        }

        // PORTED_RVA: 0x4d97cb0
        private void OnRealRequestReceived(IValue value, ICallbacks callbacks)
        {
            RequestReceived?.Invoke(value, callbacks);
        }

        // PORTED_RVA: 0x4d97ccc
        private void OnRealQualityUpdated(int roundTripTime, float packetLoss, int mtu)
        {
            QualityUpdated?.Invoke(roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x4d97ce8
        private void OnRealMessageSent(IMessage message)
        {
            MessageSent?.Invoke(message);
        }

        // PORTED_RVA: 0x4d97d04
        private void OnRealStatisticUpdated(PeerNetworkStatistic networkStatistic)
        {
            StatisticUpdated?.Invoke(networkStatistic);
        }
    }
}
