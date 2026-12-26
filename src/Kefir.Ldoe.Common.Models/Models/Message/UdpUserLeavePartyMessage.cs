// PORTED_CLASS: Models.Message.UdpUserLeavePartyMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpUserLeavePartyMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        // PORTED_RVA: 0x8b1ff5c
        public UdpUserLeavePartyMessage() : base("udp_leave_party")
        {
        }
    }
}
