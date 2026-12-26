// PORTED_CLASS: TcpSocketClient.TcpSocketPeer
using System;
using Framework.Legacy.Core.Queue;
using Framework.Legacy.Udp.TransportPeer;
using WebSocketSharp;

namespace TcpSocketClient
{
    public class TcpSocketPeer : ITransportPeer
    {
        private readonly string _host;
        private readonly string _port;
        private WebSocket _webSocket;
        private IQueue<Action> _commands = new LockFreeQueue<Action>();

        // PORTED_RVA: 0x8c4e214
        // PORTED_RVA: 0x8c4e2b0
        public event TransportPeerConnectedHandler Connected;

        // PORTED_RVA: 0x8c4e34c
        // PORTED_RVA: 0x8c4e3e8
        public event TransportPeerDisconnectedHandler Disconnected;

        // PORTED_RVA: 0x8c4e484
        // PORTED_RVA: 0x8c4e520
        public event TransportPeerQualityUpdatedHandler QualityUpdated;

        // PORTED_RVA: 0x8c4e5bc
        // PORTED_RVA: 0x8c4e658
#pragma warning disable CS0067
        public event TransportPeerStatisticUpdatedHandler StatisticUpdated;
#pragma warning restore CS0067

        // PORTED_RVA: 0x8c4e6f4
        // PORTED_RVA: 0x8c4e790
        public event TransportPeerReceivedHandler Received;

        // PORTED_RVA: 0x8c4e82c
        // PORTED_RVA: 0x8c4e8c8
        public event TransportPeerReceivedHandler UnreliableReceived;

        // PORTED_RVA: 0x8c4dc9c
        public TcpSocketPeer(string host, string port)
        {
            _host = host;
            _port = port;
        }

        // PORTED_RVA: 0x8c4e964
        public void Connect()
        {
            if (_webSocket != null && _webSocket.IsAlive)
            {
                _webSocket.Close();
            }

            _webSocket = new WebSocket("ws://" + _host + ":" + _port + "/");
            Attach();
            _webSocket.ConnectAsync();
        }

        // PORTED_RVA: 0x8c4deb0
        public void Disconnect()
        {
            if (_webSocket.IsAlive)
            {
                _webSocket.Close();
            }
        }

        // PORTED_RVA: 0x8c4ed38
        public void DisconnectNow()
        {
            if (_webSocket.IsAlive)
            {
                _webSocket.Close();
            }
        }

        // PORTED_RVA: 0x8c4ed74
        // PORTED_RVA: 0x8c4f70c
        public void Send(byte[] bytes)
        {
            byte[] array = new byte[bytes.Length + 1];
            array[0] = 0;
            Array.Copy(bytes, 0, array, 1, bytes.Length);
            try
            {
                _webSocket.SendAsync(array, Completed);
            }
            catch (Exception)
            {
                Detach();
                _commands.Enqueue(() => Disconnected?.Invoke(this));
            }
        }

        // PORTED_RVA: 0x8c4f108
        public void UnreliableSend(byte[] bytes)
        {
            byte[] array = new byte[bytes.Length + 1];
            array[0] = 1;
            Array.Copy(bytes, 0, array, 1, bytes.Length);
            _webSocket.SendAsync(array, Completed);
        }

        // PORTED_RVA: 0x8c4e110
        public void Update()
        {
            while (_commands.Dequeue(out Action action))
            {
                action?.Invoke();
            }

            QualityUpdated?.Invoke(this, 100, 0f, 1400);
        }

        // PORTED_RVA: 0x8c4f200
        private void Completed(bool obj)
        {
        }

        // PORTED_RVA: 0x8c4eb94
        private void Attach()
        {
            _webSocket.OnMessage += WebSocketOnOnMessage;
            _webSocket.OnError += WebSocketOnOnError;
            _webSocket.OnClose += WebSocketOnOnClose;
            _webSocket.OnOpen += WebSocketOnOnOpen;
        }

        // PORTED_RVA: 0x8c4ef64
        private void Detach()
        {
            _webSocket.OnMessage -= WebSocketOnOnMessage;
            _webSocket.OnError -= WebSocketOnOnError;
            _webSocket.OnClose -= WebSocketOnOnClose;
            _webSocket.OnOpen -= WebSocketOnOnOpen;
        }

        // PORTED_RVA: 0x8c4f204
        // PORTED_RVA: 0x8c4f72c
        private void WebSocketOnOnOpen(object sender, EventArgs e)
        {
            _commands.Enqueue(() => Connected?.Invoke(this));
        }

        // PORTED_RVA: 0x8c4f2f4
        // PORTED_RVA: 0x8c4f74c
        private void WebSocketOnOnClose(object sender, CloseEventArgs e)
        {
            Detach();
            _commands.Enqueue(() => Disconnected?.Invoke(this));
        }

        // PORTED_RVA: 0x8c4f3ec
        // PORTED_RVA: 0x8c4f76c
        private void WebSocketOnOnError(object sender, ErrorEventArgs e)
        {
            Detach();
            _commands.Enqueue(() => Disconnected?.Invoke(this));
        }

        // PORTED_RVA: 0x8c4f4e4
        // PORTED_RVA: 0x8c4f78c
        // PORTED_RVA: 0x8c4f7c0
        private void WebSocketOnOnMessage(object sender, MessageEventArgs e)
        {
            byte[] rawData = e.RawData;
            byte[] receiveBytes = new byte[rawData.Length - 1];
            byte packetType = rawData[0];
            Array.Copy(rawData, 1, receiveBytes, 0, receiveBytes.Length);
            if (packetType == 0)
            {
                _commands.Enqueue(() => Received?.Invoke(this, receiveBytes));
            }
            else
            {
                _commands.Enqueue(() => UnreliableReceived?.Invoke(this, receiveBytes));
            }
        }
    }
}
