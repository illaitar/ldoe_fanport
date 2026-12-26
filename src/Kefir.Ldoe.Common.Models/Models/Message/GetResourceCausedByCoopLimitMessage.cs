// PORTED_CLASS: Models.Message.GetResourceCausedByCoopLimitMessage
using Framework.Legacy.Core.Property;
using Models.Message.Versioned;

namespace Models.Message
{
    public class GetResourceCausedByCoopLimitMessage : VersionedMessage
    {
        private readonly StringProperty _locationId = new StringProperty("location");
        private readonly StringProperty _resourceId = new StringProperty("resource");

        // PORTED_RVA: 0x8b1b83c
        public GetResourceCausedByCoopLimitMessage(string locationId, string resourceId, string version)
            : base("get_resource_caused_by_coop_limit", version)
        {
            AddProperties();
            _locationId.Value = locationId;
            _resourceId.Value = resourceId;
        }

        // PORTED_RVA: 0x8b1baa4
        private void AddProperties()
        {
            _data.AddProperty(_resourceId);
            _data.AddProperty(_locationId);
        }
    }
}
