// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.BossPointsEncountersStageCompletionChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class BossPointsEncountersStageCompletionChecker : IEncountersStageCompletionChecker
    {
        private readonly EncountersStageModel _model;

        // PORTED_RVA: 0x5e128a8
        public BossPointsEncountersStageCompletionChecker(EncountersStageModel model)
        {
            _model = model;
        }

        // PORTED_RVA: 0x5e128d8
        public bool Check()
        {
            ValueTuple<int, int> bossPointsInCycle = _model.BossPointsInCycle;
            return bossPointsInCycle.Item1 >= bossPointsInCycle.Item2;
        }

        // PORTED_RVA: 0x5e12924
        public void HandleCompletion(bool isPeriodCompleted)
        {
        }
    }
}
