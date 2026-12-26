// PORTED_CLASS: Models.Message.Builder.DestroyFurnitureFromGroundMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class DestroyFurnitureFromGroundMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _furniture = new IntProperty("furniture", 0);

        // PORTED_RVA: 0x8b2a3bc
        public DestroyFurnitureFromGroundMessage(int furniture)
            : base("destroy_furniture_from_ground")
        {
            AddProperties();
            _furniture.Value = furniture;
        }

        // PORTED_RVA: 0x8b2a4a8
        private void AddProperties()
        {
            _data.AddProperty(_furniture);
        }
    }
}
