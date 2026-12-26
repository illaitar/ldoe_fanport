// PORTED_CLASS: Models.Message.UdpTakeEquipmentSetMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpTakeEquipmentSetMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        private readonly StringProperty _setId = new StringProperty("i");

        // PORTED_RVA: 0x8b1f7e0
        public UdpTakeEquipmentSetMessage(string setId) : base("udp_take_equipment_set_party")
        {
            AddProperties();
            _setId.Value = setId;
        }

        // PORTED_RVA: 0x8b1f8c8
        private void AddProperties()
        {
            _data.AddProperty(_setId);
        }
    }
}
