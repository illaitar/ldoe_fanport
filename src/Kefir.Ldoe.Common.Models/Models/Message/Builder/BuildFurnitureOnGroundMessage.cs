// PORTED_CLASS: Models.Message.Builder.BuildFurnitureOnGroundMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class BuildFurnitureOnGroundMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _furniture = new StringProperty("furniture");
        private readonly IntProperty _x = new IntProperty("x", 0);
        private readonly IntProperty _y = new IntProperty("y", 0);
        private readonly IntProperty _state = new IntProperty("state", 0);

        // PORTED_RVA: 0x8b28f30
        public BuildFurnitureOnGroundMessage(string furniture, int x, int y, int state)
            : base("build_furniture_on_ground")
        {
            AddProperties();
            _furniture.Value = furniture;
            _x.Value = x;
            _y.Value = y;
            _state.Value = state;
        }

        // PORTED_RVA: 0x8b29164
        private void AddProperties()
        {
            _data.AddProperty(_furniture);
            _data.AddProperty(_x);
            _data.AddProperty(_y);
            _data.AddProperty(_state);
        }
    }
}
