// PORTED_CLASS: Assets.Core.Manager.Payments.KefirOPS
#pragma warning disable 1998
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager.IAPManagers.OPS;
using Client.Auth.Payments;
using Client.Auth.Session;
using Extensions;
using fastJSON;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Networking;
using WebSocketSharp;

namespace Assets.Core.Manager.Payments
{
    public class KefirOPS
    {
        public Action<IDictionary<string, object>, Action<int>> HotDeliveredOrderArrived;
        private OpsState _previousState;
        private readonly PaymentsManagerSupervisor _paymentsManagerSupervisor;
        private readonly GameManager _gameManager;
        private readonly OpsUrls _urlsConfig;
        private readonly float _healthApiPendingInterval = 5f;
        private readonly float _reconnectSocketInterval = 5f;
        private readonly Dictionary<int, OpsOrderScheme> _ordersToDeliver = new Dictionary<int, OpsOrderScheme>();
        private readonly List<int> _lastDeliveredOrders = new List<int>();
        private readonly Dictionary<int, OpsOrderScheme> _ordersHistory = new Dictionary<int, OpsOrderScheme>();
        private Coroutine _delayedInitCallRoutine;
        private Coroutine _processRequestRoutine;
        private Coroutine _waitingForHealthApiRoutine;
        private bool _isSubscribed;
        private WebSocket _socket;
        private bool _isSocketOpened;
        private bool _isSocketClosed;
        private CloseEventArgs _onSocketCloseArgs;
        private readonly IGameSession _session;
        private readonly IOpsTokenProvider _opsToken;
        private bool _isHotOrderNeedsInstantDelivering;
        private int _hotDeliveredOrderId;

        // PORTED_RVA: 0x57fb540
        // PORTED_RVA: 0x57fb548
        public OpsState CurrentState { get; private set; }

        // PORTED_RVA: 0x57fb550
        public KefirOPS(PaymentsManagerSupervisor paymentsManagerSupervisorSupervisor, GameManager gameManager, OpsUrls urlsConfig, IOpsTokenProvider opsToken)
        {
            _paymentsManagerSupervisor = paymentsManagerSupervisorSupervisor;
            _gameManager = gameManager;
            _urlsConfig = urlsConfig;
            _session = _gameManager.GameSessionManager.CurrentSession;
            _opsToken = opsToken;
        }

        // PORTED_RVA: 0x57fb750
        public void Initialize()
        {
            Restart();
            Attach();
        }

        // PORTED_RVA: 0x57fb8b0
        // PORTED_RVA: 0x57fe720
        public async IAwaiter<(string key, string value)> GetAuthorizationHeader()
        {
            IEither<OpsTokenFailure, string> token = await _opsToken.GetToken();
            string tokenValue = token.IsRight ? token.AsRight : string.Empty;
            return ("Authorization", "Bearer " + tokenValue);
        }

        // PORTED_RVA: 0x57fb978
        private void OnKefirIdLinkChanged(PlayerIdentity identity)
        {
            if (_session.Identity.KefirIdLinked)
            {
                Restart();
                return;
            }
            CloseSocket(CloseStatusCode.Normal, "Disposing");
        }

        // PORTED_RVA: 0x57fbc4c
        private bool SocketIsAvailable()
        {
            if (PaymentsDebugFlags.BypassKefirBindingRequirement)
            {
                return true;
            }
            if (_session.Identity.KefirIdLinked)
            {
                return true;
            }
            bool googleAlternative = Platform.CurrentAndroid == Platform.Android.Google && _gameManager.PaymentsManagerSupervisor.Context.Model.IsAlternativeStoreAvailable;
            bool iosAlternative = Platform.CurrentMobile == Platform.Mobile.Ios && _gameManager.PaymentsManagerSupervisor.Context.Model.IsAlternativeStoreAvailable;
            return googleAlternative || iosAlternative || Platform.CurrentLdoePlatform == LdoePlatform.Pc;
        }

