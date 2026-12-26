// PORTED_CLASS: Models.Message.Builder.ChangeFurnitureFromGroundToGroundMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class ChangeFurnitureFromGroundToGroundMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _furniture = new IntProperty("furniture", 0);
        private readonly IntProperty _x = new IntProperty("x", 0);
        private readonly IntProperty _y = new IntProperty("y", 0);
        private readonly IntProperty _state = new IntProperty("state", 0);

        // PORTED_RVA: 0x8b29f20
        public ChangeFurnitureFromGroundToGroundMessage(int furniture, int x, int y, int state)
            : base("change_furniture_from_ground_to_ground")
        {
            AddProperties();
            _furniture.Value = furniture;
            _x.Value = x;
            _y.Value = y;
            _state.Value = state;
        }

        // PORTED_RVA: 0x8b2a130
        private void AddProperties()
        {
            _data.AddProperty(_furniture);
            _data.AddProperty(_x);
            _data.AddProperty(_y);
            _data.AddProperty(_state);
        }
    }
}
