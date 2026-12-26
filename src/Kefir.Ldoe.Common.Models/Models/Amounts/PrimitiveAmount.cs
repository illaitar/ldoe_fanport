// PORTED_CLASS: Models.Amounts.PrimitiveAmount
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Amounts
{
    public class PrimitiveAmount : SyncAmount
    {
        private readonly float _amount;

        // PORTED_RVA: 0x8b08300
        public PrimitiveAmount(IDescriptionReader reader)
            : base(reader)
        {
            _amount = reader.AsFloat();
        }

        // PORTED_RVA: 0x8b083b8
        public PrimitiveAmount(float amount)
        {
            _amount = amount;
        }

        // PORTED_RVA: 0x8b08418
        public override float Get(IEntityContext context)
        {
            return _amount;
        }
    }
}
