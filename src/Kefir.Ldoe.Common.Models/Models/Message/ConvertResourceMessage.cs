// PORTED_CLASS: Models.Message.ConvertResourceMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class ConvertResourceMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _converterId = new StringProperty("converter_id");

        // PORTED_RVA: 0x8b1a778
        public ConvertResourceMessage(string resourceId)
            : base("convert_resource")
        {
            AddProperties();
            _converterId.Value = resourceId;
        }

        // PORTED_RVA: 0x8b1a860
        private void AddProperties()
        {
            _data.AddProperty(_converterId);
        }
    }
}
