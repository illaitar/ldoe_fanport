// PORTED_CLASS: Models.Amounts.NegativeAmount
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Amounts
{
    public class NegativeAmount : SyncAmount
    {
        private readonly ISyncAmount _amount;

        // PORTED_RVA: 0x8b080e8
        public NegativeAmount(IDescriptionReader reader)
            : base(reader)
        {
            _amount = reader.GetNode("amount").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8b08250
        public override float Get(IEntityContext context)
        {
            return -_amount.Get(context);
        }
    }
}
