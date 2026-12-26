// PORTED_CLASS: Models.Message.UdpUserStartPartyBattleMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpUserStartPartyBattleMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        private readonly StringProperty _cluster = new StringProperty("c");

        // PORTED_RVA: 0x8b1ffa8
        public UdpUserStartPartyBattleMessage(string cluster) : base("udp_start_party_battle")
        {
            _cluster.Value = cluster;
            AddProperties();
        }

        // PORTED_RVA: 0x8b20090
        private void AddProperties()
        {
            _data.AddProperty(_cluster);
        }
    }
}
