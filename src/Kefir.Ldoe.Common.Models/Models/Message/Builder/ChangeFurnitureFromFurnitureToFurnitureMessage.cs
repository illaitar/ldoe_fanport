// PORTED_CLASS: Models.Message.Builder.ChangeFurnitureFromFurnitureToFurnitureMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class ChangeFurnitureFromFurnitureToFurnitureMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _sourceFurniture = new IntProperty("source_furniture", 0);
        private readonly IntProperty _targetFurniture = new IntProperty("target_furniture", 0);
        private readonly IntProperty _newState = new IntProperty("new_state", 0);

        // PORTED_RVA: 0x8b296a0
        public ChangeFurnitureFromFurnitureToFurnitureMessage(int sourceFurniture, int targetFurniture, int newState)
            : base("change_furniture_from_furniture_to_furniture")
        {
            AddProperties();
            _sourceFurniture.Value = sourceFurniture;
            _targetFurniture.Value = targetFurniture;
            _newState.Value = newState;
        }

        // PORTED_RVA: 0x8b29854
        private void AddProperties()
        {
            _data.AddProperty(_sourceFurniture);
            _data.AddProperty(_targetFurniture);
            _data.AddProperty(_newState);
        }
    }
}