        // PORTED_RVA: 0x57fb768
        // PORTED_RVA: 0x57ff5a4
        private async void Restart()
        {
            IEither<OpsTokenFailure, string> token = await _opsToken.GetToken();
            if (token.IsLeft)
            {
                SetState(OpsState.Inactive);
                return;
            }
            if (!SocketIsAvailable())
            {
                SetState(OpsState.Inactive);
                return;
            }
            SetState(OpsState.Initing);
            CloseSocket(CloseStatusCode.Normal, "Disposing");
            _socket = new WebSocket(_urlsConfig.Socket, Array.Empty<string>());
            _socket.SetCredentials("User", token.AsRight, true);
            _socket.OnOpen += OnSocketOpen;
            _socket.OnClose += OnSocketClose;
            _socket.OnMessage += OnSocketMessage;
            _socket.OnError += OnSocketError;
            if (_socket.ReadyState != WebSocketState.Open)
            {
                _isSubscribed = false;
                _socket.ConnectAsync();
            }
        }

        // PORTED_RVA: 0x57fbfc4
        private void OnSocketOpen(object sender, EventArgs args)
        {
            _isSocketOpened = true;
        }

        // PORTED_RVA: 0x57fbfd0
        private void OnSocketClose(object sender, CloseEventArgs args)
        {
            _onSocketCloseArgs = args;
            _isSocketClosed = true;
        }

        // PORTED_RVA: 0x57fbff8
        private void OnSocketError(object sender, ErrorEventArgs args)
        {
        }

        // PORTED_RVA: 0x57fbffc
        // PORTED_RVA: 0x57fe014
        private void OnSocketMessage(object sender, MessageEventArgs args)
        {
            string data = args.Data;
            if (!_isSubscribed)
            {
                IDictionary<string, object> root = (IDictionary<string, object>)JSON.Parse(data);
                IDictionary<string, object> payload = (IDictionary<string, object>)root["payload"];
                IDictionary<string, object> innerData = (IDictionary<string, object>)payload["data"];
                _isSubscribed = innerData["action"].ToString().Equals("subscribed");
                return;
            }
            IDictionary<string, object> messageDict = (IDictionary<string, object>)JSON.Parse(data);
            IDictionary<string, object> payloadDict = (IDictionary<string, object>)JSON.Parse(messageDict["payload"].ToString());
            _ = payloadDict["player_id"].ToString();
            string sku = payloadDict.GetString("sku", "");
            string provider = payloadDict.GetString("provider", "");
            string providerOrderId = payloadDict.GetString("provider_order_id", "");
            string payloadStr = messageDict.GetString("payload", "");
            string signature = messageDict.GetString("signature", "");
            string idStr = messageDict.GetString("id", "");
            int id = int.Parse(idStr);
            OpsOrderScheme opsOrder = new OpsOrderScheme(sku, payloadStr, signature, idStr, provider, providerOrderId);
            if (_ordersToDeliver.TryAdd(id, opsOrder))
            {
                _ordersHistory[id] = opsOrder;
            }
            HotDeliveredOrderArrived?.Invoke(payloadDict, opsOrderId =>
            {
                _hotDeliveredOrderId = opsOrderId;
                _isHotOrderNeedsInstantDelivering = true;
            });
        }

        // PORTED_RVA: 0x57fc684
        [UsedImplicitly]
        public ValueTuple<bool, OpsOrderScheme> CheckIfDelivered(string orderId, Func<string, OpsOrderScheme, bool> arrivedOrderComparator)
        {
            foreach (KeyValuePair<int, OpsOrderScheme> kvp in _ordersHistory)
            {
                OpsOrderScheme order = kvp.Value;
                if (arrivedOrderComparator(orderId, order))
                {
                    return new ValueTuple<bool, OpsOrderScheme>(true, order);
                }
            }
            return new ValueTuple<bool, OpsOrderScheme>(false, null);
        }

