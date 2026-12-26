// PORTED_CLASS: Models.Message.Builder.ChangeBuilderFloorSkinMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class ChangeBuilderFloorSkinMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _room = new StringProperty("room");
        private readonly StringProperty _skin = new StringProperty("skin");

        // PORTED_RVA: 0x8b292a0
        public ChangeBuilderFloorSkinMessage(string room, string skin)
            : base("change_builder_floor_skin")
        {
            AddProperties();
            _room.Value = room;
            _skin.Value = skin;
        }

        // PORTED_RVA: 0x8b293e8
        private void AddProperties()
        {
            _data.AddProperty(_room);
            _data.AddProperty(_skin);
        }
    }
}
