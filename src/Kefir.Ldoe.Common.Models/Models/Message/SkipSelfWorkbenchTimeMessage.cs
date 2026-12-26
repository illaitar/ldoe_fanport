// PORTED_CLASS: Models.Message.SkipSelfWorkbenchTimeMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class SkipSelfWorkbenchTimeMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _entity = new IntProperty("entity", 0);
        private readonly IntProperty _priceAmount = new IntProperty("price_amount", 0);

        // PORTED_RVA: 0x8b226bc
        public SkipSelfWorkbenchTimeMessage(int entity, int priceAmount) : base("skip_self_workbench_time")
        {
            AddProperties();
            _entity.Value = entity;
            _priceAmount.Value = priceAmount;
        }

        // PORTED_RVA: 0x8b2280c
        private void AddProperties()
        {
            _data.AddProperty(_entity);
            _data.AddProperty(_priceAmount);
        }
    }
}
