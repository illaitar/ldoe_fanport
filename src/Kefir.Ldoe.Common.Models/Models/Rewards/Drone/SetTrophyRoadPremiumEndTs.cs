// PORTED_CLASS: Models.Rewards.Drone.SetTrophyRoadPremiumEndTs
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.TrophyRoad;
using Models.RewardResult;

namespace Models.Rewards.Drone
{
    public class SetTrophyRoadPremiumEndTs : SyncReward
    {
        private readonly bool _isPremiumPlus;
        private readonly long _duration;

        // PORTED_RVA: 0x8ad8fc4
        public SetTrophyRoadPremiumEndTs(IDescriptionReader reader)
            : base(reader)
        {
            _isPremiumPlus = reader.GetNode("is_plus").AsBool();
            _duration = reader.GetNode("duration").AsLong();
        }

        // PORTED_RVA: 0x8af3964
        public override IRewardResult Award(IEntityContext context)
        {
            (_, TrophyRoad trophyRoad) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<TrophyRoad>("trophy_road");
            long now = context.Entity.Context.Timers.Now;
            long endTs = (now < trophyRoad.PremiumEndTs && !trophyRoad.IsPremiumPlus && _isPremiumPlus)
                ? trophyRoad.PremiumEndTs
                : now + _duration;
            trophyRoad.SetPremiumEndTs(endTs, _isPremiumPlus);
            return EmptyRewardResult.Successul;
        }
    }
}
