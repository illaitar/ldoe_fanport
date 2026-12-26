// PORTED_CLASS: Models.Message.Builder.ChangeBuilderWallSkinMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Builder
{
    public class ChangeBuilderWallSkinMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _room = new StringProperty("room");
        private readonly StringProperty _skin = new StringProperty("skin");

        // PORTED_RVA: 0x8b294a0
        public ChangeBuilderWallSkinMessage(string room, string skin)
            : base("change_builder_wall_skin")
        {
            AddProperties();
            _room.Value = room;
            _skin.Value = skin;
        }

        // PORTED_RVA: 0x8b295e8
        private void AddProperties()
        {
            _data.AddProperty(_room);
            _data.AddProperty(_skin);
        }
    }
}
