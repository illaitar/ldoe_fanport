// PORTED_CLASS: Models.Message.UdpUserAcceptInviteMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpUserAcceptInviteMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        private readonly StringProperty _cluster = new StringProperty("c");

        // PORTED_RVA: 0x8b1f98c
        public UdpUserAcceptInviteMessage(string cluster) : base("udp_accept_invite")
        {
            _cluster.Value = cluster;
            AddProperties();
        }

        // PORTED_RVA: 0x8b1fa74
        private void AddProperties()
        {
            _data.AddProperty(_cluster);
        }
    }
}
