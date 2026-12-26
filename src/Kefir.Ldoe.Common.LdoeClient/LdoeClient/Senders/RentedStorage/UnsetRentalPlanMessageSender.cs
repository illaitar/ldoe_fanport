// PORTED_CLASS: LdoeClient.Senders.RentedStorage.UnsetRentalPlanMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.RentedStorage;

namespace LdoeClient.Senders.RentedStorage
{
    public class UnsetRentalPlanMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8928c2c
        public UnsetRentalPlanMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8928c5c
        public void Send(string storage, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new UnsetRentalPlanMessage(storage), callbacks);
        }
    }
}
