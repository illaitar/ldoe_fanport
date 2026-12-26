// PORTED_CLASS: Models.Message.UdpUserAcceptBattleInviteMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpUserAcceptBattleInviteMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        // PORTED_RVA: 0x8b1f940
        public UdpUserAcceptBattleInviteMessage() : base("udp_accept_battle_invite")
        {
        }
    }
}
