// PORTED_CLASS: Models.Rewards.SyncReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Models.RewardResult;

namespace Models.Rewards
{
    public abstract class SyncReward : Typed, ISyncReward, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8aebe38
        protected SyncReward(IDescriptionReader reader)
            : base(reader.Id, reader.TryGetNode("type").AsString(""))
        {
        }

        // PORTED_RVA: 0x8aed460
        protected SyncReward(string type)
            : base(string.Empty, type)
        {
        }

        public abstract IRewardResult Award(IEntityContext context);

        // PORTED_RVA: 0x8af22b8
        public virtual bool IsOwned(IEntityContext context)
        {
            return false;
        }
    }
}
