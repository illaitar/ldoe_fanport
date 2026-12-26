// PORTED_CLASS: LdoeClient.Senders.Apartment.LikeApartmentMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Apartment;

namespace LdoeClient.Senders.Apartment
{
    public class LikeApartmentMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8937948
        public LikeApartmentMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8937978
        public void Send(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new LikeApartmentMessage(), callbacks);
        }
    }
}
