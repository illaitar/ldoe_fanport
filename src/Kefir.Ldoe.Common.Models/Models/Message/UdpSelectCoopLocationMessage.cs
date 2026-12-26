// PORTED_CLASS: Models.Message.UdpSelectCoopLocationMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpSelectCoopLocationMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        private readonly StringProperty _locationId = new StringProperty("l");

        // PORTED_RVA: 0x8b1f680
        public UdpSelectCoopLocationMessage(string locationId) : base("udp_select_coop_location_message")
        {
            AddProperties();
            _locationId.Value = locationId;
        }

        // PORTED_RVA: 0x8b1f768
        private void AddProperties()
        {
            _data.AddProperty(_locationId);
        }
    }
}
