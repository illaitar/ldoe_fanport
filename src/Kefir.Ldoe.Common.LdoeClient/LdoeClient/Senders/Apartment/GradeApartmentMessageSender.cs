// PORTED_CLASS: LdoeClient.Senders.Apartment.GradeApartmentMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Apartment;

namespace LdoeClient.Senders.Apartment
{
    public class GradeApartmentMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8937838
        public GradeApartmentMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8937868
        public void Send(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ApartmentGradeMessage(), callbacks);
        }
    }
}
