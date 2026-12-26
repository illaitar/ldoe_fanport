// PORTED_CLASS: Models.Message.Builder.DestroyFurnitureFromFurnitureMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class DestroyFurnitureFromFurnitureMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _targetFurniture = new IntProperty("target_furniture", 0);

        // PORTED_RVA: 0x8b2a258
        public DestroyFurnitureFromFurnitureMessage(int targetFurniture)
            : base("destroy_furniture_from_furniture")
        {
            AddProperties();
            _targetFurniture.Value = targetFurniture;
        }

        // PORTED_RVA: 0x8b2a344
        private void AddProperties()
        {
            _data.AddProperty(_targetFurniture);
        }
    }
}
