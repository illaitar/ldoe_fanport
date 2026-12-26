// PORTED_CLASS: Models.Rewards.Drone.CreateDroneReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.RewardResult;

namespace Models.Rewards.Drone
{
    public class CreateDroneReward : SyncReward
    {
        private readonly string _droneId;

        // PORTED_RVA: 0x8ad8ae4
        public CreateDroneReward(IDescriptionReader reader)
            : base(reader)
        {
            _droneId = reader.GetNode("drone").AsString();
        }

        // PORTED_RVA: 0x8af3698
        public override IRewardResult Award(IEntityContext context)
        {
            (_, global::Models.Model.Drone.Drone drone) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<global::Models.Model.Drone.Drone>("drone");
            return drone.CreateDrone(_droneId).IsRight
                ? EmptyRewardResult.Successul
                : EmptyRewardResult.Unsuccessful;
        }
    }
}
