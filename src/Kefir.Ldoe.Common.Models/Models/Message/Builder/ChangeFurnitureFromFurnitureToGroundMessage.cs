// PORTED_CLASS: Models.Message.Builder.ChangeFurnitureFromFurnitureToGroundMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class ChangeFurnitureFromFurnitureToGroundMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _sourceFurniture = new IntProperty("source_furniture", 0);
        private readonly IntProperty _x = new IntProperty("x", 0);
        private readonly IntProperty _y = new IntProperty("y", 0);
        private readonly IntProperty _state = new IntProperty("state", 0);

        // PORTED_RVA: 0x8b29944
        public ChangeFurnitureFromFurnitureToGroundMessage(int sourceFurniture, int x, int y, int state)
            : base("change_furniture_from_furniture_to_ground")
        {
            AddProperties();
            _sourceFurniture.Value = sourceFurniture;
            _x.Value = x;
            _y.Value = y;
            _state.Value = state;
        }

        // PORTED_RVA: 0x8b29b54
        private void AddProperties()
        {
            _data.AddProperty(_sourceFurniture);
            _data.AddProperty(_x);
            _data.AddProperty(_y);
            _data.AddProperty(_state);
        }
    }
}
