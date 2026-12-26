// PORTED_CLASS: LdoeClient.Models.RequestReceiverController
using System.Collections.Generic;
using LdoeClient.Controllers;
using LdoeClient.Controllers.UdpEventGenerator;
using LdoeClient.Controllers.UdpRequestReceiver;

namespace LdoeClient.Models
{
    public class RequestReceiverController : Controller
    {
        private readonly List<IUdpEventGenerator> _eventGenerators;
        private readonly IUdpRequestReceiver _udpRequestReceiver;

        // PORTED_RVA: 0x89486e0
        public RequestReceiverController(List<IUdpEventGenerator> eventGenerators)
        {
            _eventGenerators = eventGenerators;
            _udpRequestReceiver = new UdpRequestReceiver();
        }

        // PORTED_RVA: 0x8948768
        public void Receive()
        {
            _udpRequestReceiver.Receive();
        }

        // PORTED_RVA: 0x894880c
        public override void Activate()
        {
            foreach (IUdpEventGenerator eventGenerator in _eventGenerators)
            {
                _udpRequestReceiver.Register(eventGenerator);
            }
        }

        // PORTED_RVA: 0x89489b8
        public override void Deactivate()
        {
            foreach (IUdpEventGenerator eventGenerator in _eventGenerators)
            {
                _udpRequestReceiver.Unregister(eventGenerator);
            }
        }
    }
}
