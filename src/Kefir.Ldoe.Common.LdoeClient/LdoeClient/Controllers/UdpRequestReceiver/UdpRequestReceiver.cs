// PORTED_CLASS: LdoeClient.Controllers.UdpRequestReceiver.UdpRequestReceiver
using System.Collections.Generic;
using LdoeClient.Controllers.UdpEvent;
using LdoeClient.Controllers.UdpEventGenerator;

namespace LdoeClient.Controllers.UdpRequestReceiver
{
    public class UdpRequestReceiver : IUdpRequestReceiver
    {
        private readonly IList<IUdpEvent> _generatedUdpEvents = new List<IUdpEvent>();
        private readonly IList<IUdpEvent> _udpEvents = new List<IUdpEvent>();

        // PORTED_RVA: 0x8a739bc
        public void Register(IUdpEventGenerator udpEventGenerator)
        {
            udpEventGenerator.Generated += OnUdpEventGenerated;
            udpEventGenerator.Activate();
        }

        // PORTED_RVA: 0x8a73c0c
        public void Unregister(IUdpEventGenerator udpEventGenerator)
        {
            udpEventGenerator.Deactivate();
            udpEventGenerator.Generated -= OnUdpEventGenerated;
        }

        // PORTED_RVA: 0x8a73d58
        public void Receive()
        {
            _udpEvents.Clear();
            foreach (IUdpEvent generatedEvent in _generatedUdpEvents)
            {
                _udpEvents.Add(generatedEvent);
            }
            _generatedUdpEvents.Clear();
            foreach (IUdpEvent udpEvent in _udpEvents)
            {
                udpEvent.Execute();
            }
        }

        // PORTED_RVA: 0x8a743b0
        private void OnUdpEventGenerated(IUdpEvent udpEvent)
        {
            _generatedUdpEvents.Add(udpEvent);
        }

        // PORTED_RVA: 0x8a7445c
        public UdpRequestReceiver()
        {
        }
    }
}
