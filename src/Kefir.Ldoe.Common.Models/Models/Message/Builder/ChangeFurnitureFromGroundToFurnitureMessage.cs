// PORTED_CLASS: Models.Message.Builder.ChangeFurnitureFromGroundToFurnitureMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class ChangeFurnitureFromGroundToFurnitureMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _furniture = new IntProperty("furniture", 0);
        private readonly IntProperty _targetFurniture = new IntProperty("target_furniture", 0);
        private readonly IntProperty _newState = new IntProperty("new_state", 0);

        // PORTED_RVA: 0x8b29c7c
        public ChangeFurnitureFromGroundToFurnitureMessage(int furniture, int targetFurniture, int newState)
            : base("change_furniture_from_ground_to_furniture")
        {
            AddProperties();
            _furniture.Value = furniture;
            _targetFurniture.Value = targetFurniture;
            _newState.Value = newState;
        }

        // PORTED_RVA: 0x8b29e30
        private void AddProperties()
        {
            _data.AddProperty(_furniture);
            _data.AddProperty(_targetFurniture);
            _data.AddProperty(_newState);
        }
    }
}