        // PORTED_RVA: 0x57fc890
        // PORTED_RVA: 0x57fe024
        [UsedImplicitly]
        public void FinishOrderWaiting(int orderId)
        {
            _isHotOrderNeedsInstantDelivering = true;
            _hotDeliveredOrderId = orderId;
            if (_ordersHistory.TryGetValue(orderId, out OpsOrderScheme order))
            {
                IDictionary<string, object> payloadDict = (IDictionary<string, object>)JSON.Parse(order.Receipt);
                HotDeliveredOrderArrived?.Invoke(payloadDict, deliveredOrderId =>
                {
                    _hotDeliveredOrderId = deliveredOrderId;
                    _isHotOrderNeedsInstantDelivering = true;
                });
            }
        }

        // PORTED_RVA: 0x57fc9f0
        private void OnSocketOpen()
        {
            _isSocketOpened = false;
            if (CurrentState == OpsState.Initing)
            {
                GetPendingOrders(false);
            }
        }

        // PORTED_RVA: 0x57fcb00
        private void OnSocketClose()
        {
            _isSocketClosed = false;
            if (_onSocketCloseArgs.Code == (ushort)CloseStatusCode.Normal)
            {
                return;
            }
            if (CurrentState == OpsState.Active || CurrentState == OpsState.WaitingForValidToken || CurrentState == OpsState.WaitingForHealthApi)
            {
                Restart();
                return;
            }
            if (CurrentState == OpsState.Initing)
            {
                SwitchUrl();
                DelayedRestart();
            }
        }

        // PORTED_RVA: 0x57fcc04
        private void OnSecondRateTick()
        {
            if (_isSocketOpened)
            {
                OnSocketOpen();
            }
            if (_isSocketClosed)
            {
                OnSocketClose();
            }
            foreach (int orderId in _lastDeliveredOrders)
            {
                _ordersToDeliver.Remove(orderId);
            }
            _lastDeliveredOrders.Clear();
            if (CurrentState != OpsState.Active || _ordersToDeliver.Count == 0 || !IsProductsReady())
            {
                return;
            }
            if (!IsPaying())
            {
                foreach (KeyValuePair<int, OpsOrderScheme> kvp in _ordersToDeliver)
                {
                    if (CurrentState != OpsState.Active)
                    {
                        break;
                    }
                    DeliverOrder(kvp.Value);
                }
            }
            else if (_isHotOrderNeedsInstantDelivering)
            {
                if (_ordersToDeliver.TryGetValue(_hotDeliveredOrderId, out OpsOrderScheme hotOrder))
                {
                    DeliverOrder(hotOrder);
                }
                _isHotOrderNeedsInstantDelivering = false;
            }
        }

        // PORTED_RVA: 0x57fd098
        private bool IsPaying()
        {
            if (_paymentsManagerSupervisor.Context == null)
            {
                return false;
            }
            return _paymentsManagerSupervisor.Context.Model.IsPaying;
        }

        // PORTED_RVA: 0x57fcf64
        private bool IsProductsReady()
        {
            if (_paymentsManagerSupervisor.Context == null)
            {
                return false;
            }
            return _paymentsManagerSupervisor.Context.Model.IsInitialized;
        }

        // PORTED_RVA: 0x57fd28c
        // PORTED_RVA: 0x57fe0a8
        public void GetXsollaPaymentToken(string projectId, Action<string> callback)
        {
            string encodedReturnUrl = "ldoexsolla://run".UrlEncode();
            UnityWebRequest request = UnityWebRequest.Get(_urlsConfig.XsollaToken + "?return_url=" + encodedReturnUrl);
            request.SetRequestHeader("x-xsolla-project", projectId);
            ProcessRequest(request, () =>
            {
                IDictionary<string, object> dict = (IDictionary<string, object>)JSON.Parse(request.downloadHandler.text);
                string token = dict["payment_token"].ToString();
                callback(token);
            });
        }

