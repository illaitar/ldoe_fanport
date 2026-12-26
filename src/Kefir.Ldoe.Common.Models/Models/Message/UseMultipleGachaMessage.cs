// PORTED_CLASS: Models.Message.UseMultipleGachaMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class UseMultipleGachaMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _gachaId = new StringProperty("id");
        private readonly IntProperty _count = new IntProperty("count", 0);

        // PORTED_RVA: 0x8b24030
        public UseMultipleGachaMessage(string gachaId, int count) : base("use_multiple_gacha")
        {
            AddProperties();
            _gachaId.Value = gachaId;
            _count.Value = count;
        }

        // PORTED_RVA: 0x8b241a4
        private void AddProperties()
        {
            _data.AddProperty(_gachaId);
            _data.AddProperty(_count);
        }
    }
}
