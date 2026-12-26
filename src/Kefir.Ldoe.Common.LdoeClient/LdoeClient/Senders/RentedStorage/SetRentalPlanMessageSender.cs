// PORTED_CLASS: LdoeClient.Senders.RentedStorage.SetRentalPlanMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.RentedStorage;

namespace LdoeClient.Senders.RentedStorage
{
    public class SetRentalPlanMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8928ad4
        public SetRentalPlanMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8928b04
        public void Send(string storage, string plan, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SetRentalPlanMessage(storage, plan), callbacks);
        }
    }
}
