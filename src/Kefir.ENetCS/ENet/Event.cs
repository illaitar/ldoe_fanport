// PORTED_CLASS: ENet.Event
using ENetCS.NativeStructs;

namespace ENet
{
    public unsafe struct Event
    {
        internal ENetEvent _event;

        public byte ChannelID
        {
            // PORTED_RVA: 0x88af950
            get => _event.channelID;
        }

        public Packet Packet
        {
            // PORTED_RVA: 0x88af958
            get => new Packet(_event.packet);
        }

        public Peer Peer
        {
            // PORTED_RVA: 0x88af960
            get => new Peer(_event.peer);
        }

        public EventType Type
        {
            // PORTED_RVA: 0x88af968
            get => _event.type;
        }

        // PORTED_RVA: 0x88af944
        public Event(ENetEvent @event)
        {
            _event = @event;
        }
    }
}
