// PORTED_CLASS: Models.Message.SpeedUpMapMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class SpeedUpMapMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _transport = new StringProperty("transport");

        // PORTED_RVA: 0x8b228c4
        public SpeedUpMapMessage(string transport) : base("speed_up_map")
        {
            AddProperties();
            _transport.Value = transport;
        }

        // PORTED_RVA: 0x8b229ac
        private void AddProperties()
        {
            _data.AddProperty(_transport);
        }
    }
}
