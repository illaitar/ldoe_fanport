// PORTED_CLASS: Models.Message.UdpRejectBattleInviteMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpRejectBattleInviteMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        // PORTED_RVA: 0x8b1f5e8
        public UdpRejectBattleInviteMessage() : base("udp_reject_battle_invite")
        {
        }
    }
}
