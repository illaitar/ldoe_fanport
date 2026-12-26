// PORTED_CLASS: Models.Message.UseGachaMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class UseGachaMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _gachaId = new StringProperty("id");

        // PORTED_RVA: 0x8b23ed0
        public UseGachaMessage(string gachaId) : base("use_gacha")
        {
            AddProperties();
            _gachaId.Value = gachaId;
        }

        // PORTED_RVA: 0x8b23fb8
        private void AddProperties()
        {
            _data.AddProperty(_gachaId);
        }
    }
}
