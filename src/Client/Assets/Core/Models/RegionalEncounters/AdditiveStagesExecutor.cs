// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.AdditiveStagesExecutor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class AdditiveStagesExecutor : StagesExecutor
    {
        protected override bool IsDetachPreviousStage
        {
            // PORTED_RVA: 0x5e17338
            get => IsLastStage;
        }

        // PORTED_RVA: 0x5e17398
        public AdditiveStagesExecutor(EncountersStageModel encountersStageModel, BossStageModel bossStageModel)
            : base(new IStageModel[] { encountersStageModel }, new IStageModel[] { encountersStageModel, bossStageModel }, encountersStageModel.IsCompleted)
        {
        }
    }
}
