// PORTED_CLASS: Models.Message.UdpRefillEquipmentSetMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpRefillEquipmentSetMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        // PORTED_RVA: 0x8b1f59c
        public UdpRefillEquipmentSetMessage() : base("udp_refill_equipment_set_party")
        {
        }
    }
}
