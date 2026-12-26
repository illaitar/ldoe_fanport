// PORTED_CLASS: Models.Message.AutopassLocationMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class AutopassLocationMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _location = new StringProperty("location");

        // PORTED_RVA: 0x8b18494
        public AutopassLocationMessage(string location)
            : base("autopass_location")
        {
            AddProperties();
            _location.Value = location;
        }

        // PORTED_RVA: 0x8b1857c
        private void AddProperties()
        {
            _data.AddProperty(_location);
        }
    }
}
