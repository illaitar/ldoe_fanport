// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.SingleStagesExecutor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class SingleStagesExecutor : StagesExecutor
    {
        protected override bool IsDetachPreviousStage
        {
            // PORTED_RVA: 0x5e177a8
            get => true;
        }

        // PORTED_RVA: 0x5e177b0
        public SingleStagesExecutor(EncountersStageModel encountersStageModel, BossStageModel bossStageModel)
            : base(new IStageModel[] { encountersStageModel }, new IStageModel[] { bossStageModel }, encountersStageModel.IsCompleted)
        {
        }
    }
}
