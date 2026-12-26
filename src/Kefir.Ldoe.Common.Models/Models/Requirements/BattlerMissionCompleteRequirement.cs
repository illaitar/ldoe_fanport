// PORTED_CLASS: Models.Requirements.BattlerMissionCompleteRequirement
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.BattlerData;
using Models.Model.HybridStorageModel;
using Models.Rewards;

namespace Models.Requirements
{
    public class BattlerMissionCompleteRequirement : SyncRequirement
    {
        private readonly string _missionId;

        // PORTED_RVA: 0x8ad4964
        public BattlerMissionCompleteRequirement(IDescriptionReader reader)
            : base(reader)
        {
            _missionId = reader.TryGetNode("mission").AsString();
        }

        // PORTED_RVA: 0x8af7040
        public override bool Check(IEntityContext context)
        {
            (_, BattlerModel battlerModel) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<BattlerModel>("battler_model");
            IEither<IValue, IBattlerMission> mission = battlerModel.Get(_missionId);
            if (!mission.IsRight)
            {
                return false;
            }
            return mission.AsRight.IsOnceCompleted;
        }
    }
}