        // PORTED_RVA: 0x57fca0c
        // PORTED_RVA: 0x57fe210
        private void GetPendingOrders(bool isSocketFailed)
        {
            UnityWebRequest request = UnityWebRequest.Get(_urlsConfig.PendingOrders);
            ProcessRequest(request, () =>
            {
                IList<object> rawOrders = (IList<object>)JSON.Parse(request.downloadHandler.text);
                foreach (OpsOrderScheme opsOrder in GetOpsOrders(rawOrders))
                {
                    int transactionId = opsOrder.GetTransactionIdAsInt();
                    if (_ordersToDeliver.TryAdd(transactionId, opsOrder))
                    {
                        _ordersHistory[transactionId] = opsOrder;
                    }
                }
                SetState(OpsState.Active);
            });
        }

        // PORTED_RVA: 0x57fd454
        // PORTED_RVA: 0x57fecd0
        private IEnumerable<OpsOrderScheme> GetOpsOrders(IList<object> opsOrdersRaw)
        {
            foreach (object rawOrder in opsOrdersRaw)
            {
                yield return GetOpsOrder((IDictionary<string, object>)rawOrder);
            }
        }

        // PORTED_RVA: 0x57fd524
        private OpsOrderScheme GetOpsOrder(IDictionary<string, object> opsOrderNode)
        {
            string payload = opsOrderNode.GetString("payload", "");
            IDictionary<string, object> payloadDict = (IDictionary<string, object>)JSON.Parse(payload);
            string sku = payloadDict.GetString("sku", "");
            string signature = opsOrderNode.GetString("signature", "");
            string id = opsOrderNode.GetString("id", "");
            string provider = payloadDict.GetString("provider", "");
            string providerOrderId = payloadDict.GetString("provider_order_id", "");
            return new OpsOrderScheme(sku, payload, signature, id, provider, providerOrderId);
        }

        // PORTED_RVA: 0x57fcbbc
        private void DelayedRestart()
        {
            _delayedInitCallRoutine = _gameManager.StartCoroutine(DelayedInitCall(_reconnectSocketInterval));
        }

        // PORTED_RVA: 0x57fd744
        // PORTED_RVA: 0x57fe620
        private IEnumerator DelayedInitCall(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            Restart();
        }

        // PORTED_RVA: 0x57fd408
        private void ProcessRequest(UnityWebRequest request, Action onSuccess = null)
        {
            _processRequestRoutine = _gameManager.StartCoroutine(ProcessRequestRoutine(request, onSuccess));
        }

        // PORTED_RVA: 0x57fd7e8
        // PORTED_RVA: 0x57ff168
        private IEnumerator ProcessRequestRoutine(UnityWebRequest request, Action onSuccess = null)
        {
            IEnumeratorResultContainer<IEither<OpsTokenFailure, string>> tokenContainer = new IEnumeratorResultContainer<IEither<OpsTokenFailure, string>>();
            yield return _opsToken.GetToken().WaitByRoutine(tokenContainer);
            IEither<OpsTokenFailure, string> token = tokenContainer.GetResult();
            string tokenValue = token.IsRight ? token.AsRight : string.Empty;
            request.SetRequestHeader("Authorization", "Bearer " + tokenValue);
            if (request.uploadHandler != null && request.uploadHandler.data != null)
            {
                _ = Encoding.UTF8.GetString(request.uploadHandler.data);
            }
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                onSuccess?.Invoke();
                yield break;
            }
            if (request.responseCode == 401L)
            {
                StartWaitingForValidToken();
                yield break;
            }
            if (IsUnreachable(request))
            {
                SwitchUrl();
            }
            StartWaitingForHealthApi();
        }

        // PORTED_RVA: 0x57fd8ac
        private static bool IsUnreachable(UnityWebRequest request)
        {
            if (request.result == UnityWebRequest.Result.ConnectionError)
            {
                return true;
            }
            long code = request.responseCode;
            return code == 403L || code == 404L;
        }

        // PORTED_RVA: 0x57fcb6c
        private void SwitchUrl()
        {
            if (_urlsConfig.Count < 2)
            {
                return;
            }
            _ = _urlsConfig.Current;
            _urlsConfig.SwitchToNext();
        }

        // PORTED_RVA: 0x57fd8f4
        private void StartWaitingForHealthApi()
        {
            SetState(OpsState.WaitingForHealthApi);
            _waitingForHealthApiRoutine = _gameManager.StartCoroutine(WaitingForHealthApiRoutine());
        }

