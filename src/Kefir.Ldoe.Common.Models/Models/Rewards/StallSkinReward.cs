// PORTED_CLASS: Models.Rewards.StallSkinReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.StallSkins;
using Models.RewardResult;

namespace Models.Rewards
{
    public class StallSkinReward : SyncReward
    {
        // PORTED_RVA: 0x8af1f1c
        public IStallSkinDescription StallSkin { get; }

        // PORTED_RVA: 0x8ad5f90
        public StallSkinReward(IDescriptionReader reader)
            : base(reader)
        {
            StallSkin = reader.TryGetNode("stall_skin").AsItem<IStallSkinDescription>("stall_skins");
        }

        // PORTED_RVA: 0x8af1f24
        public override IRewardResult Award(IEntityContext context)
        {
            StallSkins stallSkins = context.Entity.Get<StallSkins>("stall_skins");
            if (stallSkins.Contains(StallSkin))
            {
                return EmptyRewardResult.Unsuccessful;
            }
            stallSkins.Add(StallSkin);
            return EmptyRewardResult.Successul;
        }

        // PORTED_RVA: 0x8af2158
        public override bool IsOwned(IEntityContext context)
        {
            return context.Entity.Get<StallSkins>("stall_skins").Contains(StallSkin);
        }
    }
}
