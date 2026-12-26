// PORTED_CLASS: Models.Message.Bike.ChangeBikeSkinMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Bike
{
    public class ChangeBikeSkinMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _skin = new StringProperty("skin");

        // PORTED_RVA: 0x8b2a520
        public ChangeBikeSkinMessage(string skin)
            : base("change_bike_skin")
        {
            AddProperties();
            _skin.Value = skin;
        }

        // PORTED_RVA: 0x8b2a608
        private void AddProperties()
        {
            _data.AddProperty(_skin);
        }
    }
}
