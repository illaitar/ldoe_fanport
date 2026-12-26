// PORTED_CLASS: Models.Message.MoveMapPointMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class MoveMapPointMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _point = new StringProperty("point");
        private readonly StringProperty _transport = new StringProperty("transport");

        // PORTED_RVA: 0x8b1ee44
        public MoveMapPointMessage(string point, string transport)
            : base("move_map_point")
        {
            AddProperties();
            _point.Value = point;
            _transport.Value = transport;
        }

        // PORTED_RVA: 0x8b1ef8c
        private void AddProperties()
        {
            _data.AddProperty(_point);
            _data.AddProperty(_transport);
        }
    }
}
