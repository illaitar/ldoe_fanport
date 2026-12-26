// PORTED_CLASS: Models.Requirements.Drone.DroneExistsRequirement
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Rewards;

namespace Models.Requirements.Drone
{
    public class DroneExistsRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8ad45c8
        public DroneExistsRequirement(IDescriptionReader reader)
            : base(reader)
        {
        }

        // PORTED_RVA: 0x8af9c00
        public override bool Check(IEntityContext context)
        {
            (_, global::Models.Model.Drone.Drone drone) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<global::Models.Model.Drone.Drone>("drone");
            return drone.DroneCollection.DroneExists();
        }
    }
}
