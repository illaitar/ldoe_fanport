// PORTED_CLASS: Models.Rewards.CompositeReward
using System.Collections.Generic;
using Framework.Legacy.Core.DescriptionReader;
using Models.RewardResult;

namespace Models.Rewards
{
    public class CompositeReward : SyncReward
    {
        // PORTED_RVA: 0x8aee310
        public List<ISyncReward> Rewards { get; }

        // PORTED_RVA: 0x8ad593c
        public CompositeReward(IDescriptionReader reader)
            : base(reader)
        {
            Rewards = new List<ISyncReward>(reader.TryGetNode("rewards").BuildArray<ISyncReward>());
        }

        // PORTED_RVA: 0x8aee318
        public CompositeReward(ISyncReward[] rewards)
            : base("composite")
        {
            Rewards = new List<ISyncReward>(rewards);
        }

        // PORTED_RVA: 0x8aee3dc
        public override IRewardResult Award(IEntityContext context)
        {
            IRewardResult result = EmptyRewardResult.Unsuccessful;
            for (int i = 0; i < Rewards.Count; i++)
            {
                if (Rewards[i].Award(context).Success)
                {
                    result = EmptyRewardResult.Successul;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x8aee620
        public override bool IsOwned(IEntityContext context)
        {
            for (int i = 0; i < Rewards.Count; i++)
            {
                if (!Rewards[i].IsOwned(context))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
