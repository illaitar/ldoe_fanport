// PORTED_CLASS: Models.Message.Stalls.SetStallSkinMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Stalls
{
    public class SetStallSkinMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _skin = new StringProperty("skin");

        // PORTED_RVA: 0x8b25e48
        public SetStallSkinMessage(string skin) : base("set_stall_skin")
        {
            AddProperties();
            _skin.Value = skin;
        }

        // PORTED_RVA: 0x8b25f30
        private void AddProperties()
        {
            _data.AddProperty(_skin);
        }
    }
}
