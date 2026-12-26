// PORTED_CLASS: Models.Message.RefreshSingleLocationMessage
using Framework.Legacy.Core.Property;
using Models.Message.Versioned;

namespace Models.Message
{
    public class RefreshSingleLocationMessage : VersionedMessage
    {
        private readonly StringProperty _resourceId = new StringProperty("resource");
        private readonly IntProperty _amount = new IntProperty("amount", 0);
        private readonly StringProperty _locationId = new StringProperty("location");

        // PORTED_RVA: 0x8b202b8
        public RefreshSingleLocationMessage(string resourcePair, int amount, string locationId, string version)
            : base("refresh_single_location", version)
        {
            AddProperties();
            _resourceId.Value = resourcePair;
            _amount.Value = amount;
            _locationId.Value = locationId;
        }

        // PORTED_RVA: 0x8b20490
        private void AddProperties()
        {
            _data.AddProperty(_resourceId);
            _data.AddProperty(_amount);
            _data.AddProperty(_locationId);
        }
    }
}
