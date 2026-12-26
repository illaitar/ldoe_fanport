// PORTED_CLASS: Models.Requirements.Drone.DroneModuleExistsRequirement
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Rewards;

namespace Models.Requirements.Drone
{
    public class DroneModuleExistsRequirement : SyncRequirement
    {
        private readonly string _moduleId;

        // PORTED_RVA: 0x8ad4624
        public DroneModuleExistsRequirement(IDescriptionReader reader)
            : base(reader)
        {
            _moduleId = reader.TryGetNode("module_id").AsString();
        }

        // PORTED_RVA: 0x8af9d90
        public override bool Check(IEntityContext context)
        {
            (_, global::Models.Model.Drone.Drone drone) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<global::Models.Model.Drone.Drone>("drone");
            return drone.ModulesCollection.HasModule(_moduleId);
        }
    }
}
