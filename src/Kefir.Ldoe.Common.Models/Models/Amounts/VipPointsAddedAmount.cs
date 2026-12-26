// PORTED_CLASS: Models.Amounts.VipPointsAddedAmount
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Amounts
{
    public class VipPointsAddedAmount : SyncAmount
    {
        // PORTED_RVA: 0x8b09658
        public VipPointsAddedAmount(IDescriptionReader reader)
            : base(reader)
        {
        }

        // PORTED_RVA: 0x8b0965c
        public override float Get(IEntityContext context)
        {
            if (context is VipPointsRewardContext vipContext)
            {
                return vipContext.VipPoints;
            }
            return 0f;
        }
    }
}
