// PORTED_CLASS: LdoeClient.Controllers.UdpEventGenerator.UdpEventGenerator
using System;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Controllers.UdpEvent;
using LdoeClient.Network;
using Models.Extensions;

namespace LdoeClient.Controllers.UdpEventGenerator
{
    public abstract class UdpEventGenerator : IUdpEventGenerator
    {
        private readonly IUdpWrapper _udpWrapper;

        // PORTED_RVA: 0x8a779b0
        // PORTED_RVA: 0x8a77a4c
        public event UdpEventGeneratorHandler Generated;

        // PORTED_RVA: 0x8a747f0
        protected UdpEventGenerator(IUdpWrapper udpWrapper)
        {
            _udpWrapper = udpWrapper;
        }

        // PORTED_RVA: 0x8a77ae8
        public void Activate()
        {
            _udpWrapper.RequestReceived += OnUdpRequestReceived;
            _udpWrapper.Disconnected += OnUdpDisconnected;
            _udpWrapper.Closed += OnUdpClosed;
        }

        // PORTED_RVA: 0x8a77d3c
        public void Deactivate()
        {
            _udpWrapper.RequestReceived -= OnUdpRequestReceived;
            _udpWrapper.Disconnected -= OnUdpDisconnected;
            _udpWrapper.Closed -= OnUdpClosed;
        }

        // PORTED_RVA: 0x8a77f90
        private void OnUdpRequestReceived(IValue value, ICallbacks callbacks)
        {
            IUdpEvent udpEvent = BuildRequestUdpEvent(RequestHandle, value);
            callbacks.Ack(ValueExtensions.Consts.Ok);
            CallGenerated(udpEvent);
        }

        // PORTED_RVA: 0x8a78170
        private void OnUdpDisconnected()
        {
            IUdpEvent udpEvent = BuildDisconnectedUdpEvent(DisconnectHandle);
            CallGenerated(udpEvent);
        }

        // PORTED_RVA: 0x8a78260
        private void OnUdpClosed(string reason)
        {
            IUdpEvent udpEvent = BuildClosedUdpEvent(CloseHandle, reason);
            CallGenerated(udpEvent);
        }

        protected abstract void RequestHandle(IValue value);

        protected abstract void DisconnectHandle();

        protected abstract void CloseHandle(string reason);

        // PORTED_RVA: 0x8a780e8
        private IUdpEvent BuildRequestUdpEvent(Action<IValue> action, IValue value)
        {
            return new RequestUdpEvent(action, value);
        }

        // PORTED_RVA: 0x8a78204
        private IUdpEvent BuildDisconnectedUdpEvent(Action action)
        {
            return new DisconnectedUdpEvent(action);
        }

        // PORTED_RVA: 0x8a78308
        private IUdpEvent BuildClosedUdpEvent(Action<string> action, string reason)
        {
            return new ClosedUdpEvent(action, reason);
        }

        // PORTED_RVA: 0x8a78154
        private void CallGenerated(IUdpEvent udpEvent)
        {
            Generated?.Invoke(udpEvent);
        }
    }
}
