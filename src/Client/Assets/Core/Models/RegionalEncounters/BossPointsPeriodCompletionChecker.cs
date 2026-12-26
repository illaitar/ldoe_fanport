// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.BossPointsPeriodCompletionChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Common.ReactCore;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class BossPointsPeriodCompletionChecker : BaseCoreController, IPeriodCompletionChecker, IController
    {
        private readonly EncountersStageModel _model;

        public bool HasPeriodBoundary
        {
            // PORTED_RVA: 0x5e16ecc
            get => true;
        }

        // PORTED_RVA: 0x5e13d90
        public BossPointsPeriodCompletionChecker(EncountersStageModel model)
        {
            _model = model;
        }

        // PORTED_RVA: 0x5e16ed4
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x5e16ed8
        public bool Check()
        {
            ValueTuple<int, int> bossPointsInPeriod = _model.BossPointsInPeriod;
            return bossPointsInPeriod.Item1 >= bossPointsInPeriod.Item2;
        }

        // PORTED_RVA: 0x5e16f0c
        public bool HandleCompletion() => Check();

        // PORTED_RVA: 0x5e16f10
        protected override void OnDeactivate()
        {
        }
    }
}
