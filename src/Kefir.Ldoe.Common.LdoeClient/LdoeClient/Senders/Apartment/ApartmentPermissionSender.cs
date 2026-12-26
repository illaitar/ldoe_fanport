// PORTED_CLASS: LdoeClient.Senders.Apartment.ApartmentPermissionSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.ApartmentBattlePlayerType;
using Models.Message.Apartment;

namespace LdoeClient.Senders.Apartment
{
    public class ApartmentPermissionSender : SingleMessageSender
    {
        // PORTED_RVA: 0x8936208
        public ApartmentPermissionSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8936238
        public void Send(ApartmentBattlePlayerType type, ICallbacks callbacks)
        {
            if (!CanSend)
            {
                callbacks.Fail(new StringValue("still_requesting"));
                return;
            }

            _isRequesting = true;
            _wrapper.SendMessage(new SetApartmentPermissionsMessage(type), new ProxyCallbacks(OnComplete, OnFail, callbacks));
        }
    }
}