        // PORTED_RVA: 0x57fd950
        // PORTED_RVA: 0x57ffe8c
        private IEnumerator WaitingForHealthApiRoutine()
        {
            while (true)
            {
                UnityWebRequest request = UnityWebRequest.Get(_urlsConfig.ApiHealth);
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    DelayedRestart();
                    yield break;
                }
                if (IsUnreachable(request))
                {
                    SwitchUrl();
                }
                yield return new WaitForSeconds(_healthApiPendingInterval);
            }
        }

        // PORTED_RVA: 0x57fd9e4
        // PORTED_RVA: 0x57ffd8c
        private async void StartWaitingForValidToken()
        {
            SetState(OpsState.WaitingForValidToken);
            if (_previousState == OpsState.Active)
            {
                SetState(OpsState.Active);
            }
            else
            {
                DelayedRestart();
            }
        }

        // PORTED_RVA: 0x57fd944
        private void SetState(OpsState state)
        {
            _previousState = CurrentState;
            CurrentState = state;
        }

        // PORTED_RVA: 0x57fd1cc
        private void DeliverOrder(OpsOrderScheme opsOrder)
        {
            _lastDeliveredOrders.Add(opsOrder.GetTransactionIdAsInt());
            _paymentsManagerSupervisor.RegisterOpsPurchase(opsOrder);
        }

        // PORTED_RVA: 0x57fdab4
        // PORTED_RVA: 0x57fe0a4
        public void ConsumeOrder(string orderId)
        {
            if (!int.TryParse(orderId, out int parsedId))
            {
                return;
            }
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload.Add("orders", new int[] { parsedId });
            string json = JSON.ToJSON(payload);
            UnityWebRequest request = UnityWebRequest.Post(_urlsConfig.Consume, json, "application/json");
            ProcessRequest(request, () => { });
        }

        // PORTED_RVA: 0x57fba4c
        private void CloseSocket(CloseStatusCode code, string reason)
        {
            if (_socket == null)
            {
                return;
            }
            _socket.OnOpen -= OnSocketOpen;
            _socket.OnClose -= OnSocketClose;
            _socket.OnMessage -= OnSocketMessage;
            _socket.OnError -= OnSocketError;
            _socket.Close(code, reason);
            _socket = null;
        }

        // PORTED_RVA: 0x57fdcf0
        private void StopCoroutine(Coroutine coroutine)
        {
            if (coroutine != null)
            {
                _gameManager.StopCoroutine(coroutine);
            }
        }

        // PORTED_RVA: 0x57fb810
        private void Attach()
        {
            _gameManager.ModelView.SecondsRateModelView.OnTick += OnSecondRateTick;
            AttachOauth();
        }

        // PORTED_RVA: 0x57fdd10
        private void AttachOauth()
        {
            _session.IdentityChanged += OnKefirIdLinkChanged;
        }

        // PORTED_RVA: 0x57fde04
        private void Detach()
        {
            _gameManager.ModelView.SecondsRateModelView.OnTick -= OnSecondRateTick;
            DetachOauth();
        }

        // PORTED_RVA: 0x57fdea4
        private void DetachOauth()
        {
            _session.IdentityChanged -= OnKefirIdLinkChanged;
        }

        // PORTED_RVA: 0x57fdf98
        [Conditional("LDOE_LOGS")]
        private void Log(string text)
        {
        }

        // PORTED_RVA: 0x57fdf9c
        [Conditional("LDOE_LOGS")]
        private void LogError(string text)
        {
        }

        // PORTED_RVA: 0x57fdfa0
        public void Dispose()
        {
            Detach();
            SetState(OpsState.Disposing);
            StopCoroutine(_delayedInitCallRoutine);
            StopCoroutine(_processRequestRoutine);
            StopCoroutine(_waitingForHealthApiRoutine);
            CloseSocket(CloseStatusCode.Normal, "Disposing");
        }
    }
}
