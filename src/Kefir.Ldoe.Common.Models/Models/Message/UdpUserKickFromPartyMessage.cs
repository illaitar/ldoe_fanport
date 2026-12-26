// PORTED_CLASS: Models.Message.UdpUserKickFromPartyMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpUserKickFromPartyMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        private readonly StringProperty _name = new StringProperty("name");
        private readonly LongProperty _index = new LongProperty("index", 0L);

        // PORTED_RVA: 0x8b1fd24
        public UdpUserKickFromPartyMessage(string name, long index) : base("udp_kick_from_party")
        {
            AddProperties();
            _name.Value = name;
            _index.Value = index;
        }

        // PORTED_RVA: 0x8b1fe98
        private void AddProperties()
        {
            _data.AddProperty(_name);
            _data.AddProperty(_index);
        }
    }
}
