// PORTED_CLASS: Models.Message.UdpRejectInviteMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpRejectInviteMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        // PORTED_RVA: 0x8b1f634
        public UdpRejectInviteMessage() : base("udp_reject_invite")
        {
        }
    }
}
