// PORTED_CLASS: Models.PartyRoom.UdpUserStartPartyWaitingRoom
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.PartyRoom
{
    public class UdpUserStartPartyWaitingRoom : Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        private readonly StringProperty _cluster = new StringProperty("c");

        // PORTED_RVA: 0x8b15d78
        public UdpUserStartPartyWaitingRoom(string cluster)
            : base("udp_start_party_waiting_room")
        {
            AddProperties();
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b15e60
        private void AddProperties()
        {
            _data.AddProperty(_cluster);
        }
    }
}
