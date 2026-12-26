// PORTED_CLASS: Models.Rewards.EmptyReward
using Framework.Legacy.Core.DescriptionReader;
using Models.RewardResult;

namespace Models.Rewards
{
    public class EmptyReward : SyncReward
    {
        private static EmptyReward _instance;

        public static EmptyReward Instance
        {
            // PORTED_RVA: 0x8aee73c
            get
            {
                if (_instance == null)
                {
                    _instance = new EmptyReward();
                }
                return _instance;
            }
        }

        // PORTED_RVA: 0x8ad51ac
        public EmptyReward(IDescriptionReader reader)
            : base(reader)
        {
        }

        // PORTED_RVA: 0x8aee7b4
        public EmptyReward()
            : base("empty")
        {
        }

        // PORTED_RVA: 0x8aee814
        public override IRewardResult Award(IEntityContext context)
        {
            return EmptyRewardResult.Successul;
        }
    }
}
