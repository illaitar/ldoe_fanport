// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.OnlyEncountersStagesExecutor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class OnlyEncountersStagesExecutor : StagesExecutor
    {
        private readonly EncountersStageModel _encountersStageModel;

        protected override bool IsDetachPreviousStage
        {
            // PORTED_RVA: 0x5e17678
            get => true;
        }

        // PORTED_RVA: 0x5e17680
        public OnlyEncountersStagesExecutor(EncountersStageModel encountersStageModel)
            : base(new IStageModel[] { encountersStageModel }, new IStageModel[] { encountersStageModel }, encountersStageModel.IsCompleted)
        {
            _encountersStageModel = encountersStageModel;
        }

        // PORTED_RVA: 0x5e17794
        public override void SetNextStage()
        {
            _encountersStageModel.StartNextCycle();
        }
    }
}
