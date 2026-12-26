// PORTED_CLASS: Assets.Core.Models.Loot.LootFillResult
using System;

namespace Assets.Core.Models.Loot
{
    public readonly struct LootFillResult
    {
        public readonly Exception ExtraBudgetError;
        public readonly Exception FillError;

        // PORTED_RVA: 0x5cd9614
        public LootFillResult(Exception extraBudgetError, Exception fillError)
        {
            ExtraBudgetError = extraBudgetError;
            FillError = fillError;
        }
    }
}
