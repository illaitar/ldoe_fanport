// PORTED_CLASS: Models.Message.Builder.BuildFurnitureOnFurnitureMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class BuildFurnitureOnFurnitureMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _furniture = new StringProperty("furniture");
        private readonly IntProperty _state = new IntProperty("state", 0);
        private readonly IntProperty _targetFurniture = new IntProperty("target_furniture", 0);

        // PORTED_RVA: 0x8b28c54
        public BuildFurnitureOnFurnitureMessage(string furniture, int state, int targetFurniture)
            : base("build_furniture_on_furniture")
        {
            AddProperties();
            _furniture.Value = furniture;
            _state.Value = state;
            _targetFurniture.Value = targetFurniture;
        }

        // PORTED_RVA: 0x8b28e2c
        private void AddProperties()
        {
            _data.AddProperty(_furniture);
            _data.AddProperty(_state);
            _data.AddProperty(_targetFurniture);
        }
    }
}
