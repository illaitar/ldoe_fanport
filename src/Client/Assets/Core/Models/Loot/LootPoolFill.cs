// PORTED_CLASS: Assets.Core.Models.Loot.LootPoolFill
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Client.Models.References;
using Kefir.Runtime.Utility;

namespace Assets.Core.Models.Loot
{
    public static class LootPoolFill
    {
        // PORTED_RVA: 0x5cd9644
        public static LootFillResult Apply(IInventories inventories, LootPoolDescription pool, IClientReferences references, int placeSeed, IEntity entity, IArguments arguments = default, double quantile = double.NaN)
        {
            Exception extraBudgetError = null;
            try
            {
                double budget = RollBudget(pool, placeSeed, entity, arguments, quantile);
                try
                {
                    if (LootExtraBudget.TryRoll(pool, placeSeed, entity, arguments, out double extraBudget, out Random extraRandom))
                    {
                        LootContainerFiller.FillExtraBudget(inventories, pool, references, extraBudget, extraRandom);
                    }
                }
                catch (Exception ex)
                {
                    extraBudgetError = ex;
                }

                LootContainerFiller.Fill(inventories, pool, references, budget, new Random(placeSeed));
                return new LootFillResult(extraBudgetError, null);
            }
            catch (Exception ex)
            {
                return new LootFillResult(extraBudgetError, ex);
            }
        }

        // PORTED_RVA: 0x5cd994c
        private static double RollBudget(LootPoolDescription pool, int placeSeed, IEntity entity, IArguments arguments, double quantile)
        {
            if (!double.IsNaN(quantile) && pool.Budget is SpreadAmount spreadAmount)
            {
                return spreadAmount.ValueAt(quantile);
            }

            using (new RandomScope(placeSeed))
            {
                return pool.Budget.Generate(entity, arguments);
            }
        }
    }
}
