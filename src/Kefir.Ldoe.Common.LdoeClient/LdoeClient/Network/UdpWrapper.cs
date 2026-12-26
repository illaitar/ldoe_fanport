// PORTED_CLASS: LdoeClient.Network.UdpWrapper
using System;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Custom.Async;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Utils;

namespace LdoeClient.Network
{
    public abstract class UdpWrapper : IUdpWrapper
    {
        // PORTED_RVA: 0x8942290
        // PORTED_RVA: 0x894232c
        public event Action Connecting;

        // PORTED_RVA: 0x89423c8
        // PORTED_RVA: 0x8942478
        public event Action<string> Closed;

        // PORTED_RVA: 0x8942528
        // PORTED_RVA: 0x89425c4
        public event Action Authorized;

        // PORTED_RVA: 0x8942660
        // PORTED_RVA: 0x89426fc
        public event Action Disconnected;

        // PORTED_RVA: 0x8942798
        // PORTED_RVA: 0x8942848
        public event Action<IValue, ICallbacks> RequestReceived;

        // PORTED_RVA: 0x89428f8
        // PORTED_RVA: 0x89429a8
        public event Action<int> LatencyUpdated;

        public abstract INetworkStatistic Statistic { get; }
        public abstract bool IsAuthenticated { get; }
        public abstract string Connection { get; }
        public abstract NetworkClientConnectState ConnectState { get; }

        public abstract void SendMessage(IMessage message, ICallbacks callbacks);
        public abstract void SendUnreliableMessage(IMessage message);
        public abstract IAwaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>> Connect(string address, int port, string destination, string peer, string token, int defaultPing);
        public abstract void Reconnect();
        public abstract void Close(string reason);
        public abstract void CloseNow(string reason);
        public abstract bool IsConnectionParamsEquals(string address, int port, string token);

        // PORTED_RVA: 0x8942a58
        protected void CallConnecting()
        {
            Connecting?.Invoke();
        }

        // PORTED_RVA: 0x8942a74
        protected void CallClosed(string reason)
        {
            Closed?.Invoke(reason);
        }

        // PORTED_RVA: 0x8942a90
        protected void CallAuthorized()
        {
            Authorized?.Invoke();
        }

        // PORTED_RVA: 0x8942aac
        protected void CallDisconnected()
        {
            Disconnected?.Invoke();
        }

        // PORTED_RVA: 0x8942ac8
        protected void CallRequestReceived(IValue value, ICallbacks callbacks)
        {
            RequestReceived?.Invoke(value, callbacks);
        }

        // PORTED_RVA: 0x8942ae4
        protected void CallLatencyUpdated(int latency)
        {
            LatencyUpdated?.Invoke(latency);
        }

        // PORTED_RVA: 0x8942b00
        protected UdpWrapper()
        {
        }
    }
}
