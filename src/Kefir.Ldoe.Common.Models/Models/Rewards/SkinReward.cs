// PORTED_CLASS: Models.Rewards.SkinReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Models.Model.SkinReward;
using Models.Model.UnlockedSkins;
using Models.RewardResult;

namespace Models.Rewards
{
    public class SkinReward : SyncReward
    {
        // PORTED_RVA: 0x8af1654
        public ISkinRewardDescription RewardDescription { get; }

        // PORTED_RVA: 0x8ad5dd0
        public SkinReward(IDescriptionReader reader)
            : base(reader)
        {
            RewardDescription = reader.TryGetNode("skin").Build<ISkinRewardDescription>();
        }

        // PORTED_RVA: 0x8af165c
        public override IRewardResult Award(IEntityContext context)
        {
            IUnlockedSkins unlockedSkins = context.Entity.Get<ICollectionModel<IUnlockedSkins>>("unlocked_skins")[RewardDescription.SkinGroup.Id];
            if (unlockedSkins.IsUnlocked(RewardDescription.Skin))
            {
                return EmptyRewardResult.Unsuccessful;
            }
            unlockedSkins.Unlock(RewardDescription.Skin);
            return EmptyRewardResult.Successul;
        }

        // PORTED_RVA: 0x8af1b80
        public override bool IsOwned(IEntityContext context)
        {
            return context.Entity.Get<ICollectionModel<IUnlockedSkins>>("unlocked_skins")[RewardDescription.SkinGroup.Id].IsUnlocked(RewardDescription.Skin);
        }
    }
}
