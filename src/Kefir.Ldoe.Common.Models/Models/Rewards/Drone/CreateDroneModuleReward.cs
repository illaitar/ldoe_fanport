// PORTED_CLASS: Models.Rewards.Drone.CreateDroneModuleReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.RewardResult;

namespace Models.Rewards.Drone
{
    public class CreateDroneModuleReward : SyncReward
    {
        private readonly string _moduleId;

        // PORTED_RVA: 0x8ad8c84
        public CreateDroneModuleReward(IDescriptionReader reader)
            : base(reader)
        {
            _moduleId = reader.GetNode("module_id").AsString();
        }

        // PORTED_RVA: 0x8af33cc
        public override IRewardResult Award(IEntityContext context)
        {
            (_, global::Models.Model.Drone.Drone drone) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<global::Models.Model.Drone.Drone>("drone");
            return drone.ModulesCollection.AddModule(_moduleId).IsRight
                ? EmptyRewardResult.Successul
                : EmptyRewardResult.Unsuccessful;
        }
    }
}
