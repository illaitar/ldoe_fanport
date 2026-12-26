// PORTED_CLASS: LdoeClient.Senders.RentedStorage.SetRestRentTimeCheatSender
using LdoeClient.Network;
using LdoeClient.Senders.Base;

namespace LdoeClient.Senders.RentedStorage
{
    public class SetRestRentTimeCheatSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8928bfc
        public SetRestRentTimeCheatSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }
    }
}
