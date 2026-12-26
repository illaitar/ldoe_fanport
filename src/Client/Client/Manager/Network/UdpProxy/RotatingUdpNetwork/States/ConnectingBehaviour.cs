// PORTED_CLASS: Client.Manager.Network.UdpProxy.RotatingUdpNetwork.States.ConnectingBehaviour
using System;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Custom.Async;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Now;
using LdoeClient.Network;
using Models.BehaviourStateMachine.States;

namespace Client.Manager.Network.UdpProxy.RotatingUdpNetwork.States
{
    public class ConnectingBehaviour : IStateBehaviour<RotatingNetworkContext>
    {
        private readonly INetworkClientPeer _realPeer;
        private IAwaiter<IEither<(PeerConnectFail, string), Unit>> _connectAwaiter;

        // PORTED_RVA: 0x4d98ec0
        // PORTED_RVA: 0x4d98ec8
        public StateStatus Status { get; private set; } = StateStatus.None;

        // PORTED_RVA: 0x4d96d44
        public ConnectingBehaviour(INetworkClientPeer realPeer)
        {
            _realPeer = realPeer;
        }

        // PORTED_RVA: 0x4d98ed0
        public void Start(RotatingNetworkContext context, INow now)
        {
            Status = StateStatus.InProgress;
            _connectAwaiter = _realPeer.Connect(
                context.Hostname,
                context.IPAddress,
                context.Port,
                context.Destination,
                context.Peer,
                context.Token,
                context.DefaultPing);
        }

        // PORTED_RVA: 0x4d98fe8
        public void Update(RotatingNetworkContext context, INow now)
        {
            if (_connectAwaiter == null || !_connectAwaiter.IsCompleted || Status != StateStatus.InProgress)
            {
                return;
            }

            try
            {
                IEither<(PeerConnectFail, string), Unit> result = _connectAwaiter.GetResult();
                if (!result.IsLeft)
                {
                    Status = StateStatus.Succeeded;
                    return;
                }

                Status = IsFailRecoverable(result.AsLeft.Item1)
                    ? StateStatus.FailedRecoverable
                    : StateStatus.FailedTerminal;
                context.ConnectFailReason = result.AsLeft;
            }
            catch (Exception)
            {
                Status = StateStatus.FailedRecoverable;
            }
        }

        // PORTED_RVA: 0x4d99344
        public RotatingNetworkContext Complete(RotatingNetworkContext context, INow now)
        {
            _connectAwaiter = null;
            Status = StateStatus.None;
            return context;
        }

        // PORTED_RVA: 0x4d9936c
        public bool IsCompleted(RotatingNetworkContext context, INow now)
        {
            return Status == StateStatus.Succeeded ||
                   Status == StateStatus.FailedRecoverable ||
                   Status == StateStatus.FailedTerminal;
        }

        // PORTED_RVA: 0x4d99334
        private bool IsFailRecoverable(PeerConnectFail reason)
        {
            return reason != PeerConnectFail.ErrorReceived && reason != PeerConnectFail.AlreadyConnected;
        }
    }
}
