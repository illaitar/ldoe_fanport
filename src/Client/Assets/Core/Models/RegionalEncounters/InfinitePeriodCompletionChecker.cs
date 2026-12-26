// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.InfinitePeriodCompletionChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Common.ReactCore;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class InfinitePeriodCompletionChecker : BaseCoreController, IPeriodCompletionChecker, IController
    {
        public bool HasPeriodBoundary
        {
            // PORTED_RVA: 0x5e16f14
            get => false;
        }

        // PORTED_RVA: 0x5e16f1c
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x5e16f20
        public bool Check() => false;

        // PORTED_RVA: 0x5e16f28
        public bool HandleCompletion() => false;

        // PORTED_RVA: 0x5e16f30
        protected override void OnDeactivate()
        {
        }

        // PORTED_RVA: 0x5e13dc0
        public InfinitePeriodCompletionChecker()
        {
        }
    }
}
