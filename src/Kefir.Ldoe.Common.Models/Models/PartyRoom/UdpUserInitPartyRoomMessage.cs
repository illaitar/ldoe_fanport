// PORTED_CLASS: Models.PartyRoom.UdpUserInitPartyRoomMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.PartyRoom
{
    public class UdpUserInitPartyRoomMessage : Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        // PORTED_RVA: 0x8b15c00
        public UdpUserInitPartyRoomMessage()
            : base("udp_init_party_room")
        {
        }
    }
}
