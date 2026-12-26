// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.WorkbenchSkipAvailabilityData
using System;

namespace Assets.Core.Models.Builder.Workbench
{
    public readonly struct WorkbenchSkipAvailabilityData
    {
        // PORTED_RVA: 0x5ea8340
        public bool CanFinishRecipe { get; }

        // PORTED_RVA: 0x5ea8348
        public ValueTuple<bool, bool> PaidSkipAvailable { get; }

        // PORTED_RVA: 0x5ea8350
        public bool SkipByAdsAvailable { get; }

        // PORTED_RVA: 0x5ea8358
        public bool FreeSkipAvailable { get; }

        // PORTED_RVA: 0x5e97fa0
        public WorkbenchSkipAvailabilityData(
            bool canFinishRecipe,
            ValueTuple<bool, bool> paidSkipAvailable,
            bool skipByAdsAvailable,
            bool freeSkipAvailable)
        {
            CanFinishRecipe = canFinishRecipe;
            PaidSkipAvailable = paidSkipAvailable;
            SkipByAdsAvailable = skipByAdsAvailable;
            FreeSkipAvailable = freeSkipAvailable;
        }
    }
}
