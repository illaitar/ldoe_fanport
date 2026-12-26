// PORTED_CLASS: Models.Amounts.SingleAmount
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Amounts
{
    public class SingleAmount : SyncAmount
    {
        private readonly float _amount;

        // PORTED_RVA: 0x8b0912c
        public SingleAmount(IDescriptionReader reader)
            : base(reader)
        {
            _amount = reader.TryGetNode("amount").AsFloat(0f);
        }

        // PORTED_RVA: 0x8b09270
        public SingleAmount(float amount)
        {
            _amount = amount;
        }

        // PORTED_RVA: 0x8b092b0
        public override float Get(IEntityContext context)
        {
            return _amount;
        }
    }
}
