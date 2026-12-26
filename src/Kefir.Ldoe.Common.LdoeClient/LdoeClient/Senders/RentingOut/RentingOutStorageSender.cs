// PORTED_CLASS: LdoeClient.Senders.RentingOut.RentingOutStorageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.RentedStorage;

namespace LdoeClient.Senders.RentingOut
{
    public class RentingOutStorageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x89288dc
        public RentingOutStorageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892890c
        public void SendUpgradePlan(string plan, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new UpgradeRentedOutStorageMessage(plan), callbacks);
        }

        // PORTED_RVA: 0x89289f4
        public void SendClaim(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ClaimRentedOutStorageMessage(), callbacks);
        }
    }
}
