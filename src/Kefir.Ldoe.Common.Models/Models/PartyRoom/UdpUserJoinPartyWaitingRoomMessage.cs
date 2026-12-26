// PORTED_CLASS: Models.PartyRoom.UdpUserJoinPartyWaitingRoomMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.PartyRoom
{
    public class UdpUserJoinPartyWaitingRoomMessage : Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        private readonly StringProperty _cluster = new StringProperty("c");

        // PORTED_RVA: 0x8b15c4c
        public UdpUserJoinPartyWaitingRoomMessage(string cluster)
            : base("udp_join_party_waiting_room")
        {
            _cluster.Value = cluster;
            _data.AddProperty(_cluster);
        }
    }
}
